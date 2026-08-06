using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.API.Model
{
    [Table("caegoria")]
    public class Categoria
    {
        [Key]
        [Column("id_categoria")]
        public int IdCategoria {get; set;}
        
        [Column("Nombre")]
        public string NombreCategoria {get; set;} = null!;

        [Column("Descripcion")]
        public string Descripcion {get; set;} = null!;
        
    }
}