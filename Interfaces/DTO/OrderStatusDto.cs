namespace CafeSelfService.DTO
{
    public enum OrderStatusDto : short
    {
        Unpaid = 0,
        Paid = 1,
        Created = 2,
        Confirmed = 3,
        Ready = 4,
        Completed = 5,
        Cancelled = 6
    }
}
