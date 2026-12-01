namespace CafeSelfService.DTO
{
    // Процент скидки и доступные бонусы клиента.
    public class CustomerBenefitsDto
    {
        public decimal DiscountPercent { get; set; }
        public decimal BonusBalance { get; set; }
    }
}
