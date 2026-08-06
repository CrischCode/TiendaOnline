using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("detalle_pedido")]
    public class DetallePedido
    {
        [Key]
        [Column("id_detalle_pedido")]
        public int IdDetallePedido { get; set; }

        [Required]
        [Column("id_pedido")]
        public int IdPedido { get; set; }

        [Required]
        [Column("id_producto")]
        public int IdProducto { get; set; }

        [Required]
        [Column("cantidad")]
        public int Cantidad { get; set; }

        [Required]
        [Column("precio_unitario", TypeName = "numeric(18,2)")]
        public decimal PrecioUnitario { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("sub_total", TypeName = "numeric(12,2")]
        public decimal SubTotal { get; set; }

        [ForeignKey("id_pedido")]
        public virtual Pedido? Pedido { get; set; }

        [ForeignKey("id_producto")]
        public virtual Producto? Producto { get; set; }
        
    }
}