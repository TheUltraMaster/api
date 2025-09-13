using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using Proyecto.Data;
using Proyecto.Models;

namespace Proyecto.Services;

public class ExportService : IExportService
{
    private readonly ProyectoContext _context;

    public ExportService(ProyectoContext context)
    {
        _context = context;
    }

    public async Task<List<HojaExportDto>> GetHojasForExportAsync()
    {
        return await _context.Hojas
            .Include(h => h.IdEnfermedadNavigation)
            .Select(h => new HojaExportDto
            {
                Id = h.Id,
                Confianza = h.Confianza,
                Luminosidad = h.Luminosidad,
                Rojo = h.Rojo,
                Verde = h.Verde,
                Azul = h.Azul,
                IdEnfermedad = h.IdEnfermedad,
                NombreEnfermedad = h.IdEnfermedadNavigation.Nombre,
                ClassnameEnfermedad = h.IdEnfermedadNavigation.Classname
            })
            .OrderBy(h => h.Id)
            .ToListAsync();
    }

    public async Task<byte[]> ExportHojasToExcelAsync()
    {
        var hojas = await GetHojasForExportAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Hojas");

        // Configurar encabezados
        var headers = new[]
        {
            "ID", "Confianza", "Luminosidad", "Rojo", "Verde", "Azul",
            "ID Enfermedad", "Nombre Enfermedad", "Classname Enfermedad"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = headers[i];
            worksheet.Cell(1, i + 1).Style.Font.Bold = true;
        }

        // Agregar datos
        for (int i = 0; i < hojas.Count; i++)
        {
            var hoja = hojas[i];
            var row = i + 2; // Fila 2 en adelante (fila 1 son los encabezados)

            worksheet.Cell(row, 1).Value = hoja.Id;
            worksheet.Cell(row, 2).Value = hoja.Confianza;
            worksheet.Cell(row, 3).Value = hoja.Luminosidad;
            worksheet.Cell(row, 4).Value = hoja.Rojo;
            worksheet.Cell(row, 5).Value = hoja.Verde;
            worksheet.Cell(row, 6).Value = hoja.Azul;
            worksheet.Cell(row, 7).Value = hoja.IdEnfermedad;
            worksheet.Cell(row, 8).Value = hoja.NombreEnfermedad ?? "";
            worksheet.Cell(row, 9).Value = hoja.ClassnameEnfermedad ?? "";
        }

        // Autoajustar columnas
        worksheet.Columns().AdjustToContents();

        // Guardar en memoria
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportHojasToCsvAsync()
    {
        var hojas = await GetHojasForExportAsync();

        using var writer = new StringWriter();
        using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ",",
            HasHeaderRecord = true
        });

        // Escribir encabezados personalizados
        csv.WriteField("ID");
        csv.WriteField("Confianza");
        csv.WriteField("Luminosidad");
        csv.WriteField("Rojo");
        csv.WriteField("Verde");
        csv.WriteField("Azul");
        csv.WriteField("ID Enfermedad");
        csv.WriteField("Nombre Enfermedad");
        csv.WriteField("Classname Enfermedad");
        csv.NextRecord();

        // Escribir datos
        foreach (var hoja in hojas)
        {
            csv.WriteField(hoja.Id);
            csv.WriteField(hoja.Confianza);
            csv.WriteField(hoja.Luminosidad);
            csv.WriteField(hoja.Rojo);
            csv.WriteField(hoja.Verde);
            csv.WriteField(hoja.Azul);
            csv.WriteField(hoja.IdEnfermedad);
            csv.WriteField(hoja.NombreEnfermedad ?? "");
            csv.WriteField(hoja.ClassnameEnfermedad ?? "");
            csv.NextRecord();
        }

        return Encoding.UTF8.GetBytes(writer.ToString());
    }
}