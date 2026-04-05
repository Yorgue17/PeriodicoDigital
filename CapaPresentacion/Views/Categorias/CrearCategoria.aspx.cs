using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaNegocio;
using System;

namespace PeriodicoDigital.CapaPresentacion.Views.Categorias
{
    public partial class CrearCategoria : System.Web.UI.Page
    {
        CategoriaService servicio = new CategoriaService();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            Categoria categoria = new Categoria()
            {
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim()
            };

            servicio.Insertar(categoria);

            Session["Mensaje"] = "✅ Categoría creada correctamente.";
            Response.Redirect("~/CapaPresentacion/Views/Categorias/ListadoCategorias.aspx");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Views/Categorias/ListadoCategorias.aspx");
        }
    }
}