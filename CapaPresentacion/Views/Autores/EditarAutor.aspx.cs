using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaNegocio;
using System;

namespace PeriodicoDigital.CapaPresentacion.Views.Autores
{
    public partial class EditarAutor : System.Web.UI.Page
    {
        AutorService servicio = new AutorService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Validar que venga ID por QueryString
                if (Request.QueryString["id"] == null)
                {
                    Response.Redirect("~/CapaPresentacion/Views/Autores/ListadoAutores.aspx");
                    return;
                }

                int id = int.Parse(Request.QueryString["id"]);
                CargarDatos(id);
            }
        }

        private void CargarDatos(int id)
        {
            Autor autor = servicio.BuscarPorId(id);

            if (autor == null)
            {
                Response.Redirect("~/CapaPresentacion/Views/Autores/ListadoAutores.aspx");
                return;
            }

            // Guardar ID en HiddenField
            hfAutorId.Value = autor.AutorId.ToString();
            txtNombre.Text = autor.Nombre;
            txtApellidos.Text = autor.Apellidos;
            txtCorreo.Text = autor.Correo;
            txtBiografia.Text = autor.Biografia;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (string.IsNullOrEmpty(hfAutorId.Value))
            {
                Response.Redirect("~/CapaPresentacion/Views/Autores/ListadoAutores.aspx");
                return;
            }

            Autor autor = new Autor()
            {
                AutorId = int.Parse(hfAutorId.Value),
                Nombre = txtNombre.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Biografia = txtBiografia.Text.Trim(),
                FechaRegistro = DateTime.Now
            };

            servicio.Actualizar(autor);

            Session["Mensaje"] = "✅ Autor actualizado correctamente.";
            Response.Redirect("~/CapaPresentacion/Views/Autores/ListadoAutores.aspx");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Views/Autores/ListadoAutores.aspx");
        }
    }
}