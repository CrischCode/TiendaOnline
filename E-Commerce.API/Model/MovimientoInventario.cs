using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("movimiento_inventario")]
    public class MovimientoInventario
    {
        [Key]
        [Column("id_movimiento")]
        public int IdMovimiento { get; set; }

        [Required]
        [Column("id_producto")]
        public int IdProducto { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("tipo_movimiento")]
        public string TipoMovimiento { get; set; } = string.Empty;

        [Required]
        [Column("cantidad")]
        public int Cantidad { get; set; }

        [MaxLength(100)]
        [Column("motivo")]
        public string? Motivo { get; set; }

        [Column("fecha_movimiento")]
        public DateTime FechaMovimiento { get; set; } = DateTime.UtcNow;

        [Column("id_empleado")]
        public int? IdEmpleado { get; set; }

        [ForeignKey("id_producto")]
        public virtual Producto? Producto { get; set; }

        [ForeignKey("id_empleado")]
        public virtual Empleado? Empleado { get; set; }
        
    }
}