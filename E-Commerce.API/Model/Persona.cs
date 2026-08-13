using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
   [Table("persona")]
    public class Persona
    {
    [Key]
    [Column("id_persona")]
    public Guid IdPersona {get; set;} = Guid.NewGuid();

    [Column("primer_nombre")]
    [MaxLength(50)]
    public string PrimerNombre {get; set;} = null!;

    [Column("segundo_nombre")]
    [MaxLength(50)]
    public string? SegundoNombre {get; set;}

    [Column("primer_apellido")]
    [MaxLength(50)]
    public string PrimerApellido {get; set;} = null!;

    [Column("segundo_apellido")]
    [MaxLength(50)]
    public string? SegundoApellido {get; set;} 
     [Column("telefono")]
    [MaxLength(20)]
    public string? Telefono { get; set; }

    [Column("fecha_nacimiento", TypeName = "date")]
    public DateOnly? FechaNacimiento {get; set;}

    [Column("fecha_registro")]
    public DateTime? FechaRegistro { get; set; } = DateTime.UtcNow;
    
    [Column("activo")]
    public bool Activo { get; set; } = true;

    }
}