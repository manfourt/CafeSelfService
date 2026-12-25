using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Services;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace CafeSelfService.DAL.External
{
    // Сохраняет чек в PDF в доступную папку.
    public class ReceiptPdfPrinter : IReceiptPrinter
    {
        private const double PageWidth = 226.77;
        private const double Margin = 14;
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        private readonly XFont titleFont = new XFont("Segoe UI", 18, XFontStyleEx.Bold);
        private readonly XFont subtitleFont = new XFont("Segoe UI", 10, XFontStyleEx.Bold);
        private readonly XFont headingFont = new XFont("Segoe UI", 10, XFontStyleEx.Bold);
        private readonly XFont bodyFont = new XFont("Segoe UI", 9, XFontStyleEx.Regular);
        private readonly XFont smallFont = new XFont("Segoe UI", 8, XFontStyleEx.Regular);
        private readonly XFont totalFont = new XFont("Segoe UI", 12, XFontStyleEx.Bold);
        private readonly XPen rulePen = new XPen(XColor.FromArgb(180, 180, 180), 0.6);

        public ReceiptPrintResultDto Save(ReceiptDto receipt)
        {
            byte[] pdf;
            try
            {
                pdf = CreatePdf(receipt);
            }
            catch (Exception)
            {
                return new ReceiptPrintResultDto { Success = false };
            }

            string fileName = string.Format("MaKey-{0}-{1:yyyyMMdd-HHmmssfff}.pdf", receipt.OrderId, DateTime.Now);
            foreach (string directory in GetReceiptDirectories())
            {
                try
                {
                    Directory.CreateDirectory(directory);
                    string path = Path.Combine(directory, fileName);
                    using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                    {
                        file.Write(pdf, 0, pdf.Length);
                    }
                    return new ReceiptPrintResultDto { Success = true, FilePath = path };
                }
                catch (Exception ex) when (IsStorageError(ex))
                {
                    // Пробуем следующую папку.
                }
            }
            return new ReceiptPrintResultDto { Success = false };
        }

        private byte[] CreatePdf(ReceiptDto receipt)
        {
            // Сначала раскладываем текст по строкам на временной странице.
            var measureDocument = new PdfDocument();
            PdfPage measurePage = measureDocument.AddPage();
            measurePage.Width = XUnit.FromPoint(PageWidth);
            measurePage.Height = XUnit.FromPoint(200);

            List<RenderedLine> lines;
            using (XGraphics graphics = XGraphics.FromPdfPage(measurePage))
            {
                lines = BuildLines(receipt, graphics);
            }

            double pageHeight = Margin * 2;
            foreach (RenderedLine line in lines)
            {
                pageHeight += line.SpaceBefore + line.Height + line.SpaceAfter;
            }

            var document = new PdfDocument();
            document.Info.Title = "Чек MaKey №" + receipt.OrderId;
            document.Info.Creator = "CafeSelfService";
            PdfPage page = document.AddPage();
            page.Width = XUnit.FromPoint(PageWidth);
            page.Height = XUnit.FromPoint(Math.Max(pageHeight, 60));

            using (XGraphics graphics = XGraphics.FromPdfPage(page))
            {
                double y = Margin;
                foreach (RenderedLine line in lines)
                {
                    y += line.SpaceBefore;
                    if (line.IsRule)
                    {
                        graphics.DrawLine(rulePen, Margin, y, PageWidth - Margin, y);
                    }
                    else
                    {
                        double x = line.Center
                            ? (PageWidth - graphics.MeasureString(line.Text, line.Font).Width) / 2
                            : Margin;
                        graphics.DrawString(line.Text, line.Font, XBrushes.Black, x, y, XStringFormats.TopLeft);
                    }
                    y += line.Height + line.SpaceAfter;
                }
            }

            using (var stream = new MemoryStream())
            {
                document.Save(stream, false);
                return stream.ToArray();
            }
        }

        private List<RenderedLine> BuildLines(ReceiptDto receipt, XGraphics graphics)
        {
            var lines = new List<RenderedLine>();
            AddText(lines, graphics, "MaKey", titleFont, true);
            AddText(lines, graphics, "ЧЕК", subtitleFont, true, 0, 3);
            AddRule(lines);
            AddText(lines, graphics, "Заказ №" + receipt.OrderId, headingFont, false, 3);
            AddText(lines, graphics, receipt.DateTime.ToString("dd.MM.yyyy HH:mm", Culture), bodyFont);
            AddText(lines, graphics, "Пользователь: " + receipt.CustomerLogin, smallFont, false, 0, 4);

            foreach (ReceiptItemDto item in receipt.Items)
            {
                AddText(lines, graphics, item.Name, headingFont, false, 3);
                AddText(lines, graphics, string.Format(Culture, "{0} × {1:0.00} ₽ = {2:0.00} ₽", item.Quantity, item.Price, item.Total), bodyFont);
                if (item.ExcludedIngredients != null && item.ExcludedIngredients.Count > 0)
                {
                    AddText(lines, graphics, "Без: " + string.Join(", ", item.ExcludedIngredients), smallFont);
                }
                AddText(lines, graphics, "", smallFont);
            }

            if (receipt.AutomaticDiscountLines != null && receipt.AutomaticDiscountLines.Count > 0)
            {
                AddRule(lines);
                AddText(lines, graphics, "Скидка:", headingFont, false, 3);
                foreach (AutomaticDiscountLineDto discount in receipt.AutomaticDiscountLines)
                {
                    AddText(lines, graphics, string.Format(Culture, "{0} × {1}: −{2:0.00} ₽ ({3:0}%)",
                        discount.DishName, discount.Quantity, discount.DiscountAmount, discount.DiscountPercent), smallFont);
                }
            }

            if (receipt.CouponId.HasValue)
            {
                AddRule(lines);
                AddText(lines, graphics, "Купон №" + receipt.CouponId.Value, headingFont, false, 3);
                if (receipt.CouponItems != null && receipt.CouponItems.Count > 0)
                {
                    AddText(lines, graphics, "Состав: " + string.Join(", ", receipt.CouponItems), bodyFont);
                }
                AddText(lines, graphics, string.Format(Culture, "Цена купона: {0:0.00} ₽", receipt.CouponPrice), bodyFont);
            }

            AddRule(lines);
            AddText(lines, graphics, string.Format(Culture, "Сумма: {0:0.00} ₽", receipt.Subtotal), bodyFont);
            if (receipt.Discount > 0)
            {
                AddText(lines, graphics, string.Format(Culture, "Скидка: {0:0.00} ₽", receipt.Discount), bodyFont);
            }
            foreach (ReceiptPaymentDto payment in receipt.Payments)
            {
                AddText(lines, graphics, string.Format(Culture, "{0}: {1:0.00} ₽", PaymentName(payment.Type), payment.Amount), bodyFont);
            }
            AddRule(lines);
            AddText(lines, graphics, string.Format(Culture, "ИТОГО: {0:0.00} ₽", receipt.Total), totalFont, false, 1);
            if (receipt.BonusBalanceAfter.HasValue)
            {
                AddText(lines, graphics, string.Format(Culture, "Начислено бонусов: {0:0.00}", receipt.AccruedBonus), bodyFont, false, 4);
            }
            return lines;
        }

        private static void AddText(List<RenderedLine> lines, XGraphics graphics, string text, XFont font,
            bool center = false, double spaceBefore = 0, double spaceAfter = 0)
        {
            double lineHeight = graphics.MeasureString("Ag", font).Height;
            if (string.IsNullOrEmpty(text))
            {
                lines.Add(new RenderedLine { Text = "", Font = font, Height = lineHeight, SpaceBefore = spaceBefore, SpaceAfter = spaceAfter });
                return;
            }

            List<string> parts = WrapText(graphics, text, font, PageWidth - Margin * 2);
            for (int i = 0; i < parts.Count; i++)
            {
                lines.Add(new RenderedLine
                {
                    Text = parts[i],
                    Font = font,
                    Center = center,
                    Height = lineHeight,
                    SpaceBefore = i == 0 ? spaceBefore : 0,
                    SpaceAfter = i == parts.Count - 1 ? spaceAfter : 0
                });
            }
        }

        private static void AddRule(List<RenderedLine> lines)
        {
            lines.Add(new RenderedLine { IsRule = true, Height = 0.6, SpaceBefore = 4, SpaceAfter = 4 });
        }

        private static List<string> WrapText(XGraphics graphics, string text, XFont font, double maxWidth)
        {
            var lines = new List<string>();
            string current = "";
            foreach (string word in text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string candidate = current.Length == 0 ? word : current + " " + word;
                if (current.Length == 0 || graphics.MeasureString(candidate, font).Width <= maxWidth)
                {
                    current = candidate;
                }
                else
                {
                    lines.Add(current);
                    current = word;
                }
            }
            if (current.Length > 0)
            {
                lines.Add(current);
            }
            return lines;
        }

        private static IEnumerable<string> GetReceiptDirectories()
        {
            string downloads = TryGetDownloadsDirectory();
            if (!string.IsNullOrWhiteSpace(downloads))
            {
                yield return downloads;
            }

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!string.IsNullOrWhiteSpace(localAppData))
            {
                yield return Path.Combine(localAppData, "MaKey", "Checks");
            }
            yield return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Checks");
        }

        private static string TryGetDownloadsDirectory()
        {
            try
            {
                Guid downloadsId = new Guid("374DE290-123F-4565-9164-39C4925E467B");
                IntPtr folder;
                Marshal.ThrowExceptionForHR(SHGetKnownFolderPath(ref downloadsId, 0, IntPtr.Zero, out folder));
                try
                {
                    return Marshal.PtrToStringUni(folder);
                }
                finally
                {
                    Marshal.FreeCoTaskMem(folder);
                }
            }
            catch (Exception ex) when (ex is COMException || ex is DllNotFoundException || ex is EntryPointNotFoundException)
            {
                return null;
            }
        }

        private static bool IsStorageError(Exception ex)
        {
            return ex is IOException || ex is UnauthorizedAccessException || ex is COMException ||
                   ex is NotSupportedException || ex is ArgumentException;
        }

        private static string PaymentName(PaymentType type)
        {
            switch (type)
            {
                case PaymentType.Bonus: return "Бонусами";
                case PaymentType.Cash: return "Наличные";
                default: return "Карта";
            }
        }

        private sealed class RenderedLine
        {
            public string Text;
            public XFont Font;
            public bool Center;
            public bool IsRule;
            public double Height;
            public double SpaceBefore;
            public double SpaceAfter;
        }

        [DllImport("shell32.dll")]
        private static extern int SHGetKnownFolderPath(ref Guid folderId, uint flags, IntPtr token, out IntPtr path);
    }
}
