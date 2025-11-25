using Domain.Common;

namespace Domain.Entities.ProductEntity;
public class Product : BaseEntity<Guid>
{

    public string NameEn { get; set; } = string.Empty;
    public string NameBn { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public List<string>? Images { get; set; }

    public string? VideoUrl { get; set; }

    public List<string>? Tags { get; set; }

    public string? HighlightEn { get; set; }
    public string? HighlightBn { get; set; }

    public string? DescriptionEn { get; set; }
    public string? DescriptionBn { get; set; }

    public string? BoxItems { get; set; }

    public string? WarrantyPolicyEn { get; set; }
    public string? WarrantyPolicyBn { get; set; }

    public int? WarrantyType { get; set; }
    public int? WarrantyPeriod { get; set; }


    public decimal? PackageWeightInKg { get; set; }
    public decimal? PackageLengthInCm { get; set; }
    public decimal? PackageWidthInCm { get; set; }
    public decimal? PackageHeightInCm { get; set; }

    public string? ParentSku { get; set; }

    public string? ShopSKU { get; set; }

    public string? VariantName { get; set; }

    public string? ProductAttributes { get; set; }

    public string? SellerSKU { get; set; }

    public List<string>? VariantImages { get; set; }

    // CSV: Current Stock Qty (Stock is now on the main Product entity)
    public int? CurrentStockQty { get; set; }

    public decimal? PriceMRP { get; set; }

    public decimal? SpecialPrice { get; set; }

    public DateTimeOffset? SpecialStartDate { get; set; }
    public DateTimeOffset? SpecialEndDate { get; set; }

    // CSV: FreeItems
    public string? FreeItems { get; set; }



    public int SellerId { get; set; }
    public int CategoryId { get; set; }
    public int ApprovalStatusId { get; set; }

    // CSV RAW FIELDS 
    public string? Brand { get; set; }

    public string? Unit { get; set; }

    // DB Foreign Keys: Now Guid?
    public int? BrandId { get; set; }
    public int? UnitId { get; set; }


    public string? Thumbnail { get; set; }
    public int? StatusId { get; set; }
    public int? LowStockQty { get; set; }
    public bool? Refundable { get; set; }
    public int? MaxOrderQty { get; set; }
    public int? MinOrderQty { get; set; }
    public int? NumberOfOrder { get; set; }
    public bool? ShowStockQuantity { get; set; }
    public bool? ShowTextOnly { get; set; }
    public bool? IsInInventory { get; set; }

    // Variant Attributes (IDs now Guid?)
    public int? VariantAttributeId1 { get; set; }
    public string? VariantAttributeValue1 { get; set; }
    public int? VariantAttributeId2 { get; set; }
    public string? VariantAttributeValue2 { get; set; }

    // Inventory fields 
    public int? InhouseQuantity { get; set; }
    public int? InventoryQuantity { get; set; }
    public int? TotalStockQuantity { get; set; }

    // Shipping and Internal Fields
    public string? AdminRemarks { get; set; }
    public DateTimeOffset? FreeShippingStartAt { get; set; }
    public DateTimeOffset? FreeShippingEndAt { get; set; }
    public bool? IsFreeShippingApplied { get; set; }
    public decimal? FreeShippingEligiblityAmount { get; set; }
    public bool? IsInventorySeller { get; set; }
    public int? SoldItemCount { get; set; }
    public bool? IsConsignment { get; set; }
    public bool? IsCartupFast { get; set; }


}

