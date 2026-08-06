using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("proveedor")]
    public class Proveedor
    {
        [Key]
        [Column("id_proveedor")]
        public int IdProveedor { get; set; }

        [Required]
        [Column("nombre_empresa")]
        public string NombreEmpresa { get; set; } = null!;

        [Column("nit_rut")]
        public string? NitRut { get; set; }

        [MaxLength(100)]
        [Column("contacto_nombre")]
        public string? ContactoNombre { get; set; }

        [MaxLength(20)]
        [Column("telefono")]
        public string? Telefono { get; set; }
        
    }
}