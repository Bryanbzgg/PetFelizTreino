using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetFelizAPI.Models
{
    public class Produto
    {
        public int ProdutoId { get; set; }

        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        [StringLength(100)]
        [DisplayName("Nome do Produto")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "A marca do produto é obrigatório.")]
        [StringLength(100)]
        public string? Marca { get; set; }

        [StringLength(100)]

        public string? Animal { get; set; }

        [StringLength(100)]

        public string? Porte { get; set; }

        [Required(ErrorMessage = "A cateogria do produto é obrigatória.")]
        [StringLength(100)]
        public string? Categoria { get; set; }


        [StringLength(300)]
        [DisplayName("Variacao do Produto")]
        public string? Variacao { get; set; }

        [DisplayName("Idade (Meses)")]
        public int? Idade { get; set; }

        [DisplayName("Estoque Atual")]
        [Required(ErrorMessage = "o Estoque Atual é obrigatório.")]
        [Range(0, int.MaxValue)]
        public int? EstoqueAtual { get; set; }

        [Required(ErrorMessage = "o Estoque Mínimo é obrigatório.")]
        [DisplayName("Estoque Mínimo")]
        public int? EstoqueMinimo { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        [DisplayName("Preço da Compra")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoCusto { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        [DisplayName("Preço de Venda")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoVenda { get; set; }


    }

}
