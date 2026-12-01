using System.Globalization;
using System.Text;
using Backend.Application.DTOs;

namespace Backend.Infrastructure.Pdf;

// Recibo A4 de un pago real, sin dependencias externas.
public static class FineReceiptPdfGenerator
{
    public static byte[] Generate(FinePaymentReceiptDto receipt)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        var content = new StringBuilder();
        const string dark = "0.141 0.106 0.259";       // #241B42
        const string purple = "0.424 0.361 0.906";     // #6C5CE7
        const string ink = "0.176 0.204 0.212";
        const string muted = "0.365 0.400 0.435";
        const string line = "0.894 0.906 0.925";
        const string pale = "0.953 0.945 1";
        const string green = "0.106 0.420 0.251";
        const string greenPale = "0.918 0.984 0.945";
        const string white = "1 1 1";

        static string Esc(string text)
        {
            var clean = new string((text ?? string.Empty)
                .Select(c => char.IsWhiteSpace(c) ? ' ' :
                    (c >= 32 && c <= 126) || (c >= 160 && c <= 255) ? c : '?').ToArray());
            return clean.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        }
        static string Money(decimal amount) => "Bs " + amount.ToString("0.00", CultureInfo.InvariantCulture);
        void Text(int x, int y, string value, int size = 11, bool bold = false, string color = ink)
        {
            content.Append($"{color} rg BT /{(bold ? "F2" : "F1")} {size} Tf 1 0 0 1 {x} {y} Tm ({Esc(value)}) Tj ET\n");
        }
        void Rect(int x, int y, int w, int h, string fill)
        {
            content.Append($"{fill} rg {x} {y} {w} {h} re f\n");
        }
        void Rule(int y) => content.Append($"{line} RG 0.8 w 48 {y} m 547 {y} l S\n");
        void Stroke(string color, string path) => content.Append($"{color} RG 1.4 w 1 J 1 j {path} S\n");

        // Encabezado: identidad visual de la aplicación y símbolo de libro.
        Rect(0, 704, 595, 138, dark);
        Rect(0, 704, 595, 5, purple);
        Rect(48, 773, 38, 38, purple);
        Stroke(white, "56 782 m 56 801 l 61 803 l 67 800 l 73 803 l 78 801 l 78 782 l 73 784 l 67 781 l 61 784 l h 67 781 m 67 800 l");
        Text(98, 796, "BIBLIOTECA", 16, true, white);
        Text(98, 780, "Sistema de gestión bibliotecaria", 9, false, "0.86 0.84 0.98");
        Text(48, 737, "Comprobante de pago", 25, true, white);
        Text(48, 719, "Multa por devolución fuera de plazo", 10, false, "0.86 0.84 0.98");

