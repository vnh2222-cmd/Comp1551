using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Exceptions;
using FestivalManagement.Application.Interfaces;
using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Models;
using FestivalManagement.Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace FestivalManagement.Infrastructure.Repositories;

/// <summary>
/// Persists the Person inheritance hierarchy using normalised SQL Server tables.
/// </summary>
public sealed class SqlServerPersonRepository : IPersonRepository
{
    // The base SELECT reconstructs table-per-type inheritance with LEFT JOINs.
    // A role discriminator determines which nullable subtype columns must be present.
    private const string SelectPeopleSql = """
        SELECT
            p.PersonID,
            p.Name,
            p.Telephone,
            p.Email,
            p.Role,
            performer.Fee,
            crew.HourlyRate,
            crew.EmploymentType,
            crew.WeeklyHours,
            vendor.BusinessName
        FROM Persons AS p
        LEFT JOIN Performers AS performer ON performer.PersonID = p.PersonID
        LEFT JOIN CrewMembers AS crew ON crew.PersonID = p.PersonID
        LEFT JOIN Vendors AS vendor ON vendor.PersonID = p.PersonID
        """;

    private readonly IDbConnectionFactory _connectionFactory;

    public SqlServerPersonRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <summary>Loads one complete aggregate or returns null when the ID is absent.</summary>
    public async Task<Person?> GetByIdAsync(
        int personId,
        CancellationToken cancellationToken = default)
    {
        var people = await LoadPeopleAsync(
            "AND p.PersonID = @PersonID",
            command => command.Parameters.AddWithValue("@PersonID", personId),
            cancellationToken);

        return people.SingleOrDefault();
    }

    /// <summary>Loads every participant and reconstructs each concrete subtype.</summary>
    public Task<IReadOnlyList<Person>> GetAllAsync(CancellationToken cancellationToken = default) =>
        LoadPeopleAsync(string.Empty, null, cancellationToken);

    /// <summary>Uses a parameterised discriminator filter rather than concatenating input.</summary>
    public Task<IReadOnlyList<Person>> GetByRoleAsync(
        PersonRole role,
        CancellationToken cancellationToken = default) =>
        LoadPeopleAsync(
            "AND p.Role = @Role",
            command => command.Parameters.AddWithValue("@Role", role.ToString()),
            cancellationToken);

    /// <summary>Searches common columns with a parameterised LIKE pattern.</summary>
    public Task<IReadOnlyList<Person>> SearchAsync(
        string searchText,
        CancellationToken cancellationToken = default) =>
        LoadPeopleAsync(
            "AND (p.Name LIKE @SearchText OR p.Email LIKE @SearchText)",
            command => command.Parameters.AddWithValue("@SearchText", $"%{searchText}%"),
            cancellationToken);

