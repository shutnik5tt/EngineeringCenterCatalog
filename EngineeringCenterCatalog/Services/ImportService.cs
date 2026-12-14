using System.Globalization;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using EngineeringCenterCatalog.Data;
using EngineeringCenterCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Services;

public class ImportService
{
    private static readonly string[] ColumnNames =
    {
        "Ключ записи", "Название", "Вид документа", "Авторы", "Год", "Издатель",
        "ISBN", "DOI", "Ссылка", "Тематика", "Инвентарный номер", "Помещение", "Стеллаж", "Полка"
    };

    private readonly CatalogContext _context;

    public ImportService(CatalogContext context)
    {
        _context = context;
    }

    private class Line
    {
        public int Number { get; set; }
        public Dictionary<string, string> Values { get; } = new();

        public string this[string name]
        {
            get { return Values.ContainsKey(name) ? Values[name] : ""; }
        }
    }

    public async Task<byte[]> BuildTemplateAsync()
    {
        var documentTypes = await _context.DocumentTypes.OrderBy(d => d.Name).Select(d => d.Name).ToListAsync();
        var topics = await _context.Topics.OrderBy(t => t.Name).Select(t => t.Name).ToListAsync();

        var workbook = new XLWorkbook();

        var sheet = workbook.Worksheets.Add("Импорт");
        for (var i = 0; i < ColumnNames.Length; i++)
        {
            sheet.Cell(1, i + 1).Value = ColumnNames[i];
            sheet.Cell(1, i + 1).Style.Font.Bold = true;
        }
        sheet.Column(7).Style.NumberFormat.Format = "@";
        sheet.Column(11).Style.NumberFormat.Format = "@";
        sheet.Columns().AdjustToContents();

        var lists = workbook.Worksheets.Add("Справочники");
        lists.Cell(1, 1).Value = "Виды документов";
        lists.Cell(1, 2).Value = "Тематики";
        for (var i = 0; i < documentTypes.Count; i++)
        {
            lists.Cell(i + 2, 1).Value = documentTypes[i];
        }
        for (var i = 0; i < topics.Count; i++)
        {
            lists.Cell(i + 2, 2).Value = topics[i];
        }
        lists.Row(1).Style.Font.Bold = true;
        lists.Columns().AdjustToContents();

        var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private List<Line> ReadFile(string filePath, ImportReport report)
    {
        var lines = new List<Line>();

        using var workbook = new XLWorkbook(filePath);
        var sheet = workbook.Worksheet(1);

        var lastColumn = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;

        var columns = new Dictionary<string, int>();
        for (var c = 1; c <= lastColumn; c++)
        {
            var header = sheet.Cell(1, c).GetFormattedString().Trim();
            if (header != "")
            {
                columns[header] = c;
            }
        }

        foreach (var name in new[] { "Ключ записи", "Название", "Вид документа" })
        {
            if (!columns.ContainsKey(name))
            {
                report.FileError = "В файле нет обязательного столбца «" + name + "».";
                return lines;
            }
        }

        if (lastRow > 5001)
        {
            report.FileError = "В файле слишком много строк (не более 5000).";
            return lines;
        }

        for (var r = 2; r <= lastRow; r++)
        {
            var line = new Line { Number = r };
            var empty = true;

            foreach (var name in ColumnNames)
            {
                var value = "";
                if (columns.ContainsKey(name))
                {
                    value = sheet.Cell(r, columns[name]).GetFormattedString().Trim();
                }
                line.Values[name] = value;
                if (value != "")
                {
                    empty = false;
                }
            }

            if (!empty)
            {
                lines.Add(line);
            }
        }

        return lines;
    }

    public async Task<ImportReport> RunAsync(string filePath, bool save, bool allowUpdates)
    {
        var report = new ImportReport();

        List<Line> lines;
        try
        {
            lines = ReadFile(filePath, report);
        }
        catch (Exception)
        {
            report.FileError = "Не удалось прочитать файл. Проверьте, что это файл XLSX по шаблону.";
            return report;
        }

        if (report.FileError != null)
        {
            return report;
        }

        var publications = await _context.Publications.Include(p => p.Copies).ToListAsync();
        var types = await _context.DocumentTypes.ToListAsync();
        var topics = await _context.Topics.ToListAsync();
        var shelves = await _context.Shelves.Include(s => s.Rack).ThenInclude(r => r!.Room).ToListAsync();

        var canChange = save && allowUpdates;
        var seenKeys = new Dictionary<string, string>();
        var usedNumbers = new List<string>();

        foreach (var line in lines)
        {
            var key = line["Ключ записи"];
            var title = line["Название"];
            var inventory = line["Инвентарный номер"];
            var isbn = line["ISBN"];
            var doi = line["DOI"];

            var result = new ImportRowResult
            {
                RowNumber = line.Number,
                SourceKey = key,
                Title = title,
                InventoryNumber = inventory
            };
            report.Rows.Add(result);
            var errors = result.Errors;

            if (key == "") errors.Add("Не указан ключ записи.");
            if (key.Length > 100) errors.Add("Ключ записи длиннее 100 символов.");
            if (title == "") errors.Add("Не указано название.");
            if (title.Length > 500) errors.Add("Название длиннее 500 символов.");

            var type = types.FirstOrDefault(t => t.Name.ToLower() == line["Вид документа"].ToLower());
            if (line["Вид документа"] == "") errors.Add("Не указан вид документа.");
            else if (type == null) errors.Add("Вид документа «" + line["Вид документа"] + "» не найден в справочнике.");

            var topic = topics.FirstOrDefault(t => t.Name.ToLower() == line["Тематика"].ToLower());
            if (line["Тематика"] != "" && topic == null) errors.Add("Тематика «" + line["Тематика"] + "» не найдена в справочнике.");

            int? year = null;
            if (line["Год"] != "")
            {
                int parsedYear;
                if (int.TryParse(line["Год"], NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedYear) && parsedYear >= 1000 && parsedYear <= 2100)
                {
                    year = parsedYear;
                }
                else
                {
                    errors.Add("Год указан неверно (нужно число от 1000 до 2100).");
                }
            }

            if (isbn != "" && !Regex.IsMatch(isbn, Publication.IsbnPattern)) errors.Add("Неверный формат ISBN.");
            if (doi != "" && !Regex.IsMatch(doi, Publication.DoiPattern)) errors.Add("Неверный формат DOI.");

            if (line["Ссылка"] != "" && !line["Ссылка"].StartsWith("http://") && !line["Ссылка"].StartsWith("https://"))
            {
                errors.Add("Ссылка должна начинаться с http:// или https://.");
            }

            var publication = publications.FirstOrDefault(p => p.SourceKey != null && p.SourceKey.ToLower() == key.ToLower());

            if (isbn != "")
            {
                var other = publications.FirstOrDefault(p => p != publication && p.ISBN != null && p.ISBN.Replace("-", "") == isbn.Replace("-", ""));
                if (other != null) errors.Add("Такой ISBN уже есть у другой записи. Укажите ключ в её карточке, чтобы связать записи.");
            }

            if (doi != "")
            {
                var other = publications.FirstOrDefault(p => p != publication && p.DOI != null && p.DOI.ToLower() == doi.ToLower());
                if (other != null) errors.Add("Такой DOI уже есть у другой записи. Укажите ключ в её карточке, чтобы связать записи.");
            }

            if (seenKeys.ContainsKey(key.ToLower()) && seenKeys[key.ToLower()] != title)
            {
                errors.Add("Название отличается от первой строки с тем же ключом.");
            }

            Shelf? shelf = null;
            if (line["Стеллаж"] != "" || line["Полка"] != "" || line["Помещение"] != "")
            {
                int shelfNumber;
                if (inventory == "")
                {
                    errors.Add("Место хранения указано без инвентарного номера.");
                }
                if (line["Стеллаж"] == "" || line["Полка"] == "")
                {
                    errors.Add("Для места хранения нужно указать и стеллаж, и полку.");
                }
                else if (!int.TryParse(line["Полка"], out shelfNumber))
                {
                    errors.Add("Номер полки должен быть числом.");
                }
                else
                {
                    var found = shelves.Where(s => s.Number == shelfNumber
                        && s.Rack!.Number.ToLower() == line["Стеллаж"].ToLower()
                        && (line["Помещение"] == "" || s.Rack.Room!.Name.ToLower() == line["Помещение"].ToLower())).ToList();

                    if (found.Count == 0) errors.Add("Указанное место хранения не найдено.");
                    else if (found.Count > 1) errors.Add("Стеллаж с таким обозначением есть в нескольких помещениях, укажите помещение.");
                    else shelf = found[0];
                }
            }

            Copy? copy = null;
            if (inventory != "")
            {
                if (inventory.Length > 50) errors.Add("Инвентарный номер длиннее 50 символов.");

                if (usedNumbers.Contains(inventory.ToLower()))
                {
                    errors.Add("Инвентарный номер повторяется в файле.");
                }

                copy = publications.SelectMany(p => p.Copies).FirstOrDefault(c => c.InventoryNumber.ToLower() == inventory.ToLower());
                if (copy != null && (publication == null || !publication.Copies.Contains(copy)))
                {
                    errors.Add("Инвентарный номер уже принадлежит другому изданию.");
                }
            }

            if (errors.Count > 0)
            {
                continue;
            }

            if (publication == null)
            {
                publication = new Publication
                {
                    SourceKey = key,
                    Title = title,
                    Authors = Empty(line["Авторы"]),
                    Year = year,
                    DocumentTypeId = type!.Id,
                    TopicId = topic?.Id,
                    Publisher = Empty(line["Издатель"]),
                    ISBN = Empty(isbn),
                    DOI = Empty(doi),
                    SourceLink = Empty(line["Ссылка"]),
                    IsPublished = false
                };
                publication.Bibliography = BibliographyBuilder.Build(publication);

                result.IsNewPublication = true;
                publications.Add(publication);
                if (save)
                {
                    _context.Publications.Add(publication);
                }
            }
            else if (!seenKeys.ContainsKey(key.ToLower()))
            {
                if (Changed(publication.Title, title)) { result.PublicationChanged = true; if (canChange) publication.Title = title; }
                if (Changed(publication.Authors, line["Авторы"])) { result.PublicationChanged = true; if (canChange) publication.Authors = line["Авторы"]; }
                if (Changed(publication.Publisher, line["Издатель"])) { result.PublicationChanged = true; if (canChange) publication.Publisher = line["Издатель"]; }
                if (Changed(publication.ISBN, isbn)) { result.PublicationChanged = true; if (canChange) publication.ISBN = isbn; }
                if (Changed(publication.DOI, doi)) { result.PublicationChanged = true; if (canChange) publication.DOI = doi; }
                if (Changed(publication.SourceLink, line["Ссылка"])) { result.PublicationChanged = true; if (canChange) publication.SourceLink = line["Ссылка"]; }
                if (year != null && publication.Year != year) { result.PublicationChanged = true; if (canChange) publication.Year = year; }
                if (publication.DocumentTypeId != type!.Id) { result.PublicationChanged = true; if (canChange) publication.DocumentTypeId = type.Id; }
                if (topic != null && publication.TopicId != topic.Id) { result.PublicationChanged = true; if (canChange) publication.TopicId = topic.Id; }
            }

            seenKeys[key.ToLower()] = title;

            if (inventory != "")
            {
                usedNumbers.Add(inventory.ToLower());

                if (copy == null)
                {
                    var newCopy = new Copy { InventoryNumber = inventory, Status = CopyStatus.InStock, ShelfId = shelf?.Id };
                    publication.Copies.Add(newCopy);
                    result.IsNewCopy = true;
                }
                else if (shelf != null && copy.ShelfId != shelf.Id)
                {
                    result.CopyChanged = true;
                    if (canChange)
                    {
                        copy.ShelfId = shelf.Id;
                    }
                }
            }

            if (save && !allowUpdates && result.RequiresConfirmation)
            {
                result.UpdateSkipped = true;
            }
        }

        if (save)
        {
            var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                report.Saved = true;
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();
                report.FileError = "Не удалось сохранить данные, все изменения отменены. Проверьте файл и повторите попытку.";
            }
        }

        return report;
    }

    private static bool Changed(string? current, string value)
    {
        return value != "" && value != (current ?? "");
    }

    private static string? Empty(string value)
    {
        return value == "" ? null : value;
    }
}
