using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("resena")]
    public class Resena
    {
        [Key]
        [Column("id_resena")]
        public int IdResena { get; set; }

        [Column("id_producto")]
        public int? IdProducto { get; set; }

        [Column("id_cliente")]
        public int? IdCliente { get; set; }

        [Column("calificacion")]
        [Range(1, 5, ErrorMessage = "La calificación debe estar entre 1 y 5.")]
        public int? Calificacion { get; set; }

        [Column("comentario")]
        public string? Comentario { get; set; }

        [Column("fecha_publicacion")]
        public DateTime FechaPublicacion { get; set; } = DateTime.UtcNow;

        [ForeignKey("id_producto")]
        public virtual Producto? Producto { get; set; }

        [ForeignKey("id_cliente")]
        public virtual Cliente? Cliente { get; set; }
        
    }
}