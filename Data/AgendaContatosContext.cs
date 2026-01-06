using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AgendaContatos.Models;

namespace AgendaContatos.Data
{
    public class AgendaContatosContext : DbContext
    {
        public AgendaContatosContext (DbContextOptions<AgendaContatosContext> options)
            : base(options)
        {
        }

        public DbSet<AgendaContatos.Models.Contato> Contato { get; set; } = default!;
    }
}
