using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaNegocio;
using System.Collections.Generic;

namespace PeriodicoDigital.CapaPresentacion.Controllers
{
    public class NoticiaController
    {
        private readonly NoticiaService _servicio = new NoticiaService();

        // Obtener todas las noticias
        public List<Noticia> ObtenerTodas()
        {
            return _servicio.Listar();
        }

        // Obtener solo publicadas
        public List<Noticia> ObtenerPublicadas()
        {
            return _servicio.ListarPublicadas;
        }

        // Obtener por ID
        public Noticia ObtenerPorId(int id)
        {
            return _servicio.BuscarPorId(id);
        }

        // Crear nueva noticia
        public void Crear(Noticia noticia)
        {
            _servicio.Insertar(noticia);
        }

        // Actualizar noticia
        public void Actualizar(Noticia noticia)
        {
            _servicio.Actualizar(noticia);
        }

        // Eliminar noticia
        public void Eliminar(int id)
        {
            _servicio.Eliminar(id);
        }

        // Filtrar por autor
        public List<Noticia> FiltrarPorAutor(int autorId)
        {
            return _servicio.FiltrarPorAutor(autorId);
        }

        // Filtrar por categoría
        public List<Noticia> FiltrarPorCategoria(int categoriaId)
        {
            return _servicio.FiltrarPorCategoria(categoriaId);
        }
    }
}