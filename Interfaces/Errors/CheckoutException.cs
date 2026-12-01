using System;
using CafeSelfService.DTO;

namespace CafeSelfService.Interfaces.Errors
{
    // Ошибка при оформлении или оплате заказа.
    public class CheckoutException : Exception
    {
        public CheckoutException(CheckoutErrorCode errorCode)
            : base(errorCode.ToString())
        {
            ErrorCode = errorCode;
        }

        public CheckoutErrorCode ErrorCode { get; private set; }
    }
}
