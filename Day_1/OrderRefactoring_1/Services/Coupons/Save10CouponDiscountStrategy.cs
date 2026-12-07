using OrderRefactoring_1.Models;

namespace OrderRefactoring_1.Services.Coupons
{
    public class Save10CouponDiscountStrategy : ICouponDiscountStrategy
    {
        public string CouponCode => "SAVE10";

        public decimal CalculateDiscount(decimal subTotal, Customer customer)
        {
            return subTotal * 0.10m;
        }
    }
}
