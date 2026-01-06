using Microsoft.Build.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AgendaContatos.Data;
using System;
using System.Linq;
namespace AgendaContatos.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new AgendaContatosContext(
        serviceProvider.GetRequiredService<
        DbContextOptions<AgendaContatosContext>>()))
        {
            // Look for any movies.
            if (context.Contato.Any())
            {
                return; // DB has been seeded
            }
            context.Contato.AddRange(
                new Contato
                {
                    Nome = "David",
                    Email = "david@email.com",
                    Telefone = "12345678",
                    CreatedAt = DateTime.Now
                },
                new Contato
                {
                    Nome = "Letícia",
                    Email = "leticia@email.com",
                    Telefone = "56785678",
                    CreatedAt = DateTime.Now
                },
                new Contato
                {
                    Nome = "Lucas",
                    Email = "lucas@email.com",
                    Telefone = "23233232",
                    CreatedAt = DateTime.Now
                },
                new Contato
                {
                    Nome = "Prim",
                    Email = "prim@miau.com",
                    Telefone = "22222222",
                    CreatedAt = DateTime.Now
                }
            );
            context.SaveChanges();
        }
    }
}