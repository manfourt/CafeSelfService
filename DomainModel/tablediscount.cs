namespace CafeSelfService.DomainModel
{
    // Таблица tablediscount: персональная скидка клиента
    public class tablediscount
    {
        public string customer { get; set; }
        public short customer_type { get; set; }
        public decimal percent { get; set; }

        public virtual tableuser User { get; set; }
    }
}
