using PeriodicoDigital.CapaDatos;
using PeriodicoDigital.CapaDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
        
namespace PeriodicoDigital.CapaNegocio
{
    public class AutorService
    {
        // LISTAR TODOS
        public List<Autor> Listar()
        {
            using (var context = new PeriodicoContext())
            {
                return context.Autores.ToList();
            }
        }

        // BUSCAR POR ID
        public Autor BuscarPorId(int id)
        {
            using (var context = new PeriodicoContext())
            {
                return context.Autores.Find(id);
            }
        }

        // INSERTAR
        public void Insertar(Autor autor)
        {
            using (var context = new PeriodicoContext())
            {
                autor.FechaRegistro = DateTime.Now;
                context.Autores.Add(autor);
                context.SaveChanges();
            }
        }

        // ACTUALIZAR
        public void Actualizar(Autor autor)
        {
            using (var context = new PeriodicoContext())
            {
                context.Entry(autor).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();
            }
        }

        // ELIMINAR
        public void Eliminar(int id)
        {
            using (var context = new PeriodicoContext())
            {
                var autor = context.Autores.Find(id);
                if (autor != null)
                {
                    context.Autores.Remove(autor);
                    context.SaveChanges();
                }
            }
        }

        // CONTAR NOTICIAS POR AUTOR
        public int ContarNoticias(int autorId)
        {
            using (var context = new PeriodicoContext())
            {
                return context.Noticias.Count(n => n.AutorId == autorId);
            }
        }
    }
}