using PeriodicoDigital.CapaDatos;
using PeriodicoDigital.CapaDatos.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace PeriodicoDigital.CapaNegocio
{
    public class CategoriaService
    {
        // LISTAR TODAS
        public List<Categoria> Listar()
        {
            using (var context = new PeriodicoContext())
            {
                return context.Categorias.ToList();
            }
        }

        // BUSCAR POR ID
        public Categoria BuscarPorId(int id)
        {
            using (var context = new PeriodicoContext())
            {
                return context.Categorias.Find(id);
            }
        }

        // INSERTAR
        public void Insertar(Categoria categoria)
        {
            using (var context = new PeriodicoContext())
            {
                context.Categorias.Add(categoria);
                context.SaveChanges();
            }
        }

        // ACTUALIZAR
        public void Actualizar(Categoria categoria)
        {
            using (var context = new PeriodicoContext())
            {
                context.Entry(categoria).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();
            }
        }

        // ELIMINAR
        public void Eliminar(int id)
        {
            using (var context = new PeriodicoContext())
            {
                var categoria = context.Categorias.Find(id);
                if (categoria != null)
                {
                    context.Categorias.Remove(categoria);
                    context.SaveChanges();
                }
            }
        }

        // CONTAR NOTICIAS POR CATEGORIA
        public int ContarNoticias(int categoriaId)
        {
            using (var context = new PeriodicoContext())
            {
                return context.Noticias.Count(n => n.CategoriaId == categoriaId);
            }
        }
    }
}