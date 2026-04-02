using PeriodicoDigital.CapaDatos;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace PeriodicoDigital.CapaDatos
{
    public class PeriodicoContext : DbContext
    {
        public PeriodicoContext() 
            : base("name=PeriodicoContext")
        {
            Database.SetInitializer<PeriodicoContext>(null);

        }

        public DbSet<Entidades.Autor> Autores { get; set; }
        public DbSet<Entidades.Categoria> Categorias { get; set; }
        public DbSet<Entidades.Noticia> Noticias { get; set; }



    }
}


