using OrderRefactoring_1.Models;

namespace OrderRefactoring_1.Services.Coupons
{
    public class WelcomeCouponDiscountStrategy : ICouponDiscountStrategy
    {
        public string CouponCode => "WELCOME";

        public decimal CalculateDiscount(decimal subTotal, Customer customer)
        {
            return customer.CurrentBalance == 0 ? 100m : 0m;
        }
    }
}
