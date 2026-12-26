using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Services;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace CafeSelfService.DAL.External
{
    // Печатает простой текстовый чек MaKey: ширина 80 мм, высота по содержимому.
    public class ReceiptPdfPrinter : IReceiptPrinter
    {
        private const double Width = 226.77;
        private const double Margin = 14;
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");
        private readonly XFont titleFont = new XFont("Segoe UI", 18, XFontStyleEx.Bold);
        private readonly XFont headingFont = new XFont("Segoe UI", 10, XFontStyleEx.Bold);
        private readonly XFont bodyFont = new XFont("Segoe UI", 9, XFontStyleEx.Regular);
        private readonly XFont smallFont = new XFont("Segoe UI", 8, XFontStyleEx.Regular);
        private readonly XFont totalFont = new XFont("Segoe UI", 12, XFontStyleEx.Bold);

        public ReceiptPrintResultDto Save(ReceiptDto receipt)
        {
            try
            {
                byte[] pdf = CreatePdf(receipt);
                string name = string.Format("MaKey-{0}-{1:yyyyMMdd-HHmmssfff}.pdf", receipt.OrderId, DateTime.Now);
                string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "info");
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, name);
                using (var file = new FileStream(path, FileMode.CreateNew))
                {
                    file.Write(pdf, 0, pdf.Length);
                }
                return new ReceiptPrintResultDto { Success = true };
            }
            catch (Exception)
            {
                // Не удалось сформировать или сохранить чек.
            }
            return new ReceiptPrintResultDto { Success = false };
        }

        private byte[] CreatePdf(ReceiptDto receipt)
        {
            // Сначала измеряем строки на временной странице, затем создаём страницу нужной высоты.
            List<Line> lines;
            using (var measureDocument = new PdfDocument())
            {
                PdfPage page = measureDocument.AddPage();
                page.Width = XUnit.FromPoint(Width);
                page.Height = XUnit.FromPoint(200);
                using (XGraphics graphics = XGraphics.FromPdfPage(page))
                {
                    lines = BuildLines(receipt, graphics);
                }
            }

            double height = Margin * 2 + lines.Sum(line => line.Before + line.Height + line.After);
            using (var document = new PdfDocument())
            {
                document.Info.Title = "Чек MaKey №" + receipt.OrderId;
                document.Info.Creator = "CafeSelfService";
                PdfPage page = document.AddPage();
                page.Width = XUnit.FromPoint(Width);
                page.Height = XUnit.FromPoint(Math.Max(height, 60));
                using (XGraphics graphics = XGraphics.FromPdfPage(page))
                {
                    double y = Margin;
                    foreach (Line line in lines)
                    {
                        y += line.Before;
                        double x = line.Center ? (Width - graphics.MeasureString(line.Text, line.Font).Width) / 2 : Margin;
                        graphics.DrawString(line.Text, line.Font, XBrushes.Black, x, y, XStringFormats.TopLeft);
                        y += line.Height + line.After;
                    }
                }

                using (var stream = new MemoryStream())
                {
                    document.Save(stream, false);
                    return stream.ToArray();
                }
            }
        }

        private List<Line> BuildLines(ReceiptDto receipt, XGraphics graphics)
        {
            var lines = new List<Line>();

            void Add(string text, XFont font, bool center = false, double before = 0, double after = 0)
            {
                AddWrapped(lines, graphics, text, font, center, before, after);
            }

            void Separator()
            {
                Add("______________________________________________________", bodyFont, true, 4, 4);
            }

            Add("MaKey", titleFont, true);
            Add("ЧЕК", headingFont, true, after: 3);
            Separator();
            Add("Заказ №" + receipt.OrderId, headingFont, before: 3);
            Add(receipt.DateTime.ToString("dd.MM.yyyy HH:mm", Culture), bodyFont);
            Add("Пользователь: " + receipt.CustomerLogin, smallFont, after: 4);

            foreach (ReceiptItemDto item in receipt.Items)
            {
                Add(item.Name, headingFont, before: 3);
                Add(string.Format(Culture, "{0} × {1:0.00} ₽ = {2:0.00} ₽", item.Quantity, item.Price, item.Total), bodyFont);
                if (item.ExcludedIngredients != null && item.ExcludedIngredients.Count > 0)
                {
                    Add("Без: " + string.Join(", ", item.ExcludedIngredients), smallFont);
                }
                Add("", smallFont);
            }

            if (receipt.AutomaticDiscountLines != null && receipt.AutomaticDiscountLines.Count > 0)
            {
                Separator();
                Add("Скидка:", headingFont, before: 3);
                foreach (AutomaticDiscountLineDto discount in receipt.AutomaticDiscountLines)
                {
                    Add(string.Format(Culture, "{0} × {1}: −{2:0.00} ₽ ({3:0}%)",
                        discount.DishName, discount.Quantity, discount.DiscountAmount, discount.DiscountPercent), smallFont);
                }
            }

            if (receipt.CouponId.HasValue)
            {
                Separator();
                Add("Купон №" + receipt.CouponId.Value, headingFont, before: 3);
                if (receipt.CouponItems != null && receipt.CouponItems.Count > 0)
                {
                    Add("Состав: " + string.Join(", ", receipt.CouponItems), bodyFont);
                }
                Add(string.Format(Culture, "Цена купона: {0:0.00} ₽", receipt.CouponPrice), bodyFont);
            }

            Separator();
            Add(string.Format(Culture, "Сумма: {0:0.00} ₽", receipt.Subtotal), bodyFont);
            if (receipt.Discount > 0)
            {
                Add(string.Format(Culture, "Скидка: {0:0.00} ₽", receipt.Discount), bodyFont);
            }
            foreach (ReceiptPaymentDto payment in receipt.Payments)
            {
                string name = payment.Type == PaymentType.Bonus ? "Бонусами" : payment.Type == PaymentType.Cash ? "Наличные" : "Карта";
                Add(string.Format(Culture, "{0}: {1:0.00} ₽", name, payment.Amount), bodyFont);
            }
            Separator();
            Add(string.Format(Culture, "ИТОГО: {0:0.00} ₽", receipt.Total), totalFont, before: 1);
            if (receipt.IsCustomerAccount)
            {
                Add(string.Format(Culture, "Начислено бонусов: {0:0.00}", receipt.AccruedBonus), bodyFont, before: 4);
            }
            return lines;
        }

        private static void AddWrapped(List<Line> lines, XGraphics graphics, string text, XFont font, bool center, double before, double after)
        {
            double height = graphics.MeasureString("Ag", font).Height;
            var parts = new List<string>();
            string current = "";
            foreach (string word in (text ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string candidate = current.Length == 0 ? word : current + " " + word;
                if (current.Length > 0 && graphics.MeasureString(candidate, font).Width > Width - Margin * 2)
                {
                    parts.Add(current);
                    current = word;
                }
                else
                {
                    current = candidate;
                }
            }
            parts.Add(current);
            for (int i = 0; i < parts.Count; i++)
            {
                lines.Add(new Line
                {
                    Text = parts[i],
                    Font = font,
                    Center = center,
                    Height = height,
                    Before = i == 0 ? before : 0,
                    After = i == parts.Count - 1 ? after : 0
                });
            }
        }

        private sealed class Line
        {
            public string Text;
            public XFont Font;
            public bool Center;
            public double Height;
            public double Before;
            public double After;
        }
    }
}
