using SQLite;
using SQLiteNetExtensions.Attributes;

namespace Banco_Relacional.Models
{
    public class ItemCompra
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [ForeignKey(typeof(Produto))]
        public int ProdutoId { get; set; }

        [ForeignKey(typeof(Compra))]
        public int CompraId { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorParcial { get; set; }

        [ManyToOne(CascadeOperations = CascadeOperation.CascadeRead)]
        public Produto Produto { get; set; }
    }
}
