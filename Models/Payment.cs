namespace ShopEasy.Models;

public enum PaymentMethod
{
    CashOnDelivery,
    CreditCard,
    DebitCard,
    InstaPay,
    Vodafone
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Failed,
    Refunded
}

public class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public string Method { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime? PaidAt { get; set; }
    public decimal Amount { get; set; }

    // Navigation Properties
    public virtual Order Order { get; set; } = null!;
}
