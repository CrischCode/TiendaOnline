using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("detalle_carrito")]
    public class DetalleCarrito
    {
        [Key]
        [Column("id_detalle_carrito")]
        public int IdDetalleCarrito { get; set; }

        [Column("id_carrito")]
        public int? IdCarrito { get; set; }

        [Required]
        [Column("id_producto")]
        public int IdProducto { get; set; }

        [Required]
        [Column("cantidad")]
        public int Cantidad { get; set; }

        [ForeignKey("id_carrito")]
        public virtual Carrito? Carrito { get; set; }

        [ForeignKey("id_producto")]
        public virtual Producto? Producto { get; set; }
    }
}