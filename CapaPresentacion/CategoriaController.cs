using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaNegocio;
using System.Collections.Generic;

namespace PeriodicoDigital.CapaPresentacion.Controllers
{
    public class CategoriaController
    {
        private readonly CategoriaService _servicio = new CategoriaService();

        // Obtener todas las categorías
        public List<Categoria> ObtenerTodas()
        {
            return _servicio.Listar();
        }

        // Obtener por ID
        public Categoria ObtenerPorId(int id)
        {
            return _servicio.BuscarPorId(id);
        }

        // Crear nueva categoría
        public void Crear(Categoria categoria)
        {
            _servicio.Insertar(categoria);
        }

        // Actualizar categoría
        public void Actualizar(Categoria categoria)
        {
            _servicio.Actualizar(categoria);
        }

        // Eliminar categoría
        public void Eliminar(int id)
        {
            _servicio.Eliminar(id);
        }

        // Contar noticias por categoría
        public int ContarNoticias(int categoriaId)
        {
            return _servicio.ContarNoticias(categoriaId);
        }
    }
}