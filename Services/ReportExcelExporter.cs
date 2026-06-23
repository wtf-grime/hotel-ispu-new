using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml;
using DTO;

namespace ispu_hotel_new.Services;

public static class ReportExcelExporter
{
    public static void ExportBookingsByPeriod(IEnumerable<BookingsByPeriod> rows, string fileName)
    {
        using FileStream stream = File.Create(fileName);
        using ZipArchive archive = new(stream, ZipArchiveMode.Create);

        AddText(archive, "[Content_Types].xml", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
              <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
              <Default Extension="xml" ContentType="application/xml"/>
              <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
              <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
              <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
            </Types>
            """);
        AddText(archive, "_rels/.rels", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
              <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
            </Relationships>
            """);
        AddText(archive, "xl/_rels/workbook.xml.rels", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
              <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
              <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
            </Relationships>
            """);
        AddText(archive, "xl/workbook.xml", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
              <sheets>
                <sheet name="Отчет броней" sheetId="1" r:id="rId1"/>
              </sheets>
            </workbook>
            """);
        AddText(archive, "xl/styles.xml", """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
              <fonts count="2"><font><sz val="11"/><name val="Calibri"/></font><font><b/><sz val="11"/><name val="Calibri"/></font></fonts>
              <fills count="1"><fill><patternFill patternType="none"/></fill></fills>
              <borders count="1"><border><left/><right/><top/><bottom/><diagonal/></border></borders>
              <cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs>
              <cellXfs count="3"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/><xf numFmtId="0" fontId="1" fillId="0" borderId="0" applyFont="1"/><xf numFmtId="14" fontId="0" fillId="0" borderId="0" applyNumberFormat="1"/></cellXfs>
            </styleSheet>
            """);
        AddText(archive, "xl/worksheets/sheet1.xml", BuildWorksheet(rows));
    }

    private static string BuildWorksheet(IEnumerable<BookingsByPeriod> rows)
    {
        StringBuilder xml = new();
        xml.Append("""<?xml version="1.0" encoding="UTF-8" standalone="yes"?><worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><cols><col min="1" max="1" width="10" customWidth="1"/><col min="2" max="4" width="14" customWidth="1"/><col min="5" max="5" width="28" customWidth="1"/><col min="6" max="6" width="18" customWidth="1"/></cols><sheetData>""");
        xml.Append("<row r=\"1\">");
        string[] headers = ["Id", "Дата брони", "Дата заезда", "Дата выезда", "Название номера", "Стоимость брони"];
        for (int i = 0; i < headers.Length; i++)
        {
            AppendInlineString(xml, 1, i + 1, headers[i], 1);
        }
        xml.Append("</row>");

        int rowIndex = 2;
        foreach (BookingsByPeriod row in rows)
        {
            xml.Append(CultureInfo.InvariantCulture, $"<row r=\"{rowIndex}\">");
            AppendNumber(xml, rowIndex, 1, row.booking_id);
            AppendDate(xml, rowIndex, 2, row.booking_date);
            AppendDate(xml, rowIndex, 3, row.check_in_date);
            AppendDate(xml, rowIndex, 4, row.check_out_date);
            AppendInlineString(xml, rowIndex, 5, row.room_name ?? string.Empty);
            AppendNumber(xml, rowIndex, 6, row.price);
            xml.Append("</row>");
            rowIndex++;
        }

        xml.Append("</sheetData></worksheet>");
        return xml.ToString();
    }

    private static void AppendInlineString(StringBuilder xml, int row, int column, string value, int style = 0)
    {
        xml.Append(CultureInfo.InvariantCulture, $"<c r=\"{Cell(row, column)}\" t=\"inlineStr\" s=\"{style}\"><is><t>");
        xml.Append(XmlEscape(value));
        xml.Append("</t></is></c>");
    }

    private static void AppendNumber(StringBuilder xml, int row, int column, decimal value)
    {
        xml.Append(CultureInfo.InvariantCulture, $"<c r=\"{Cell(row, column)}\"><v>{value}</v></c>");
    }

    private static void AppendDate(StringBuilder xml, int row, int column, DateTime value)
    {
        double serial = value.ToOADate();
        xml.Append(CultureInfo.InvariantCulture, $"<c r=\"{Cell(row, column)}\" s=\"2\"><v>{serial}</v></c>");
    }

    private static string Cell(int row, int column)
    {
        StringBuilder name = new();
        int value = column;
        while (value > 0)
        {
            value--;
            name.Insert(0, (char)('A' + value % 26));
            value /= 26;
        }

        name.Append(row);
        return name.ToString();
    }

    private static string XmlEscape(string value)
    {
        return SecurityElementEscape(value);
    }

    private static string SecurityElementEscape(string value)
    {
        return System.Security.SecurityElement.Escape(value) ?? string.Empty;
    }

    private static void AddText(ZipArchive archive, string path, string content)
    {
        ZipArchiveEntry entry = archive.CreateEntry(path, CompressionLevel.Optimal);
        using StreamWriter writer = new(entry.Open(), new UTF8Encoding(false));
        writer.Write(content);
    }
}
