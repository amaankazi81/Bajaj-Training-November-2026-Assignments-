using System.Globalization;
using System.Text;

namespace eCommerce.Mvc.UI.Areas.Carts.Models;

public static class InvoicePdfBuilder
{
    public static byte[] Build(InvoiceViewModel invoice)
    {
        var lines = new List<string>
        {
            "ShopNext - Payment Invoice",
            $"Order: {invoice.OrderId}",
            $"Payment: {invoice.PaymentId}",
            $"Date: {invoice.PaidAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)}",
            "",
            "Items:"
        };

        lines.AddRange(invoice.Items.Select(item =>
            $"{item.ProductName} (size {item.Size}) x {item.Quantity} - INR {item.TotalPrice:N2}"));
        lines.Add("");
        lines.Add($"Total paid: INR {invoice.Total:N2}");

        var content = new StringBuilder("BT /F1 12 Tf 50 790 Td 18 TL\n");
        foreach (var line in lines)
        {
            content.Append('(').Append(Escape(line)).AppendLine(") Tj T* ");
        }
        content.Append("ET");

        var stream = Encoding.ASCII.GetBytes(content.ToString() + "\n");
        var objects = new[]
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
            $"<< /Length {stream.Length} >>\nstream\n{content}\nendstream"
        };

        using var pdf = new MemoryStream();
        using var writer = new StreamWriter(pdf, Encoding.ASCII, 1024, true);
        writer.WriteLine("%PDF-1.4");
        var offsets = new List<long> { 0 };
        for (var index = 0; index < objects.Length; index++)
        {
            writer.Flush();
            offsets.Add(pdf.Position);
            writer.WriteLine($"{index + 1} 0 obj");
            writer.WriteLine(objects[index]);
            writer.WriteLine("endobj");
        }

        writer.Flush();
        var xrefOffset = pdf.Position;
        writer.WriteLine($"xref\n0 {objects.Length + 1}\n0000000000 65535 f ");
        foreach (var offset in offsets.Skip(1))
        {
            writer.WriteLine($"{offset:D10} 00000 n ");
        }
        writer.WriteLine($"trailer\n<< /Size {objects.Length + 1} /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF");
        writer.Flush();
        return pdf.ToArray();
    }

    private static string Escape(string value)
    {
        var asciiValue = new string(value.Select(character => character <= 127 ? character : '?').ToArray());
        return asciiValue.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }
}
