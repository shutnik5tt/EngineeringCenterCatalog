using System.Text;

namespace EngineeringCenterCatalog.Services;

public class PdfStorage
{
    private const long MaxSize = 20 * 1024 * 1024;

    private readonly string _folder;

    public PdfStorage(IWebHostEnvironment environment)
    {
        _folder = Path.Combine(environment.ContentRootPath, "PdfFiles");
        Directory.CreateDirectory(_folder);
    }

    public string? Check(IFormFile file)
    {
        if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
        {
            return "Можно загружать только файлы PDF.";
        }

        if (file.Length > MaxSize)
        {
            return "Размер файла не должен превышать 20 МБ.";
        }

        var start = new byte[4];
        using (var stream = file.OpenReadStream())
        {
            stream.Read(start, 0, 4);
        }

        if (Encoding.ASCII.GetString(start) != "%PDF")
        {
            return "Файл не является документом PDF.";
        }

        return null;
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        var name = Guid.NewGuid().ToString("N") + ".pdf";
        using var stream = File.Create(GetPath(name));
        await file.CopyToAsync(stream);
        return name;
    }

    public void Delete(string? name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return;
        }

        var path = GetPath(name);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    public string GetPath(string name)
    {
        return Path.Combine(_folder, name);
    }
}
