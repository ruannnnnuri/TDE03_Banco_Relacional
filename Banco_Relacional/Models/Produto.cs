using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Banco_Relacional.Models
{
    public class Produto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Nome { get; set; }

        [MaxLength(50)]
        public string Tipo { get; set; }
        public decimal Preco { get; set; }
        public int QtdEstoque { get; set; }

        [ManyToMany(typeof(ItemCompra))]
        public List<ItemCompra> ItensCompra {  get; set; }

    }
}
