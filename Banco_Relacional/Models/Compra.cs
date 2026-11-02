using SQLite;
using SQLiteNetExtensions.Attributes;

namespace Banco_Relacional.Models
{
    public class Compra
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public DateTime Data = DateTime.Now;
        public decimal Valor { get; set; }

        [ForeignKey(typeof(Cliente))]
        public int ClienteId { get; set; }

        [ManyToOne]
        public Cliente Cliente { get; set; }

        [ManyToMany(typeof(ItemCompra))]
        public List<ItemCompra> ItensCompra { get; set; }
    }
}
