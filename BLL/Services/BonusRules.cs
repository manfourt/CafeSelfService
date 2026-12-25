using System;

namespace CafeSelfService.BLL.Services
{
    // Правила бонусной программы: 1 бонус равен 1 рублю.
    public static class BonusRules
    {
        public const decimal AccrualRate = 0.25m;

        // Начисляем четверть суммы, фактически оплаченной картой или наличными.
        public static decimal CalculateAccrual(decimal paidByMoney)
        {
            if (paidByMoney <= 0m)
            {
                return 0m;
            }

            return Math.Round(paidByMoney * AccrualRate, 2, MidpointRounding.AwayFromZero);
        }
    }
}
