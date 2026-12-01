using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Services
{
    // Сохранение чека.
    public interface IReceiptPrinter
    {
        ReceiptPrintResultDto Save(ReceiptDto receipt);
    }
}
