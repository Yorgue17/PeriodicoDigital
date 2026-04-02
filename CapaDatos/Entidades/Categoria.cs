using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace PeriodicoDigital.CapaDatos.Entidades
{
    [Table("Categorias")]
    public class Categoria
    {
        [Key]
        [Column("CategoriaId")]
        public int CategoriaId { get; set; }

        [Column("Nombre")]
        public string Nombre { get; set; }

        [Column("Descripcion")]
        public string Descripcion { get; set; }

        //Navegacion: Una categoria puede tener muchas noticias
        public virtual ICollection<Noticia> Noticias { get; set; }
    }
}