using System.ComponentModel.DataAnnotations;

namespace AgendaContatos.Models.ViewModels
{
    public class ContatoEditViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(80)]
        public string Nome { get; set; }

        [EmailAddress(ErrorMessage = "Email inválido")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Telefone é obrigatório")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Telefone deve conter apenas números")]
        public string Telefone { get; set; }
    }
}