        // Identificación del recibo. Se reserva espacio para números largos.
        Rect(48, 604, 499, 82, pale);
        Rect(48, 604, 4, 82, purple);
        Text(64, 668, "NÚMERO DE RECIBO", 9, true, muted);
        var numberY = 650;
        foreach (var part in Wrap(receipt.ReceiptNumber, 25))
        {
            Text(64, numberY, part, 11, true, dark);
            numberY -= 13;
        }
        Text(365, 668, "FECHA Y HORA DE PAGO", 9, true, muted);
        Text(365, 650, receipt.PaidAt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), 13, true, dark);
        Text(365, 632, receipt.PaidAt.ToString("HH:mm", CultureInfo.InvariantCulture), 11, false, dark);

        // Ajuste de líneas para nombres y títulos largos, sin cortar datos.
        var rows = new (string Label, string Value)[]
        {
            ("Lector", receipt.BorrowerName),
            ("Libro", receipt.BookTitle),
            ("Cobrado por", receipt.LibrarianName)
        };
        var fontSize = 11;
        var leading = 15;
        var maxChars = 32;
        var wrapped = rows.Select(row => Wrap(row.Value, maxChars).ToArray()).ToArray();
        // Las columnas de la BD limitan los nombres a 50 caracteres por campo
        // y el título a 150. Este modo compacto cubre valores largos.
        if (wrapped.Sum(parts => parts.Length * leading + 14) > 216)
        {
            fontSize = 10;
            leading = 12;
            maxChars = 35;
            wrapped = rows.Select(row => Wrap(row.Value, maxChars).ToArray()).ToArray();
        }
        if (wrapped.Sum(parts => parts.Length * leading + 14) > 216)
        {
            fontSize = 9;
            leading = 11;
            maxChars = 39;
            wrapped = rows.Select(row => Wrap(row.Value, maxChars).ToArray()).ToArray();
        }
        Text(48, 578, "01", 11, true, purple);
        Text(75, 578, "Datos del pago", 14, true, dark);
        var cursor = 554;
        for (var i = 0; i < rows.Length; i++)
        {
            Text(48, cursor, rows[i].Label, 10, false, muted);
            foreach (var part in wrapped[i])
            {
                Text(194, cursor, part, fontSize, true);
                cursor -= leading;
            }
            Rule(cursor + 2);
            cursor -= 14;
        }

        // Detalle de la multa: importes y días provienen del pago persistido.
        Text(48, cursor - 4, "02", 11, true, purple);
        Text(75, cursor - 4, "Detalle de la multa", 14, true, dark);
        var detailTop = cursor - 18;
        Rect(48, detailTop - 74, 499, 74, "0.969 0.973 0.988");
        Text(64, detailTop - 18, "MOTIVO", 9, true, muted);
        Text(64, detailTop - 36, "Devolución fuera de plazo", 11, true);
        Text(64, detailTop - 59, "Días hábiles de retraso", 10, false, muted);
        Text(213, detailTop - 59, receipt.OverdueDays.ToString(CultureInfo.InvariantCulture), 11, true);
        Text(365, detailTop - 18, "TARIFA DIARIA", 9, true, muted);
        Text(365, detailTop - 36, Money(receipt.DailyRate), 12, true);

        var totalTop = detailTop - 90;
        Rect(48, totalTop - 80, 499, 80, dark);
        Text(64, totalTop - 20, "TOTAL PAGADO", 10, true, "0.86 0.84 0.98");
        Text(64, totalTop - 53, Money(receipt.Amount), 27, true, white);
        Rect(386, totalTop - 49, 145, 27, greenPale);
        Stroke(green, $"397 {totalTop - 35} m 401 {totalTop - 39} l 408 {totalTop - 31} l");
        Text(415, totalTop - 39, "PAGO REGISTRADO", 9, true, green);

        // Pie institucional. El estado corresponde al pago, no al saldo total de la deuda.
        Rule(74);
        Text(48, 57, "Comprobante emitido desde un pago registrado en el sistema.", 9, false, muted);
        Text(48, 42, "Puede volver a descargarse desde el detalle del préstamo.", 9, false, muted);
        Text(518, 42, "1 / 1", 9, false, muted);

        var streamBytes = Encoding.Latin1.GetBytes(content.ToString());
        using var pdf = new MemoryStream();
        void Write(string value)
        {
            var bytes = Encoding.ASCII.GetBytes(value);
            pdf.Write(bytes, 0, bytes.Length);
        }

        Write("%PDF-1.4\n");
        var offsets = new long[7];
        void Obj(int n, string body)
        {
            offsets[n] = pdf.Position;
            Write($"{n} 0 obj\n{body}\nendobj\n");
        }
        Obj(1, "<< /Type /Catalog /Pages 2 0 R >>");
        Obj(2, "<< /Type /Pages /Kids [3 0 R] /Count 1 >>");
        Obj(3, "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R /F2 5 0 R >> >> /Contents 6 0 R >>");
        Obj(4, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");
        Obj(5, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>");
        offsets[6] = pdf.Position;
        Write($"6 0 obj\n<< /Length {streamBytes.Length} >>\nstream\n");
        pdf.Write(streamBytes, 0, streamBytes.Length);
        Write("\nendstream\nendobj\n");
        var xrefOffset = pdf.Position;
        Write("xref\n0 7\n0000000000 65535 f \n");
        for (var i = 1; i <= 6; i++) Write($"{offsets[i]:0000000000} 00000 n \n");
        Write($"trailer\n<< /Size 7 /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF\n");
        return pdf.ToArray();
    }

    private static IEnumerable<string> Wrap(string text, int maxLength)
    {
        var words = (text ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var line = new StringBuilder();
        foreach (var word in words)
        {
            // Evita que una palabra excesivamente larga salga de la página.
            if (word.Length > maxLength)
            {
                if (line.Length > 0) { yield return line.ToString(); line.Clear(); }
                for (var i = 0; i < word.Length; i += maxLength)
                    yield return word.Substring(i, Math.Min(maxLength, word.Length - i));
                continue;
            }
            if (line.Length + word.Length + (line.Length == 0 ? 0 : 1) > maxLength)
            {
                yield return line.ToString();
                line.Clear();
            }
            if (line.Length > 0) line.Append(' ');
            line.Append(word);
        }
        if (line.Length > 0) yield return line.ToString();
        if (words.Length == 0) yield return "-";
    }
}
