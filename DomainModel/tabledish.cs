namespace CafeSelfService.DomainModel
{
    // Таблица tabledish: блюдо меню
    public class tabledish
    {
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string category { get; set; }
        public decimal price { get; set; }
    }
}
