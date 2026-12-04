using FestivalManagement.Domain.Exceptions;

namespace FestivalManagement.Domain.Models;

/// <summary>
/// Represents a product category offered by a vendor.
/// </summary>
public sealed class ProductCategory
{
    /// <summary>Creates an immutable product category loaded from a trusted lookup row.</summary>
    public ProductCategory(int categoryId, string name)
    {
        if (categoryId <= 0)
        {
            throw new DomainValidationException("Product category ID must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainValidationException("Product category name is required.");
        }

        CategoryId = categoryId;
        Name = name.Trim();
    }

    /// <summary>Gets the persistent lookup identifier.</summary>
    public int CategoryId { get; }

    /// <summary>Gets the validated display label.</summary>
    public string Name { get; }

    /// <summary>Allows controls and diagnostics to display the category naturally.</summary>
    public override string ToString() => Name;
}
