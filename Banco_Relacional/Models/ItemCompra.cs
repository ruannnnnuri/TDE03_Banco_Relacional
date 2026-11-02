using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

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
    }
}
