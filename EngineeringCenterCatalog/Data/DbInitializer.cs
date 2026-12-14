using EngineeringCenterCatalog.Models;
using EngineeringCenterCatalog.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EngineeringCenterCatalog.Data;

public static class DbInitializer
{
    public const string EditorRole = "Editor";
    public const string ReaderRole = "Reader";

    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var context = services.GetRequiredService<CatalogContext>();
        await context.Database.MigrateAsync();

        await SeedEditorAsync(services, configuration);
        await SeedReferenceDataAsync(context);

        if (configuration.GetValue<bool>("SeedDemoData"))
        {
            await SeedDemoDataAsync(context);
        }
    }

    private static async Task SeedEditorAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roleManager.RoleExistsAsync(EditorRole))
        {
            await roleManager.CreateAsync(new IdentityRole(EditorRole));
        }

        if (!await roleManager.RoleExistsAsync(ReaderRole))
        {
            await roleManager.CreateAsync(new IdentityRole(ReaderRole));
        }

        var login = configuration["SeedEditor:Login"];
        var password = configuration["SeedEditor:Password"];
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var user = await userManager.FindByNameAsync(login);
        if (user == null)
        {
            user = new IdentityUser { UserName = login };
            var created = await userManager.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                throw new InvalidOperationException("Не удалось создать редактора: " + string.Join("; ", created.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(user, EditorRole))
        {
            await userManager.AddToRoleAsync(user, EditorRole);
        }
    }

    private static async Task SeedReferenceDataAsync(CatalogContext context)
    {
        if (!await context.DocumentTypes.AnyAsync())
        {
            var names = new[] { "Монография", "Статья", "Учебное пособие", "Диссертация", "Патент", "Отчёт" };
            context.DocumentTypes.AddRange(names.Select(n => new DocumentType { Name = n }));
        }

        if (!await context.Topics.AnyAsync())
        {
            var names = new[] { "Лазерная физика", "Фотоника", "Оптические материалы", "Материаловедение", "Волоконная оптика" };
            context.Topics.AddRange(names.Select(n => new Topic { Name = n }));
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedDemoDataAsync(CatalogContext context)
    {
        if (await context.Publications.AnyAsync() || await context.Rooms.AnyAsync())
        {
            return;
        }

        var types = await context.DocumentTypes.ToDictionaryAsync(d => d.Name);
        var topics = await context.Topics.ToDictionaryAsync(t => t.Name);

        var reading = new Room
        {
            Name = "Читальный зал",
            Description = "Условная схема помещения",
            PlanWidth = 600,
            PlanHeight = 420,
            IsPublic = true,
            IsDemo = true
        };
        var service = new Room
        {
            Name = "Служебное хранилище",
            Description = "Помещение, схема которого не публична",
            PlanWidth = 400,
            PlanHeight = 300,
            IsPublic = false,
            IsDemo = true
        };

        var rack1 = new Rack { Room = reading, Number = "1", Name = "Лазерная физика", X = 60, Y = 70, Width = 200, Height = 80 };
        var rack2 = new Rack { Room = reading, Number = "2", Name = "Фотоника и оптические материалы", X = 320, Y = 70, Width = 200, Height = 80 };
        var rack3 = new Rack { Room = reading, Number = "3", Name = "Труды сотрудников", X = 60, Y = 260, Width = 460, Height = 80 };
        var rackService = new Rack { Room = service, Number = "С1", Name = "Архив отчётов", X = 60, Y = 80, Width = 220, Height = 90 };

        var shelves = new Dictionary<string, Shelf>();
        foreach (var rack in new[] { rack1, rack2, rack3 })
        {
            for (var number = 1; number <= 3; number++)
            {
                var shelf = new Shelf { Rack = rack, Number = number };
                shelves[rack.Number + "-" + number] = shelf;
                context.Shelves.Add(shelf);
            }
        }
        for (var number = 1; number <= 2; number++)
        {
            var shelf = new Shelf { Rack = rackService, Number = number };
            shelves[rackService.Number + "-" + number] = shelf;
            context.Shelves.Add(shelf);
        }

        context.Rooms.AddRange(reading, service);
        context.Racks.AddRange(rack1, rack2, rack3, rackService);

        Publication Create(string key, string title, string authors, int year, string type, string topic, string? publisher, string? isbn, string? doi, string keywords, string annotation, bool published = true)
        {
            var publication = new Publication
            {
                SourceKey = key,
                Title = title,
                Authors = authors,
                Year = year,
                DocumentType = types[type],
                Topic = topics[topic],
                Publisher = publisher,
                ISBN = isbn,
                DOI = doi,
                Keywords = keywords,
                Annotation = annotation,
                IsPublished = published
            };
            publication.Bibliography = BibliographyBuilder.Build(publication);
            context.Publications.Add(publication);
            return publication;
        }

        var p1 = Create("DEMO-01", "Основы лазерной физики", "Иванов И. И., Петров П. П.", 2018, "Монография", "Лазерная физика", "Издательство «Наука»", "978-5-9999-0001-1", null, "лазер, резонатор, излучение", "Описание принципов работы лазеров и основных типов резонаторов.");
        var p2 = Create("DEMO-02", "Волоконные лазеры: конструкция и применение", "Сидоров А. В.", 2020, "Монография", "Лазерная физика", "Издательство «Технопресс»", "978-5-9999-0002-8", null, "волоконный лазер, накачка", "Обзор конструкций волоконных лазеров.");
        var p3 = Create("DEMO-03", "Фотонные кристаллы", "Кузнецова Е. А.", 2019, "Учебное пособие", "Фотоника", "Издательство университета", "978-5-9999-0003-5", null, "фотонные кристаллы, запрещённая зона", "Пособие по свойствам фотонных кристаллов.");
        var p4 = Create("DEMO-04", "Оптические свойства легированных стёкол", "Смирнов Д. К., Орлова М. Н.", 2021, "Статья", "Оптические материалы", "Журнал оптических технологий", null, "10.0000/demo.2021.004", "стекло, легирование, люминесценция", "Статья о спектральных характеристиках легированных стёкол.");
        var p5 = Create("DEMO-05", "Нелинейная оптика кристаллов", "Волков С. С.", 2017, "Монография", "Оптические материалы", "Издательство «Наука»", "978-5-9999-0005-9", null, "нелинейная оптика, кристаллы", "Монография по нелинейным эффектам в кристаллах.");
        var p6 = Create("DEMO-06", "Лазерная обработка конструкционных материалов", "Морозов Н. Н.", 2022, "Статья", "Материаловедение", "Вестник материаловедения", null, "10.0000/demo.2022.006", "лазерная обработка, сталь", "Статья о режимах лазерной обработки.");
        var p7 = Create("DEMO-07", "Введение в фотонику", "Белова Т. Р.", 2016, "Учебное пособие", "Фотоника", "Издательство университета", "978-5-9999-0007-3", null, "фотоника, оптика", "Вводное пособие.");
        var p8 = Create("DEMO-08", "Синтез материалов для лазерных сред", "Фёдоров О. Л.", 2023, "Диссертация", "Материаловедение", null, null, null, "синтез, лазерные среды", "Диссертационная работа.");
        var p9 = Create("DEMO-09", "Волоконно-оптические датчики", "Никитин В. В.", 2015, "Монография", "Волоконная оптика", "Издательство «Технопресс»", "978-5-9999-0009-7", null, "датчики, волокно", "Принципы построения волоконных датчиков.");
        Create("DEMO-10", "Способ записи брэгговских решёток", "Алексеев Г. Г.", 2020, "Патент", "Волоконная оптика", null, null, null, "брэгговская решётка, патент", "Запись без физического экземпляра.");
        var p11 = Create("DEMO-11", "Исследование люминесценции редкоземельных ионов", "Захаров Р. Р.", 2022, "Статья", "Оптические материалы", "Журнал оптических технологий", null, null, "люминесценция, редкоземельные ионы", "Оттиск статьи.");
        var p12 = Create("DEMO-12", "Внутренний отчёт по лазерным установкам", "Инженерный центр", 2024, "Отчёт", "Лазерная физика", null, null, null, "отчёт, внутренний", "Запись скрыта от посетителей.", false);

        void AddCopy(Publication publication, string number, string? shelfKey, CopyStatus status = CopyStatus.InStock)
        {
            context.Copies.Add(new Copy
            {
                Publication = publication,
                InventoryNumber = number,
                Status = status,
                Shelf = shelfKey == null ? null : shelves[shelfKey]
            });
        }

        AddCopy(p1, "ИЦ-0001", "1-1");
        AddCopy(p1, "ИЦ-0002", "1-2");
        AddCopy(p2, "ИЦ-0003", "1-1");
        AddCopy(p3, "ИЦ-0004", "2-1");
        AddCopy(p4, "ИЦ-0005", "2-2");
        AddCopy(p5, "ИЦ-0006", "2-3");
        AddCopy(p5, "ИЦ-0014", null, CopyStatus.WrittenOff);
        AddCopy(p6, "ИЦ-0007", "3-1");
        AddCopy(p7, "ИЦ-0008", "2-1");
        AddCopy(p7, "ИЦ-0009", "3-2", CopyStatus.Unavailable);
        AddCopy(p8, "ИЦ-0010", "3-3");
        AddCopy(p9, "ИЦ-0011", "1-3");
        AddCopy(p11, "ИЦ-0012", "3-2");
        AddCopy(p12, "ИЦ-0013", "С1-1");

        await context.SaveChangesAsync();
    }
}