    /// <summary>
    /// Checks email uniqueness across active and deleted records, excluding the edited ID.
    /// </summary>
    public async Task<bool> EmailExistsAsync(
        string email,
        int? excludedPersonId = null,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT CASE WHEN EXISTS(
                SELECT 1
                FROM Persons
                WHERE Email = @Email
                  AND (@ExcludedPersonID IS NULL OR PersonID <> @ExcludedPersonID)
            ) THEN 1 ELSE 0 END;
            """;

        try
        {
            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Email", email.Trim().ToLowerInvariant());
            // SQL Server parameters use DBNull.Value for an optional scalar value.
            command.Parameters.AddWithValue("@ExcludedPersonID", (object?)excludedPersonId ?? DBNull.Value);

            var result = await command.ExecuteScalarAsync(cancellationToken);
            return Convert.ToInt32(result) == 1;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new RepositoryException("Unable to check email availability.", exception);
        }
    }

    /// <summary>
    /// Inserts the common row, concrete subtype and link rows in one transaction.
    /// </summary>
    public async Task<int> AddAsync(Person person, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(person);

        await using var connection = await CreateConnectionSafelyAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            const string personSql = """
                INSERT INTO Persons (Name, Telephone, Email, Role)
                VALUES (@Name, @Telephone, @Email, @Role);
                SELECT CAST(SCOPE_IDENTITY() AS int);
                """;

            await using var personCommand = new SqlCommand(personSql, connection, transaction);
            AddCommonParameters(personCommand, person);
            var insertedId = Convert.ToInt32(await personCommand.ExecuteScalarAsync(cancellationToken));

            // Dynamic dispatch on the concrete Person type selects the correct table strategy.
            await InsertSubtypeAsync(insertedId, person, connection, transaction, cancellationToken);

            // The person, subtype and link rows form one logical operation and must commit together.
            await transaction.CommitAsync(cancellationToken);
            return insertedId;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw new RepositoryException("Unable to add the person to the database.", exception);
        }
    }

    /// <summary>
    /// Updates common and subtype state atomically; collection links are replaced as a set.
    /// </summary>
    public async Task UpdateAsync(Person person, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(person);

        await using var connection = await CreateConnectionSafelyAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            const string personSql = """
                UPDATE Persons
                SET Name = @Name,
                    Telephone = @Telephone,
                    Email = @Email
                WHERE PersonID = @PersonID AND Role = @Role AND DeletedAtUtc IS NULL;
                """;

            await using var personCommand = new SqlCommand(personSql, connection, transaction);
            AddCommonParameters(personCommand, person);
            personCommand.Parameters.AddWithValue("@PersonID", person.PersonId);

            var affectedRows = await personCommand.ExecuteNonQueryAsync(cancellationToken);
            if (affectedRows != 1)
            {
                throw new InvalidOperationException("The person no longer exists or its role has changed.");
            }

            await UpdateSubtypeAsync(person, connection, transaction, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw new RepositoryException("Unable to update the person in the database.", exception);
        }
    }

    /// <summary>Marks an active record as deleted without changing the subtype or its links.</summary>
    public Task<bool> DeleteAsync(int personId, CancellationToken cancellationToken = default) =>
        ChangeDeletionStateAsync(
            "UPDATE Persons SET DeletedAtUtc = SYSUTCDATETIME() WHERE PersonID = @PersonID AND DeletedAtUtc IS NULL;",
            personId, "Unable to move the person to the recycle bin.", cancellationToken);

    /// <summary>Clears the deletion mark while preserving the original identifier.</summary>
    public Task<bool> RestoreAsync(int personId, CancellationToken cancellationToken = default) =>
        ChangeDeletionStateAsync(
            "UPDATE Persons SET DeletedAtUtc = NULL WHERE PersonID = @PersonID AND DeletedAtUtc IS NOT NULL;",
            personId, "Unable to restore the person from the recycle bin.", cancellationToken);

    /// <summary>Reads recycle-bin metadata without loading subtype details or associations.</summary>
    public async Task<IReadOnlyList<DeletedPersonDto>> GetDeletedAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT PersonID, Name, Email, Role, DeletedAtUtc
            FROM Persons
            WHERE DeletedAtUtc IS NOT NULL
            ORDER BY DeletedAtUtc DESC, PersonID;
            """;

        try
        {
            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var people = new List<DeletedPersonDto>();
            while (await reader.ReadAsync(cancellationToken))
            {
                people.Add(new DeletedPersonDto(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                    Enum.Parse<PersonRole>(reader.GetString(3)),
                    DateTime.SpecifyKind(reader.GetDateTime(4), DateTimeKind.Utc)));
            }

            return people;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new RepositoryException("Unable to load the recycle bin.", exception);
        }
    }

