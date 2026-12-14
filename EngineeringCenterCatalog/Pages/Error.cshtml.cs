using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EngineeringCenterCatalog.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    public int Code { get; set; } = 500;
    public string Heading { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public void OnGet(int? statusCode)
    {
        Fill(statusCode);
    }

    public void OnPost(int? statusCode)
    {
        Fill(statusCode);
    }

    private void Fill(int? statusCode)
    {
        Code = statusCode ?? 500;

        if (Code == 404)
        {
            Heading = "Страница не найдена";
            Description = "Запись не существует или недоступна для просмотра.";
        }
        else if (Code == 403)
        {
            Heading = "Доступ запрещён";
            Description = "У вас нет прав для просмотра этой страницы.";
        }
        else
        {
            Heading = "Произошла ошибка";
            Description = "Не удалось выполнить запрос. Попробуйте позже или обратитесь к администратору.";
        }
    }
}
