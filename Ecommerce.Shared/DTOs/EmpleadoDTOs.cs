using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.Shared.DTOs
{
     public class EmpleadoReadDTO
    {
        public int IdEmpleado { get; set; }
        public Guid IdPersona { get; set; }
        public DateTime? FechaAlta { get; set; }
        public int Puntos { get; set; }
        public string PrimerNombre { get; set; } = string.Empty;
        public string? SegundoNombre { get; set; }
        public string PrimerApellido { get; set; } = string.Empty;
        public string? SegundoApellido { get; set; }
        public string? Telefono { get; set; }
        public bool Activo { get; set; }
    }

    public class EmpleadoCreateDTO
    {
        public Guid IdPersona {get; set;}
        public int Puntos {get; set;} = 0;
        public bool Activo { get; set; } = true;
    }

    public class EmpleadoUpdateDTO
    {
       // public int Puntos { get; set; }
        public bool Activo { get; set; } 
    }
}