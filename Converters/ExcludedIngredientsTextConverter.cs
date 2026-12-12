using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace CafeSelfService.Converters
{
    // Формирует подпись исключённых ингредиентов для корзины.
    public class ExcludedIngredientsTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            IEnumerable<string> names = value as IEnumerable<string>;
            if (names == null)
            {
                return "";
            }
            List<string> excluded = names.Where(name => !string.IsNullOrWhiteSpace(name)).ToList();
            return excluded.Count == 0 ? "" : "Без: " + string.Join(", ", excluded);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
