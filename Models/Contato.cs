using System;
using System.ComponentModel.DataAnnotations;

namespace AgendaContatos.Models
{
    public class Contato
    {
        public int Id { get; set; }

        [StringLength(80)]
        [Required]
        public string Nome { get; set; }

        public string? Email { get; set; }
        [RegularExpression(@"^[0-9]+$")]
        [Required]
        public string? Telefone { get; set; }

        [Display(Name = "Criado em")]
        [DataType(DataType.Date)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}