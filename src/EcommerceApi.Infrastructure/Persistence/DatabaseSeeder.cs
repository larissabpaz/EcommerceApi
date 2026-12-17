using EcommerceApi.Application.Interfaces;
using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context, ITokenService tokenService)
    {
        // Garante que as migrations pendentes foram aplicadas
        await context.Database.MigrateAsync();

        // 1. Cria o usuário Admin padrão caso ainda não exista
        if (!await context.Users.AnyAsync(u => u.Email == "admin@ecommerce.com"))
        {
            var adminPasswordHash = tokenService.HashPassword("Admin@123");
            var admin = new User(
                fullName: "Administrador do Sistema",
                email: "admin@ecommerce.com",
                passwordHash: adminPasswordHash,
                role: UserRole.Admin);

            context.Users.Add(admin);
        }

        // 2. Popula o catálogo inicial caso a tabela de Produtos esteja vazia
        if (!await context.Products.AnyAsync())
        {
            var initialProducts = new List<Product>
            {
                new("Notebook Pro 16\"", "Processador 12 núcleos, 32GB RAM, SSD 1TB NVMe", "Notebooks", 8999.90m, 15),
                new("Teclado Mecânico Wireless", "Layout ABNT2, Switch Tactile Brown, iluminação RGB", "Periféricos", 459.90m, 40),
                new("Mouse Ergonômico Sem Fio", "Sensor 8000 DPI, bateria recarregável USB-C", "Periféricos", 289.00m, 50),
                new("Monitor Ultrawide 34\"", "Resolução WQHD, 144Hz, IPS, HDR10", "Monitores", 2799.00m, 12),
                new("Headset Noise Cancelling", "Cancelamento ativo de ruído, Bluetooth 5.4, 40h de bateria", "Áudio", 649.50m, 25)
            };

            context.Products.AddRange(initialProducts);
        }

        await context.SaveChangesAsync();
    }
}
