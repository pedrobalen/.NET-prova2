using System.ComponentModel.DataAnnotations;

namespace prova2.Models
{
    public class Equipamento
    {
        [Required(ErrorMessage = "O código é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "O código deve ser maior que zero.")]
        public int Codigo { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 caracteres.")]
        [RegularExpression(@"^[^;]*$", ErrorMessage = "O nome não pode conter ponto e vírgula.")]
        public string Nome { get; set; } = "";

        [Required(ErrorMessage = "O código de patrimônio é obrigatório.")]
        [MinLength(6, ErrorMessage = "O patrimônio deve ter no mínimo 6 caracteres.")]
        [RegularExpression(@"^[^;]*$", ErrorMessage = "O patrimônio não pode conter ponto e vírgula.")]
        public string Patrimonio { get; set; } = "";

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "O e-mail deve ter um formato válido.")]
        [RegularExpression(@"^[^;]*$", ErrorMessage = "O e-mail não pode conter ponto e vírgula.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "A situação é obrigatória.")]
        public SituacaoEquipamento? Situacao { get; set; }
    }
}
