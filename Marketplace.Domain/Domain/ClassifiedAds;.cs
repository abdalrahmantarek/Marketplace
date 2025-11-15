using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.ClassifiedAds;

public sealed class ClassifiedAd
{
    public Guid Id { get; private set; }
    public Guid OwnerId { get; private set; }

    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    private ClassifiedAd() { } // للـ EF

    public ClassifiedAd(Guid id, Guid ownerId)
    {
        Id = id;
        OwnerId = ownerId;
    }

    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));

        Title = title.Trim();
    }

    public void UpdateText(string description)
    {
        Description = description?.Trim() ?? string.Empty;
    }

    public void UpdatePrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive.");

        Price = price;
    }
}

