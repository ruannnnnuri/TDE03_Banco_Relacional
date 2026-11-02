using SQLite;
using SQLiteNetExtensions.Attributes;

namespace Banco_Relacional.Models
{
    public class Compra
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }

        [ForeignKey(typeof(Cliente))]
        public int ClienteId { get; set; }

        [ManyToOne(CascadeOperations = CascadeOperation.CascadeRead)]
        public Cliente Cliente { get; set; }

        [OneToMany(CascadeOperations = CascadeOperation.CascadeInsert | CascadeOperation.CascadeRead)]
        public List<ItemCompra> ItensCompra { get; set; }
    }
}
