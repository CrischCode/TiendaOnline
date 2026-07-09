using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{

    [Table("cliente")]
    public class Cliente
    {

        [Key]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Column("id_persona")]
        public Guid IdPersona { get; set; }

        [Column("fecha_alta")]
        public DateTime? FechaAlta { get; set; } = DateTime.UtcNow;

        [Column("puntos")]
        public int Puntos { get; set; }

        [ForeignKey("IdPersona")]
        public Persona Persona { get; set; } = null!;
    }
}