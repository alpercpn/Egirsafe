namespace Egirsafe.Models;

public class Coupon
{
    public string Id { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string BusinessLogo { get; set; } = string.Empty;
    public string DiscountText { get; set; } = string.Empty;
    public int RequiredPoints { get; set; }
    public CouponCategory Category { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class UserCoupon
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string CouponId { get; set; } = string.Empty;
    public DateTime PurchasedAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public string QRCodeData { get; set; } = string.Empty;
    public bool IsUsed { get; set; }
}

public enum CouponCategory
{
    Restaurant,
    Accommodation,
    Activity,
    Product
}
