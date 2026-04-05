using System;

namespace PeriodicoDigital.CapaPresentacion.Models
{
     // ViewModel para representar una noticia en la capa de presentación
    public class NoticiaViewModel
    {
        public int NoticiaId { get; set; }
        public string Titulo { get; set; }
        public string Contenido { get; set; }
        public string Estado { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public string NombreAutor { get; set; }
        public string NombreCategoria { get; set; }
    }
}