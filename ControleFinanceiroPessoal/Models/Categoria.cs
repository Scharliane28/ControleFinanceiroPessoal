
using ControleFinanceiroPessoal.Models;
using System.ComponentModel.DataAnnotations;

namespace ControleFinanceiro.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome da categoria.")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o tipo da categoria.")]
        public string Tipo { get; set; } = string.Empty;

        public ICollection<MovimentacaoFinanceira> Movimentacoes { get; set; }
            = new List<MovimentacaoFinanceira>();
    }
}
