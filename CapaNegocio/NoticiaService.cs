using PeriodicoDigital.CapaDatos;
using PeriodicoDigital.CapaDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace PeriodicoDigital.CapaNegocio
{
    public class NoticiaService
    {
        // LISTAR TODAS (con Autor y Categoria)
        public List<Noticia> Listar()
        {
            using (var context = new PeriodicoContext())
            {
                return context.Noticias
                    .Include(n => n.Autor)
                    .Include(n => n.Categoria)
                    .ToList();
            }
        }

        // LISTAR SOLO PUBLICADAS (para la portada)
        public List<Noticia> ListarPublicadas
        {
            get
            {
                using (var context = new PeriodicoContext())
                {
                    return context.Noticias
                        .Include(n => n.Autor)
                        .Include(n => n.Categoria)
                        .Where(n => n.Estado == "Publicada")
                        .ToList();
                }
            }
        }

        // BUSCAR POR ID
        public Noticia BuscarPorId(int id)
        {
            using (var context = new PeriodicoContext())
            {
                return context.Noticias
                    .Include(n => n.Autor)
                    .Include(n => n.Categoria)
                    .FirstOrDefault(n => n.NoticiaId == id);
            }
        }

        // INSERTAR
        public void Insertar(Noticia noticia)
        {
            using (var context = new PeriodicoContext())
            {
                context.Noticias.Add(noticia);
                context.SaveChanges();
            }
        }

        // ACTUALIZAR
        public void Actualizar(Noticia noticia)
        {
            using (var context = new PeriodicoContext())
            {
                context.Entry(noticia).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        // ELIMINAR
        public void Eliminar(int id)
        {
            using (var context = new PeriodicoContext())
            {
                var noticia = context.Noticias.Find(id);
                if (noticia != null)
                {
                    context.Noticias.Remove(noticia);
                    context.SaveChanges();
                }
            }
        }

        // FILTRAR POR AUTOR
        public List<Noticia> FiltrarPorAutor(int autorId)
        {
            using (var context = new PeriodicoContext())
            {
                return context.Noticias
                    .Include(n => n.Autor)
                    .Include(n => n.Categoria)
                    .Where(n => n.AutorId == autorId && n.Estado == "Publicada")
                    .ToList();
            }
        }

        // FILTRAR POR CATEGORIA
        public List<Noticia> FiltrarPorCategoria(int categoriaId)
        {
            using (var context = new PeriodicoContext())
            {
                return context.Noticias
                    .Include(n => n.Autor)
                    .Include(n => n.Categoria)
                    .Where(n => n.CategoriaId == categoriaId && n.Estado == "Publicada")
                    .ToList();
            }
        }

        internal object ListarPublicada()
        {
            throw new NotImplementedException();
        }

        internal object ListarTodo()
        {
            throw new NotImplementedException();

        }
    }
}