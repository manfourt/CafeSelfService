namespace CafeSelfService.DomainModel
{
    // Таблица tableorderitem: позиция заказа
    public class tableorderitem
    {
        public int id { get; set; }
        public int id_order { get; set; }
        public int id_dish { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }
    }
}
