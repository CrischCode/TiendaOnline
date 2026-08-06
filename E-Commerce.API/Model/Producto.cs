using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("producto")]
    public class Producto
    {
        [Key]
        [Column("id_producto")]
        public int IdProducto { get; set; }

        [Required]
        [Column("id_subcategoria")]
        public int IdSubcategoria { get; set; }

        [Column("sku")]
        public string Sku { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("descripcion_larga")]
        public string? DescripcionLarga { get; set; }

        [Column("descripcion_corta")]
        public string? DescripcionCorta { get; set; }

        [Column("especificaciones")]
        public string? Especificaciones { get; set; }

        [Required]
        [Column("precio_venta", TypeName = "numeric(18,2)")]
        public decimal PrecioVenta { get; set; }

        [Column("stock_actual")]
        public int StockActual { get; set; } = 0;

        [Column("foto_url")]
        public string? FotoUrl { get; set; }

        [MaxLength(50)]
        [Column("foto_mimetype")]
        public string? FotoMimeType { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [ForeignKey("id_subcategoria")]
        public virtual SubCategoria? SubCategoria { get; set; }
        
    }
}