using Auth.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace Auth.Api.Data;

public static class SeedData
{
    public static async Task InicializarAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var config = services.GetRequiredService<IConfiguration>();

        // 1. Crear los roles si no existen
        foreach (var rol in new[] { "Cliente", "Administrador" })
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        // 2. Leer los datos del admin desde los secretos
        var adminEmail = config["Seed:AdminEmail"];
        var adminPassword = config["Seed:AdminPassword"];

        if (string.IsNullOrEmpty(adminEmail) || string.IsNullOrEmpty(adminPassword))
        {
            return;
        }

        // 3. Crear el admin solo si no existe
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                Nombre = "Administrador",
                Habilitado = true
            };

            var resultado = await userManager.CreateAsync(admin, adminPassword);
            if (!resultado.Succeeded)
            {
                var errores = string.Join(", ", resultado.Errors.Select(e => e.Description));
                throw new Exception("No se pudo crear el administrador: " + errores);
            }

            await userManager.AddToRoleAsync(admin, "Administrador");
        }
    }
}