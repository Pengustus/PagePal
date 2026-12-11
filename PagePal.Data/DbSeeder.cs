using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PagePal.Data.Constants;
using PagePal.Data.Entities;
using PagePal.Data.Entities.Enums;

namespace PagePal.Data;

/// <summary>
/// Initial data for a fresh database: a small realistic catalogue and one demo account per role.
/// Every method is idempotent so it can run on every start-up.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedCatalogueAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.BookTitles.AnyAsync(cancellationToken))
        {
            return;
        }

        var titles = new List<BookTitle>
        {
            new()
            {
                ISBN = "9789542800001",
                Title = "Под игото",
                Author = "Иван Вазов",
                Genre = "Класическа литература",
                PublishedYear = 1894,
                Description = "Първият български роман — разказ за живота в малко градче преди Освобождението.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0001", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0002", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0003", Condition = "Добро с леки следи" }
                }
            },
            new()
            {
                ISBN = "9789542800002",
                Title = "Тютюн",
                Author = "Димитър Димов",
                Genre = "Класическа литература",
                PublishedYear = 1951,
                Description = "Роман за морала, парите и цената на успеха.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0004", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0005", Condition = "Добро" }
                }
            },
            new()
            {
                ISBN = "9789542800003",
                Title = "Железният светилник",
                Author = "Димитър Талев",
                Genre = "Класическа литература",
                PublishedYear = 1952,
                Description = "Първата книга от тетралогията за Преспа и пробуждането на българщината.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0006", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0007", Condition = "Износена" }
                }
            },
            new()
            {
                ISBN = "9780156012195",
                Title = "Малкият принц",
                Author = "Антоан дьо Сент-Екзюпери",
                Genre = "Детска литература",
                PublishedYear = 1943,
                Description = "Приказка за възрастни за приятелството, отговорността и смисъла.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0008", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0009", Condition = "Добро" }
                }
            },
            new()
            {
                ISBN = "9780451524935",
                Title = "1984",
                Author = "Джордж Оруел",
                Genre = "Фантастика",
                PublishedYear = 1949,
                Description = "Антиутопия за тоталитарния контрол над мисълта и езика.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0010", Condition = "Добро" }
                }
            },
            new()
            {
                ISBN = "9780143058144",
                Title = "Престъпление и наказание",
                Author = "Фьодор Достоевски",
                Genre = "Класическа литература",
                PublishedYear = 1866,
                Description = "Психологическа драма за вината, изкуплението и човешката природа.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0011", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0012", Condition = "Добро" }
                }
            },
            new()
            {
                ISBN = "9780747532743",
                Title = "Хари Потър и философският камък",
                Author = "Дж. К. Роулинг",
                Genre = "Фентъзи",
                PublishedYear = 1997,
                Description = "Първата книга от поредицата за младия магьосник.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0013", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0014", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0015", Condition = "Добро" }
                }
            },
            new()
            {
                ISBN = "9780441013593",
                Title = "Дюн",
                Author = "Франк Хърбърт",
                Genre = "Фантастика",
                PublishedYear = 1965,
                Description = "Епос за властта, ресурсите и екологията на пустинната планета Аракис.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0016", Condition = "Добро" }
                }
            },
            new()
            {
                ISBN = "9780553103540",
                Title = "Игра на тронове",
                Author = "Джордж Р. Р. Мартин",
                Genre = "Фентъзи",
                PublishedYear = 1996,
                Description = "Първият том от „Песен за огън и лед“.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0017", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0018", Condition = "Добро" }
                }
            },
            new()
            {
                ISBN = "9780135896464",
                Title = "Програмиране с C#",
                Author = "Андрю Троелсен",
                Genre = "Техническа литература",
                PublishedYear = 2022,
                Description = "Практическо ръководство за езика C# и платформата .NET.",
                Copies =
                {
                    new BookCopy { InventoryNumber = "PP-2026-0019", Condition = "Добро" },
                    new BookCopy { InventoryNumber = "PP-2026-0020", Condition = "Износена", Status = BookCopyStatus.Lost }
                }
            }
        };

        context.BookTitles.AddRange(titles);
        await context.SaveChangesAsync(cancellationToken);
    }

    public static async Task SeedDemoUsersAsync(
        UserManager<ApplicationUser> userManager,
        string demoPassword,
        ILogger logger)
    {
        var demoUsers = new[]
        {
            (Email: "admin@pagepal.local", FullName: "Системен администратор", Role: AppRoles.Admin, Card: "PP-ADMIN-0001"),
            (Email: "librarian@pagepal.local", FullName: "Мария Библиотекарова", Role: AppRoles.Librarian, Card: "PP-LIB-0001"),
            (Email: "reader@pagepal.local", FullName: "Иван Читателя", Role: AppRoles.Reader, Card: "PP-2026-1001")
        };

        foreach (var demo in demoUsers)
        {
            if (await userManager.FindByEmailAsync(demo.Email) is not null)
            {
                continue;
            }

            var user = new ApplicationUser
            {
                UserName = demo.Email,
                Email = demo.Email,
                EmailConfirmed = true,
                FullName = demo.FullName,
                LibraryCardNumber = demo.Card,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(user, demoPassword);

            if (!createResult.Succeeded)
            {
                logger.LogWarning(
                    "Demo user {Email} could not be created: {Errors}",
                    demo.Email,
                    string.Join("; ", createResult.Errors.Select(e => e.Description)));
                continue;
            }

            var roleResult = await userManager.AddToRoleAsync(user, demo.Role);

            if (!roleResult.Succeeded)
            {
                logger.LogWarning(
                    "Role {Role} could not be assigned to {Email}: {Errors}",
                    demo.Role,
                    demo.Email,
                    string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}
