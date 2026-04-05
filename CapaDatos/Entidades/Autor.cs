using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace PeriodicoDigital.CapaDatos.Entidades
{
    [Table("Autores")]
    public class Autor
    {
        [Key]
        [Column("AutorId")]
        public int AutorId { get; set; }
        
        [Column("Nombre")]
        public string Nombre { get; set; }

        [Column("Apellidos")]
        public string Apellidos { get; set; }

        [Column("Correo")]
        public string Correo { get; set; }

        [Column("Biografia")]
        public string Biografia { get; set; }

        [Column("FechaRegistro")]
        public DateTime FechaRegistro { get; set; }

        //Navegacion: Un autor puede tener muchas noticias
        public virtual ICollection<Noticia> Noticias { get; set; }

    }
}