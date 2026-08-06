using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("metodo_pago")]
    public class MetodoPago
    {
        [Key]
        [Column("id_metodo")]
        public int IdMetodo { get; set; }

        [Required]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;
        
        public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
        
    }
}