using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("direccion")]
    public class Direccion
    {
        [Key]
        [Column("id_direccion")]
        public int IdDireccion { get; set; }

        [Required]
        [Column("id_persona")]
        public Guid IdPersona { get; set; }

        [Column("id_pais")]
        public int? IdPais { get; set; }

        [Column("id_ciudad")]
        public int? IdCiudad { get; set; }

        [MaxLength(100)]
        [Column("calle_avenida")]
        public string? CalleAvenida { get; set; }

        [MaxLength(10)]
        [Column("codigo_postal")]
        public string? CodigoPostal { get; set; }

        [Column("es_principal")]
        public bool EsPrincipal { get; set; } = false;

        [ForeignKey("id_persona")]
        public virtual Persona? Persona { get; set; }

        [ForeignKey("id_pais")]
        public virtual Pais? Pais { get; set; }

        [ForeignKey("id_ciudad")]
        public virtual Ciudad? Ciudad { get; set; }
        
    }
}