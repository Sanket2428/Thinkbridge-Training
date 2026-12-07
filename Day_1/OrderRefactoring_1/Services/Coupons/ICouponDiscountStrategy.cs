using OrderRefactoring_1.Models;

namespace OrderRefactoring_1.Services.Coupons
{
    public interface ICouponDiscountStrategy
    {
        string CouponCode { get; }

        decimal CalculateDiscount(decimal subTotal, Customer customer);
    }
}
