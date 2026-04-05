using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaNegocio;
using System.Collections.Generic;

namespace PeriodicoDigital.CapaPresentacion.Controllers
{
    public class AutorController
    {
        private readonly AutorService _servicio = new AutorService();

        // Obtener todos los autores
        public List<Autor> ObtenerTodos()
        {
            return _servicio.Listar();
        }

        // Obtener por ID
        public Autor ObtenerPorId(int id)
        {
            return _servicio.BuscarPorId(id);
        }

        // Crear nuevo autor
        public void Crear(Autor autor)
        {
            _servicio.Insertar(autor);
        }

        // Actualizar autor
        public void Actualizar(Autor autor)
        {
            _servicio.Actualizar(autor);
        }

        // Eliminar autor
        public void Eliminar(int id)
        {
            _servicio.Eliminar(id);
        }

        // Contar noticias por autor
        public int ContarNoticias(int autorId)
        {
            return _servicio.ContarNoticias(autorId);
        }
    }
}