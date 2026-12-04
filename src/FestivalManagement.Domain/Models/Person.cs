using System.Net.Mail;
using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Exceptions;

namespace FestivalManagement.Domain.Models;

/// <summary>
/// Provides the common identity and contact behaviour shared by every festival participant.
/// </summary>
public abstract class Person
{
    /// <summary>
    /// Creates the common portion of every participant and immediately validates contact data.
    /// An ID of zero represents an entity that has not yet been inserted by the repository.
    /// </summary>
    protected Person(int personId, string name, string telephone, string email)
    {
        if (personId < 0)
        {
            throw new DomainValidationException("Person ID cannot be negative.");
        }

        PersonId = personId;
        SetContactDetails(name, telephone, email);
    }

    /// <summary>Gets the database identity; zero is permitted before insertion.</summary>
    public int PersonId { get; }

    /// <summary>Gets the contact person's validated display name.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Gets the validated contact telephone number.</summary>
    public string Telephone { get; private set; } = string.Empty;

    /// <summary>Gets the normalised lower-case email address.</summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>Gets the subtype discriminator supplied by the concrete class.</summary>
    public abstract PersonRole Role { get; }

    /// <summary>
    /// Changes common contact information while preserving the entity's validation rules.
    /// </summary>
    public void UpdateContactDetails(string name, string telephone, string email) =>
        SetContactDetails(name, telephone, email);

    /// <summary>
    /// Returns a role-specific summary through runtime polymorphism.
    /// </summary>
    public abstract string GetOperationalSummary();

    /// <summary>
    /// Rejects missing text once in the base class so every subtype behaves consistently.
    /// </summary>
    protected static string RequireText(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException($"{fieldName} is required.");
        }

        return value.Trim();
    }

    /// <summary>
    /// Applies the shared non-negative rule used by performer fees and crew rates.
    /// </summary>
    protected static decimal RequireNonNegative(decimal value, string fieldName)
    {
        if (value < 0)
        {
            throw new DomainValidationException($"{fieldName} cannot be negative.");
        }

        return value;
    }

    private void SetContactDetails(string name, string telephone, string email)
    {
        // Assign values only after their required-field checks have succeeded.
        Name = RequireText(name, "Name");
        Telephone = RequireText(telephone, "Telephone");

        var cleanedEmail = RequireText(email, "Email");
        if (!MailAddress.TryCreate(cleanedEmail, out _))
        {
            throw new DomainValidationException("Email must be a valid email address.");
        }

        // Normalising here protects uniqueness no matter which caller creates the entity.
        Email = cleanedEmail.ToLowerInvariant();
    }
}
