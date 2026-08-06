using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("persona_rol")]
    public class PersonaRol
    {
       [Column("id_persona")]
        public Guid IdPersona { get; set; }

        [Column("id_rol")]
        public int IdRol { get; set; }

        [ForeignKey("id_persona")]
        public virtual Persona? Persona { get; set; }

        [ForeignKey("id_rol")]
        public virtual Rol? Rol { get; set; } 
    }
}