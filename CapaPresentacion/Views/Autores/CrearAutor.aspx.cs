using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaNegocio;
using System;

namespace PeriodicoDigital.CapaPresentacion.Views.Autores
{
    public partial class CrearAutor : System.Web.UI.Page
    {
        AutorService servicio = new AutorService();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validación del servidor
            if (!Page.IsValid) return;

            Autor autor = new Autor()
            {
                Nombre = txtNombre.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Biografia = txtBiografia.Text.Trim(),
                FechaRegistro = DateTime.Now
            };

            servicio.Insertar(autor);

            Session["Mensaje"] = "✅ Autor creado correctamente.";
            Response.Redirect("~/CapaPresentacion/Views/Autores/ListadoAutores.aspx");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Views/Autores/ListadoAutores.aspx");
        }
    }
}