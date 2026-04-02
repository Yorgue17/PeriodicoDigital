using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;

namespace PeriodicoDigital.CapaDatos.Entidades
{
    [Table("Noticias")]
    public class Noticia
    {
        [Key]
        [Column("NoticiaId")]
        public int NoticiaId { get; set; }

        [Column("Titulo")]
        public string Titulo { get; set; }

        [Column("Contenido")]
        public string Contenido { get; set; }

        [Column("FechaPublicacion")]
        public DateTime FechaPublicacion { get; set; }

        [Column("Estado")]
        public string Estado { get; set; }

        //llave foranea
        [Column("AutorId")]
        public int AutorId { get; set; }

        [Column("CategoriaId")]
        public int CategoriaId { get; set; }

        // NAVEGACION
        [ForeignKey("AutorId")]
        public virtual Autor Autor { get; set; }

        [ForeignKey("CategoriaId")]
        public virtual Categoria Categoria { get; set; }

    }

}