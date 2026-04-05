using PeriodicoDigital.CapaNegocio;
using System;
using System.Web.UI.WebControls;

namespace PeriodicoDigital.CapaPresentacion.Views.Autores
{
    public partial class ListadoAutores : System.Web.UI.Page
    {
        AutorService servicio = new AutorService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarGrid();

                // Mostrar mensaje de Session si existe
                if (Session["Mensaje"] != null)
                {
                    lblMensaje.Text = Session["Mensaje"].ToString();
                    lblMensaje.CssClass = "alert alert-success d-block mb-3";
                    lblMensaje.Visible = true;
                    Session["Mensaje"] = null;
                }
            }
        }

        private void CargarGrid()
        {
            gvAutores.DataSource = servicio.Listar();
            gvAutores.DataBind();
        }

        // Método para mostrar cuántas noticias tiene cada autor
        public int ObtenerConteoNoticias(int autorId)
        {
            return servicio.ContarNoticias(autorId);
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Views/Autores/CrearAutor.aspx");
        }

        protected void gvAutores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int id = (int)gvAutores.DataKeys[index].Value;

            if (e.CommandName == "Editar")
            {
                // Transferencia con QueryString
                Response.Redirect("~/CapaPresentacion/Views/Autores/EditarAutor.aspx?id=" + id);
            }

            if (e.CommandName == "Eliminar")
            {
                // Verificar si tiene noticias antes de eliminar
                if (servicio.ContarNoticias(id) > 0)
                {
                    lblMensaje.Text = "⚠️ No se puede eliminar, el autor tiene noticias registradas.";
                    lblMensaje.CssClass = "alert alert-warning d-block mb-3";
                    lblMensaje.Visible = true;
                    return;
                }

                servicio.Eliminar(id);
                Session["Mensaje"] = "✅ Autor eliminado correctamente.";
                Response.Redirect(Request.RawUrl);
            }
        }
    }
}