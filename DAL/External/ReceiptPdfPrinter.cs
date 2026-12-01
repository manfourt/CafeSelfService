using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Services;

namespace CafeSelfService.DAL.External
{
    // Сохраняет чек в PDF в папку загрузок.
    public class ReceiptPdfPrinter : IReceiptPrinter
    {
        private const int Width = 302;
        private const int Padding = 16;
        private const int PageLimit = 720;
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        public ReceiptPrintResultDto Save(ReceiptDto receipt)
        {
            try
            {
                Guid downloadsId = new Guid("374DE290-123F-4565-9164-39C4925E467B");
                IntPtr folder;
                Marshal.ThrowExceptionForHR(SHGetKnownFolderPath(ref downloadsId, 0, IntPtr.Zero, out folder));
                string downloads;
                try
                {
                    downloads = Marshal.PtrToStringUni(folder);
                }
                finally
                {
                    Marshal.FreeCoTaskMem(folder);
                }

                string path = Path.Combine(downloads, $"MaKey-{receipt.OrderId}-{DateTime.Now:yyyyMMdd-HHmmssfff}.pdf");
                Write(path, BuildText(receipt));
                return new ReceiptPrintResultDto { Success = true, FilePath = path };
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is COMException)
            {
                return new ReceiptPrintResultDto { Success = false };
            }
        }

        private static string BuildText(ReceiptDto receipt)
        {
            var text = new StringBuilder();
            text.AppendLine("Заказ №" + receipt.OrderId);
            text.AppendLine(receipt.DateTime.ToString("dd.MM.yyyy HH:mm"));
            text.AppendLine("Пользователь: " + receipt.CustomerLogin);
            text.AppendLine();
            foreach (ReceiptItemDto item in receipt.Items)
            {
                text.AppendLine(item.Name);
                text.AppendLine(string.Format(Culture, "{0} × {1:0.00} ₽ = {2:0.00} ₽", item.Quantity, item.Price, item.Total));
            }
            text.AppendLine();
            text.AppendLine(string.Format(Culture, "Сумма: {0:0.00} ₽", receipt.Subtotal));
            if (receipt.Discount > 0)
            {
                text.AppendLine(string.Format(Culture, "Скидка: {0:0.00} ₽", receipt.Discount));
            }
            foreach (ReceiptPaymentDto payment in receipt.Payments)
            {
                text.AppendLine(string.Format(Culture, "{0}: {1:0.00} ₽", PaymentName(payment.Type), payment.Amount));
            }
            text.AppendLine();
            text.Append("ИТОГО: " + string.Format(Culture, "{0:0.00} ₽", receipt.Total));
            return text.ToString();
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

        private static void Write(string path, string text)
        {
            var pages = new List<byte[]>();
            var heights = new List<int>();
            var lines = new List<FormattedText>();
            double height = Padding * 2;
            foreach (string line in ("MaKey\nЧЕК\n------------------------------\n" + text).Split('\n'))
            {
                bool heading = line == "MaKey" || line == "ЧЕК" || line.StartsWith("ИТОГО:", StringComparison.Ordinal);
                var formatted = new FormattedText(line.Length == 0 ? " " : line, Culture, FlowDirection.LeftToRight,
                    new Typeface(new FontFamily("Consolas"), FontStyles.Normal,
                        heading ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal),
                    heading ? 17 : 13, Brushes.Black, 2.0);
                formatted.MaxTextWidth = Width - Padding * 2;
                if (line == "MaKey" || line == "ЧЕК") formatted.TextAlignment = TextAlignment.Center;

                if (height + formatted.Height > PageLimit && lines.Count > 0)
                {
                    AddPage(lines, (int)Math.Ceiling(height), pages, heights);
                    lines.Clear();
                    height = Padding * 2;
                }
                lines.Add(formatted);
                height += formatted.Height;
            }
            AddPage(lines, (int)Math.Ceiling(height), pages, heights);

            using (var buffer = new MemoryStream())
            {
                var offsets = new List<long> { 0 };
                Action<string> writeText = value =>
                {
                    byte[] data = Encoding.ASCII.GetBytes(value);
                    buffer.Write(data, 0, data.Length);
                };
                Action<string> writeObject = value =>
                {
                    offsets.Add(buffer.Position);
                    writeText($"{offsets.Count - 1} 0 obj\n{value}\nendobj\n");
                };
                Action<string, byte[]> writeStreamObject = (dictionary, data) =>
                {
                    offsets.Add(buffer.Position);
                    writeText($"{offsets.Count - 1} 0 obj\n<< {dictionary} /Length {data.Length} >>\nstream\n");
                    buffer.Write(data, 0, data.Length);
                    writeText("\nendstream\nendobj\n");
                };

                writeText("%PDF-1.4\n");
                writeObject("<< /Type /Catalog /Pages 2 0 R >>");
                var kids = new StringBuilder();
                for (int i = 0; i < pages.Count; i++) kids.Append($"{3 + i * 3} 0 R ");
                writeObject($"<< /Type /Pages /Count {pages.Count} /Kids [{kids}] >>");

                for (int i = 0; i < pages.Count; i++)
                {
                    int page = 3 + i * 3;
                    string w = (Width * 0.75).ToString(CultureInfo.InvariantCulture);
                    string h = (heights[i] * 0.75).ToString(CultureInfo.InvariantCulture);
                    writeObject($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {w} {h}] " +
                        $"/Resources << /XObject << /Receipt {page + 1} 0 R >> >> /Contents {page + 2} 0 R >>");
                    writeStreamObject($"/Type /XObject /Subtype /Image /Width {Width * 2} /Height {heights[i] * 2} " +
                        "/ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode", pages[i]);
                    writeStreamObject("", Encoding.ASCII.GetBytes($"q {w} 0 0 {h} 0 0 cm /Receipt Do Q"));
                }

                long xref = buffer.Position;
                writeText($"xref\n0 {offsets.Count}\n0000000000 65535 f \n");
                for (int i = 1; i < offsets.Count; i++) writeText($"{offsets[i]:0000000000} 00000 n \n");
                writeText($"trailer\n<< /Size {offsets.Count} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF");
                using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                {
                    buffer.Position = 0;
                    buffer.CopyTo(file);
                }
            }
        }

        private static void AddPage(List<FormattedText> lines, int height, List<byte[]> pages, List<int> heights)
        {
            var visual = new DrawingVisual();
            using (DrawingContext canvas = visual.RenderOpen())
            {
                canvas.DrawRectangle(Brushes.White, null, new Rect(0, 0, Width, height));
                double y = Padding;
                foreach (FormattedText line in lines)
                {
                    canvas.DrawText(line, new Point(Padding, y));
                    y += line.Height;
                }
            }

            var bitmap = new RenderTargetBitmap(Width * 2, height * 2, 192, 192, PixelFormats.Pbgra32);
            bitmap.Render(visual);
            var jpeg = new JpegBitmapEncoder { QualityLevel = 95 };
            jpeg.Frames.Add(BitmapFrame.Create(bitmap));
            using (var image = new MemoryStream())
            {
                jpeg.Save(image);
                pages.Add(image.ToArray());
            }
            heights.Add(height);
        }

        [DllImport("shell32.dll")]
        private static extern int SHGetKnownFolderPath(ref Guid folderId, uint flags, IntPtr token, out IntPtr path);
    }
}
