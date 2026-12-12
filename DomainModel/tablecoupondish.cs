namespace CafeSelfService.DomainModel
{
    // Таблица tablecoupondish: состав купона
    public class tablecoupondish
    {
        public int id_coupon { get; set; }
        public int id_dish { get; set; }

        public virtual tablecoupon Coupon { get; set; }
        public virtual tabledish Dish { get; set; }
    }
}
