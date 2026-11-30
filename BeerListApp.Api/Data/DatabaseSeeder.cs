using Microsoft.AspNetCore.Identity;

namespace BeerListApp.Api.Data
{
    public static class DatabaseSeeder
    {
        private const string AdminRole = "Admin";
        private const string UserRole = "User";

        public static Beer[] GetBeers() =>
        [
            new()
            {
                Id = 1,
                Name = "Pale Ale",
                Description = "A light and refreshing beer with a hoppy flavor.",
                AlcoholContent = 5.0
            },
            new()
            {
                Id = 2,
                Name = "Stout",
                Description = "A dark and rich beer with a roasted flavor.",
                AlcoholContent = 6.5
            },
            new()
            {
                Id = 3,
                Name = "IPA",
                Description = "A hoppy and bitter beer with a strong aroma.",
                AlcoholContent = 7.0
            },
            new()
            {
                Id = 4,
                Name = "Lager",
                Description = "A crisp and clean beer with a smooth finish.",
                AlcoholContent = 4.5
            },
            new()
            {
                Id = 5,
                Name = "Wheat Beer",
                Description = "A light and fruity beer with a cloudy appearance.",
                AlcoholContent = 5.5
            },
            new()
            {
                Id = 6,
                Name = "Pilsner",
                Description = "A pale and refreshing beer with a slightly bitter taste.",
                AlcoholContent = 4.8
            },
            new()
            {
                Id = 7,
                Name = "Porter",
                Description = "A dark and smooth beer with a chocolatey flavor.",
                AlcoholContent = 5.8
            },
            new()
            {
                Id = 8,
                Name = "Saison",
                Description = "A light and spicy beer with a fruity aroma.",
                AlcoholContent = 6.0
            },
            new()
            {
                Id = 9,
                Name = "Amber Ale",
                Description = "A medium-bodied beer with a caramel flavor.",
                AlcoholContent = 5.2
            },
            new()
            {
                Id = 10,
                Name = "Blonde Ale",
                Description = "A light and easy-drinking beer with a mild flavor.",
                AlcoholContent = 4.2
            },
            new()
            {
                Id = 11,
                Name = "Barleywine",
                Description = "A strong and malty beer with a high alcohol content.",
                AlcoholContent = 10.0
            },
            new()
            {
                Id = 12,
                Name = "Brown Ale",
                Description = "A medium-bodied beer with a nutty flavor.",
                AlcoholContent = 5.0
            }
        ];

        public static async Task SeedBeersAsync(
            BeerListAppDbContext context, 
            CancellationToken cancellationToken = default)
        {
            if (await context.Beers.AnyAsync(cancellationToken))
                return;

            context.Beers.AddRange(GetBeers());

            await context.SaveChangesAsync(cancellationToken);
        }

        public static IdentityRole[] GetRoles() =>
        [
            // Use fixed identifiers and stamps to keep migrations deterministic.
            new()
            {
                Id = "29a69b83-dfa9-47a6-a7cb-b18dfaa1a001",
                Name = AdminRole,
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "admin-role-v1"
            },
            new()
            {
                Id = "29a69b83-dfa9-47a6-a7cb-b18dfaa1a002",
                Name = UserRole,
                NormalizedName = "USER",
                ConcurrencyStamp = "user-role-v1"
            }
        ];

        public static async Task SeedUsersAsync(
            BeerListAppDbContext context,
            UserManager<IdentityUser> userManager,
            string adminPassword,
            string userPassword,
            CancellationToken cancellationToken = default)
        {
            // Ensure user creation and role assignment are atomic.
            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            await SeedUserAsync(
                userManager,
                "admin",
                "admin@example.com",
                adminPassword,
                AdminRole);

            await SeedUserAsync(
                userManager,
                "user",
                "user@example.com",
                userPassword,
                UserRole);

            await transaction.CommitAsync(cancellationToken);
        }

        private static async Task SeedUserAsync(
            UserManager<IdentityUser> userManager,
            string userName,
            string email,
            string password,
            string role)
        {
            var user = await userManager.FindByNameAsync(userName);

            if (user is not null)
            {
                // Prevent automatic privilege escalation of existing users.
                if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)
                    || !await userManager.IsInRoleAsync(user, role))
                {
                    throw new InvalidOperationException(
                        $"Seed user '{userName}' already exists with unexpected properties.");
                }

                return;
            }

            user = new IdentityUser
            {
                UserName = userName,
                Email = email,
                EmailConfirmed = true
            };

            // Identity handles password hashing and user normalization.
            var createResult = await userManager.CreateAsync(user, password);

            EnsureSucceeded(createResult);

            var roleResult = await userManager.AddToRoleAsync(user, role);

            EnsureSucceeded(roleResult);
        }

        private static void EnsureSucceeded(IdentityResult result)
        {
            if (result.Succeeded)
                return;

            var errors = string.Join("; ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));

            throw new InvalidOperationException(errors);
        }
    }
}