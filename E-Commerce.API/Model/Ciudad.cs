using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace E_Commerce.API.Model
{
    [Table("ciudad")]
    public class Ciudad
    {
        [Key]
        [Column("id_ciudad")]
        public int IdCiudad {get; set;}

        [Column("id_pais")]
        public int? IdPais { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [ForeignKey("id_pais")]
        public virtual Pais? Pais { get; set; }

        public virtual ICollection<Direccion> Direcciones { get; set; } = new List<Direccion>();
        
    }
}