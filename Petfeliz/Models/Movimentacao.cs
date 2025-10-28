using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetFelizAPI.Models
{
    public class Movimentacao
    {
        public int MovimentacaoId { get; set; }

        [Required(ErrorMessage = "O Produto é obrigatório.")]
        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }

        public string UsuarioId { get; set; }
        public IdentityUser? Usuario { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Digite uma quantidade válida.")]
        public int Quantitdade { get; set; }

        [Required]
        [AllowedValues("E", "S", ErrorMessage = "Selecione o Tipo de Movimentação entre Entradas ou Saídas.")]
        public string? Tipo { get; set; }

        [DisplayName("Valor Total")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorTotal { get; set; }

    }

}
