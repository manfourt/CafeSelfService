using CafeSelfService.DTO;

namespace CafeSelfService.Services
{
    // Тексты сообщений об ошибках для пользователя.
    public static class UserMessageMapper
    {
        public static string FromAuthError(AuthErrorCode error)
        {
            switch (error)
            {
                case AuthErrorCode.InvalidLoginOrPasswordFormat:
                    return "Введите логин (3–50 латинских букв, цифр или подчёркиваний) и пароль.";
                case AuthErrorCode.InvalidRegistrationData:
                    return "Имя начните с заглавной буквы. Пароль должен содержать не менее 15 символов.";
                case AuthErrorCode.LoginTaken:
                    return "Этот логин уже занят.";
                case AuthErrorCode.StorageUnavailable:
                    return "Не удалось обратиться к базе данных. Попробуйте позже.";
                case AuthErrorCode.TestAccountNotFound:
                    return "Тестовая учётная запись не найдена.";
                case AuthErrorCode.InvalidCredentials:
                    return "Неверный логин или пароль.";
                default:
                    return "";
            }
        }

        public static string FromCheckoutError(CheckoutErrorCode error)
        {
            switch (error)
            {
                case CheckoutErrorCode.EmptyCart:
                    return "В корзине нет блюд для оплаты.";
                case CheckoutErrorCode.OrderNotAwaitingPayment:
                    return "Заказ должен ожидать оплаты.";
                case CheckoutErrorCode.QuoteChanged:
                    return "Скидка или бонусы изменились. Откройте оплату заново.";
                case CheckoutErrorCode.InsufficientBonuses:
                    return "Недостаточно бонусов. Выберите другой способ оплаты.";
                case CheckoutErrorCode.PaymentDeclined:
                    return "Платёжная система отклонила оплату. Проверьте реквизиты или выберите другой способ.";
                case CheckoutErrorCode.OrderStatusChanged:
                    return "Статус заказа уже изменился или операция недоступна.";
                case CheckoutErrorCode.ManagementAccessDenied:
                    return "Недостаточно прав для управления заказами.";
                case CheckoutErrorCode.CouponAccessDenied:
                    return "Недостаточно прав для создания купонов.";
                case CheckoutErrorCode.CouponInvalidPrice:
                    return "Цена купона должна быть больше нуля.";
                case CheckoutErrorCode.CouponInvalidValidUntil:
                    return "Срок действия купона должен быть в будущем.";
                case CheckoutErrorCode.CouponEmptyComposition:
                    return "Выберите хотя бы одно блюдо для купона.";
                case CheckoutErrorCode.CouponDishNotFound:
                    return "Некоторые блюда купона не найдены в меню.";
                case CheckoutErrorCode.CouponPriceTooHigh:
                    return "Цена купона должна быть меньше обычной стоимости его блюд.";
                case CheckoutErrorCode.CouponNotFound:
                    return "Купон не найден.";
                case CheckoutErrorCode.CouponExpired:
                    return "Срок действия купона истёк.";
                case CheckoutErrorCode.StatisticsAccessDenied:
                    return "Недостаточно прав для просмотра статистики.";
                case CheckoutErrorCode.StatisticsInvalidPeriod:
                    return "Дата окончания не может быть раньше даты начала.";
                default:
                    return "";
            }
        }
    }
}
