using FestivalManagement.Domain.Enums;
using FestivalManagement.Domain.Exceptions;

namespace FestivalManagement.Domain.Models;

/// <summary>
/// Represents a food or merchandise business operating at the festival.
/// </summary>
public sealed class Vendor : Person
{
    // Collection ownership stays inside the entity to protect the exactly-three rule.
    private readonly List<ProductCategory> _categories = [];

    /// <summary>Creates a vendor contact, business identity and validated category selection.</summary>
    public Vendor(
        int personId,
        string name,
        string telephone,
        string email,
        string businessName,
        IEnumerable<ProductCategory> categories)
        : base(personId, name, telephone, email)
    {
        UpdateVendorDetails(businessName, categories);
    }

    /// <summary>Identifies the entity when accessed through a Person reference.</summary>
    public override PersonRole Role => PersonRole.Vendor;

    /// <summary>Gets the trading name, which is separate from the contact person's name.</summary>
    public string BusinessName { get; private set; } = string.Empty;

    /// <summary>Exposes categories without allowing callers to mutate the backing list.</summary>
    public IReadOnlyCollection<ProductCategory> Categories => _categories.AsReadOnly();

    /// <summary>
    /// Updates vendor-specific values and enforces the three-category coursework rule.
    /// </summary>
    public void UpdateVendorDetails(string businessName, IEnumerable<ProductCategory> categories)
    {
        ArgumentNullException.ThrowIfNull(categories);

        // Materialising once makes the distinct/count rule deterministic.
        var selectedCategories = categories.ToList();
        if (selectedCategories.Count != 3 ||
            selectedCategories.Select(category => category.CategoryId).Distinct().Count() != 3)
        {
            throw new DomainValidationException("A vendor must have exactly three different categories.");
        }

        BusinessName = RequireText(businessName, "Business name");
        _categories.Clear();
        _categories.AddRange(selectedCategories);
    }

    /// <summary>Formats role details through an override used by polymorphic lists.</summary>
    public override string GetOperationalSummary() =>
        $"Business: {BusinessName}; Categories: {string.Join(", ", _categories.Select(category => category.Name))}";
}
