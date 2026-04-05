using System.Data.Entity;

namespace PeriodicoDigital.CapaDatos
{
    public class PeriodicoContext : DbContext
    {
        public PeriodicoContext()
            : base("name=PeriodicoContext")
        {
            Database.SetInitializer<PeriodicoContext>(null);
            // Desactivar proxies para que el Repeater pueda leer las propiedades
            this.Configuration.ProxyCreationEnabled = false;
            this.Configuration.LazyLoadingEnabled = false;
        }

        public DbSet<Entidades.Autor> Autores { get; set; }
        public DbSet<Entidades.Categoria> Categorias { get; set; }
        public DbSet<Entidades.Noticia> Noticias { get; set; }
    }
}

