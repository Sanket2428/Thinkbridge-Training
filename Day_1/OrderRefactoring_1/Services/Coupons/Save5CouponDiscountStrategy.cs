using OrderRefactoring_1.Models;

namespace OrderRefactoring_1.Services.Coupons
{
    public class Save5CouponDiscountStrategy : ICouponDiscountStrategy
    {
        public string CouponCode => "SAVE5";

        public decimal CalculateDiscount(decimal subTotal, Customer customer)
        {
            return subTotal * 0.05m;
        }
    }
}