    // Each update tests the previous state in SQL, so competing commands cannot both succeed.
    private async Task<bool> ChangeDeletionStateAsync(
        string sql, int personId, string errorMessage, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@PersonID", personId);
            return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new RepositoryException(errorMessage, exception);
        }
    }

    /// <summary>
    /// Executes a common query shape, then attaches lookup collections and maps domain objects.
    /// </summary>
    private async Task<IReadOnlyList<Person>> LoadPeopleAsync(
        string additionalFilter,
        Action<SqlCommand>? configureCommand,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            // Every normal read excludes records in the recycle bin, including reads for the cost report.
            var sql = $"{SelectPeopleSql} WHERE p.DeletedAtUtc IS NULL {additionalFilter} ORDER BY p.PersonID;";

            var rows = new List<PersonRow>();
            await using (var command = new SqlCommand(sql, connection))
            {
                configureCommand?.Invoke(command);
                await using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    rows.Add(ReadPersonRow(reader));
                }
            }

            if (rows.Count == 0)
            {
                return [];
            }

            // Link queries run after the reader closes because one connection cannot host
            // another active reader without enabling Multiple Active Result Sets.
            var genreLinks = await LoadGenreLinksAsync(connection, cancellationToken);
            var categoryLinks = await LoadCategoryLinksAsync(connection, cancellationToken);

            return rows.Select(row => MapPerson(row, genreLinks, categoryLinks)).ToList();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new RepositoryException("Unable to load people from the database.", exception);
        }
    }

    /// <summary>Reads nullable joined columns into an internal transport record.</summary>
    private static PersonRow ReadPersonRow(SqlDataReader reader)
    {
        if (!Enum.TryParse<PersonRole>(reader.GetString(reader.GetOrdinal("Role")), true, out var role))
        {
            throw new InvalidOperationException("The database contains an unsupported person role.");
        }

        return new PersonRow(
            reader.GetInt32(reader.GetOrdinal("PersonID")),
            reader.GetString(reader.GetOrdinal("Name")),
            reader.GetString(reader.GetOrdinal("Telephone")),
            reader.GetString(reader.GetOrdinal("Email")),
            role,
            reader.IsDBNull(reader.GetOrdinal("Fee")) ? null : reader.GetDecimal(reader.GetOrdinal("Fee")),
            reader.IsDBNull(reader.GetOrdinal("HourlyRate")) ? null : reader.GetDecimal(reader.GetOrdinal("HourlyRate")),
            reader.IsDBNull(reader.GetOrdinal("EmploymentType")) ? null : reader.GetString(reader.GetOrdinal("EmploymentType")),
            reader.IsDBNull(reader.GetOrdinal("WeeklyHours")) ? null : reader.GetInt32(reader.GetOrdinal("WeeklyHours")),
            reader.IsDBNull(reader.GetOrdinal("BusinessName")) ? null : reader.GetString(reader.GetOrdinal("BusinessName")));
    }

    /// <summary>
    /// Converts one transport row plus its links into a validated concrete entity.
    /// Invalid persisted state fails fast instead of reaching the presentation layer.
    /// </summary>
    private static Person MapPerson(
        PersonRow row,
        IReadOnlyDictionary<int, List<Genre>> genres,
        IReadOnlyDictionary<int, List<ProductCategory>> categories)
    {
        return row.Role switch
        {
            PersonRole.Performer => new Performer(
                row.PersonId,
                row.Name,
                row.Telephone,
                row.Email,
                row.Fee ?? throw new InvalidOperationException("Performer fee is missing."),
                genres.GetValueOrDefault(row.PersonId) ?? []),

            PersonRole.Crew => new CrewMember(
                row.PersonId,
                row.Name,
                row.Telephone,
                row.Email,
                row.HourlyRate ?? throw new InvalidOperationException("Crew hourly rate is missing."),
                Enum.Parse<EmploymentType>(
                    row.EmploymentType ?? throw new InvalidOperationException("Employment type is missing."),
                    true),
                row.WeeklyHours ?? throw new InvalidOperationException("Crew weekly hours are missing.")),

            PersonRole.Vendor => new Vendor(
                row.PersonId,
                row.Name,
                row.Telephone,
                row.Email,
                row.BusinessName ?? throw new InvalidOperationException("Vendor business name is missing."),
                categories.GetValueOrDefault(row.PersonId) ?? []),

            _ => throw new InvalidOperationException("The database contains an unsupported role.")
        };
    }

    /// <summary>Groups many-to-many genre rows by performer ID for aggregate mapping.</summary>
    private static async Task<Dictionary<int, List<Genre>>> LoadGenreLinksAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT pg.PersonID, g.GenreID, g.Name
            FROM PerformerGenres AS pg
            INNER JOIN Genres AS g ON g.GenreID = pg.GenreID
            ORDER BY pg.PersonID, g.Name;
            """;

        var result = new Dictionary<int, List<Genre>>();
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var personId = reader.GetInt32(reader.GetOrdinal("PersonID"));
            if (!result.TryGetValue(personId, out var list))
            {
                list = [];
                result[personId] = list;
            }

            list.Add(new Genre(reader.GetInt32(reader.GetOrdinal("GenreID")), reader.GetString(reader.GetOrdinal("Name"))));
        }

        return result;
    }

    /// <summary>Groups many-to-many category rows by vendor ID for aggregate mapping.</summary>
    private static async Task<Dictionary<int, List<ProductCategory>>> LoadCategoryLinksAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT vc.PersonID, c.CategoryID, c.Name
            FROM VendorCategories AS vc
            INNER JOIN ProductCategories AS c ON c.CategoryID = vc.CategoryID
            ORDER BY vc.PersonID, c.Name;
            """;

        var result = new Dictionary<int, List<ProductCategory>>();
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var personId = reader.GetInt32(reader.GetOrdinal("PersonID"));
            if (!result.TryGetValue(personId, out var list))
            {
                list = [];
                result[personId] = list;
            }

            list.Add(new ProductCategory(reader.GetInt32(reader.GetOrdinal("CategoryID")), reader.GetString(reader.GetOrdinal("Name"))));
        }

        return result;
    }

    /// <summary>
    /// Inserts the table-per-type row and any owned many-to-many links.
    /// </summary>
    private static async Task InsertSubtypeAsync(
        int personId,
        Person person,
        SqlConnection connection,
        SqlTransaction transaction,
        CancellationToken cancellationToken)
    {
        switch (person)
        {
            case Performer performer:
                await ExecuteAsync(
                    "INSERT INTO Performers (PersonID, Fee) VALUES (@PersonID, @Fee);",
                    connection,
                    transaction,
                    command =>
                    {
                        command.Parameters.AddWithValue("@PersonID", personId);
                        command.Parameters.AddWithValue("@Fee", performer.Fee);
                    },
                    cancellationToken);

                foreach (var genre in performer.Genres)
                {
                    await InsertPerformerGenreAsync(personId, genre.GenreId, connection, transaction, cancellationToken);
                }

                break;

            case CrewMember crew:
                await ExecuteAsync(
                    """
                    INSERT INTO CrewMembers (PersonID, HourlyRate, EmploymentType, WeeklyHours)
                    VALUES (@PersonID, @HourlyRate, @EmploymentType, @WeeklyHours);
                    """,
                    connection,
                    transaction,
                    command =>
                    {
                        command.Parameters.AddWithValue("@PersonID", personId);
                        command.Parameters.AddWithValue("@HourlyRate", crew.HourlyRate);
                        command.Parameters.AddWithValue("@EmploymentType", crew.EmploymentType.ToString());
                        command.Parameters.AddWithValue("@WeeklyHours", crew.WeeklyHours);
                    },
                    cancellationToken);
                break;

            case Vendor vendor:
                await ExecuteAsync(
                    "INSERT INTO Vendors (PersonID, BusinessName) VALUES (@PersonID, @BusinessName);",
                    connection,
                    transaction,
                    command =>
                    {
                        command.Parameters.AddWithValue("@PersonID", personId);
                        command.Parameters.AddWithValue("@BusinessName", vendor.BusinessName);
                    },
                    cancellationToken);

                foreach (var category in vendor.Categories)
                {
                    await InsertVendorCategoryAsync(
                        personId,
                        category.CategoryId,
                        connection,
                        transaction,
                        cancellationToken);
                }

                break;

            default:
                throw new InvalidOperationException("The person subtype is not supported.");
        }
    }

    /// <summary>
    /// Updates the matching subtype and replaces link rows within the caller's transaction.
    /// </summary>
    private static async Task UpdateSubtypeAsync(
        Person person,
        SqlConnection connection,
        SqlTransaction transaction,
        CancellationToken cancellationToken)
    {
        switch (person)
        {
            case Performer performer:
                // Replace-as-a-set is simple and safe because the transaction hides the
                // temporary gap between deleting old links and inserting the new selection.
                await ExecuteAsync(
                    "UPDATE Performers SET Fee = @Fee WHERE PersonID = @PersonID;",
                    connection,
                    transaction,
                    command =>
                    {
                        command.Parameters.AddWithValue("@Fee", performer.Fee);
                        command.Parameters.AddWithValue("@PersonID", performer.PersonId);
                    },
                    cancellationToken);

                await ExecuteAsync(
                    "DELETE FROM PerformerGenres WHERE PersonID = @PersonID;",
                    connection,
                    transaction,
                    command => command.Parameters.AddWithValue("@PersonID", performer.PersonId),
                    cancellationToken);

                foreach (var genre in performer.Genres)
                {
                    await InsertPerformerGenreAsync(
                        performer.PersonId,
                        genre.GenreId,
                        connection,
                        transaction,
                        cancellationToken);
                }

                break;

            case CrewMember crew:
                await ExecuteAsync(
                    """
                    UPDATE CrewMembers
                    SET HourlyRate = @HourlyRate,
                        EmploymentType = @EmploymentType,
                        WeeklyHours = @WeeklyHours
                    WHERE PersonID = @PersonID;
                    """,
                    connection,
                    transaction,
                    command =>
                    {
                        command.Parameters.AddWithValue("@HourlyRate", crew.HourlyRate);
                        command.Parameters.AddWithValue("@EmploymentType", crew.EmploymentType.ToString());
                        command.Parameters.AddWithValue("@WeeklyHours", crew.WeeklyHours);
                        command.Parameters.AddWithValue("@PersonID", crew.PersonId);
                    },
                    cancellationToken);
                break;

            case Vendor vendor:
                await ExecuteAsync(
                    "UPDATE Vendors SET BusinessName = @BusinessName WHERE PersonID = @PersonID;",
                    connection,
                    transaction,
                    command =>
                    {
                        command.Parameters.AddWithValue("@BusinessName", vendor.BusinessName);
                        command.Parameters.AddWithValue("@PersonID", vendor.PersonId);
                    },
                    cancellationToken);

                await ExecuteAsync(
                    "DELETE FROM VendorCategories WHERE PersonID = @PersonID;",
                    connection,
                    transaction,
                    command => command.Parameters.AddWithValue("@PersonID", vendor.PersonId),
                    cancellationToken);

                foreach (var category in vendor.Categories)
                {
                    await InsertVendorCategoryAsync(
                        vendor.PersonId,
                        category.CategoryId,
                        connection,
                        transaction,
                        cancellationToken);
                }

                break;

            default:
                throw new InvalidOperationException("The person subtype is not supported.");
        }
    }

    /// <summary>Creates one performer-to-genre link using two scalar parameters.</summary>
    private static Task InsertPerformerGenreAsync(
        int personId,
        int genreId,
        SqlConnection connection,
        SqlTransaction transaction,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            "INSERT INTO PerformerGenres (PersonID, GenreID) VALUES (@PersonID, @GenreID);",
            connection,
            transaction,
            command =>
            {
                command.Parameters.AddWithValue("@PersonID", personId);
                command.Parameters.AddWithValue("@GenreID", genreId);
            },
            cancellationToken);

    /// <summary>Creates one vendor-to-category link using two scalar parameters.</summary>
    private static Task InsertVendorCategoryAsync(
        int personId,
        int categoryId,
        SqlConnection connection,
        SqlTransaction transaction,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            "INSERT INTO VendorCategories (PersonID, CategoryID) VALUES (@PersonID, @CategoryID);",
            connection,
            transaction,
            command =>
            {
                command.Parameters.AddWithValue("@PersonID", personId);
                command.Parameters.AddWithValue("@CategoryID", categoryId);
            },
            cancellationToken);

    /// <summary>Translates connection failures to the Application exception contract.</summary>
    private async Task<SqlConnection> CreateConnectionSafelyAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new RepositoryException("Unable to connect to the festival database.", exception);
        }
    }

    /// <summary>Adds parameters shared by INSERT and UPDATE commands.</summary>
    private static void AddCommonParameters(SqlCommand command, Person person)
    {
        command.Parameters.AddWithValue("@Name", person.Name);
        command.Parameters.AddWithValue("@Telephone", person.Telephone);
        command.Parameters.AddWithValue("@Email", person.Email);
        command.Parameters.AddWithValue("@Role", person.Role.ToString());
    }

    /// <summary>
    /// Executes a parameterised command under the transaction supplied by the use case.
    /// </summary>
    private static async Task ExecuteAsync(
        string sql,
        SqlConnection connection,
        SqlTransaction transaction,
        Action<SqlCommand> addParameters,
        CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand(sql, connection, transaction);
        addParameters(command);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    // This private transport record prevents data-access nullability from leaking into Domain.
    private sealed record PersonRow(
        int PersonId,
        string Name,
        string Telephone,
        string Email,
        PersonRole Role,
        decimal? Fee,
        decimal? HourlyRate,
        string? EmploymentType,
        int? WeeklyHours,
        string? BusinessName);
}
