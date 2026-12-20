using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PawfectHome.Models;

namespace PawfectHome.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";
    public const string AdminEmail = "admin@petadoption.com";
    public const string AdminPassword = "Admin@12345";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Applies the EF Core migrations, creating PawfectHomeDb if needed.
        await context.Database.MigrateAsync();

        foreach (var roleName in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        var admin = await userManager.FindByEmailAsync(AdminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, AdminPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Could not seed the admin account: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
        {
            await userManager.AddToRoleAsync(admin, AdminRole);
        }

        if (!await context.Animals.AnyAsync())
        {
            context.Animals.AddRange(
                new Animal
                {
                    Name = "Luna", Type = "Cat", Breed = "British Shorthair", Age = 2,
                    Gender = "Female", IsAvailable = true, ImageUrl = "/images/pets/cat-luna.svg",
                    Description = "A calm, affectionate cat who loves sunny windows, gentle play, and curling up beside her favorite person."
                },
                new Animal
                {
                    Name = "Max", Type = "Dog", Breed = "Golden Retriever", Age = 3,
                    Gender = "Male", IsAvailable = true, ImageUrl = "/images/pets/dog-max.svg",
                    Description = "A friendly and loyal dog who enjoys walks, meeting new people, and learning simple tricks for a treat."
                },
                new Animal
                {
                    Name = "Milo", Type = "Cat", Breed = "Tabby", Age = 1,
                    Gender = "Male", IsAvailable = true, ImageUrl = "/images/pets/cat-milo.svg",
                    Description = "A curious young cat full of energy. Milo loves toy mice, cardboard boxes, and exploring every corner."
                },
                new Animal
                {
                    Name = "Bella", Type = "Dog", Breed = "Labrador Mix", Age = 4,
                    Gender = "Female", IsAvailable = true, ImageUrl = "/images/pets/dog-bella.svg",
                    Description = "A sweet, patient dog who gets along beautifully with families and is happiest during a relaxed evening walk."
                },
                new Animal
                {
                    Name = "Simba", Type = "Cat", Breed = "Persian Mix", Age = 5,
                    Gender = "Male", IsAvailable = true, ImageUrl = "/images/pets/cat-simba.svg",
                    Description = "A dignified, gentle cat who prefers a quiet home, soft blankets, and slow blinks from across the room."
                },
                new Animal
                {
                    Name = "Rocky", Type = "Dog", Breed = "German Shepherd Mix", Age = 2,
                    Gender = "Male", IsAvailable = true, ImageUrl = "/images/pets/dog-rocky.svg",
                    Description = "A smart, active dog looking for an owner who enjoys training, games, and outdoor adventures."
                },
                new Animal
                {
                    Name = "Nala", Type = "Cat", Breed = "Siamese Mix", Age = 3,
                    Gender = "Female", IsAvailable = false, ImageUrl = "/images/pets/cat-nala.svg",
                    Description = "Nala has already found her forever home and is enjoying her new family."
                },
                new Animal
                {
                    Name = "Charlie", Type = "Dog", Breed = "Beagle", Age = 6,
                    Gender = "Male", IsAvailable = false, ImageUrl = "/images/pets/dog-charlie.svg",
                    Description = "Charlie has been adopted and now spends his days sniffing around his new garden."
                });

            await context.SaveChangesAsync();
        }
    }
}
