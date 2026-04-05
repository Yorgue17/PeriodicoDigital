using PeriodicoDigital.CapaNegocio;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PeriodicoDigital.CapaPresentacion.Views.Noticias
{
    public partial class ListadoNoticias : Page
    {
        // Servicio de la capa de negocio
        NoticiaService servicio = new NoticiaService();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Solo cargamos datos la primera vez
            if (!IsPostBack)
            {
                CargarNoticias();
            }
            // Mostrar mensaje de Session si existe
            if (Session["Mensaje"] != null)
            {
                lblMensaje.Text = Session["Mensaje"].ToString();
                lblMensaje.CssClass = "alert alert-success d-block mb-3";
                lblMensaje.Visible = true;
                Session["Mensaje"] = null; // Limpiar mensaje
            }
        }

        // Carga todas las noticias en el GridView
        private void CargarNoticias()
        {
            gvNoticias.DataSource = servicio.Listar();
            gvNoticias.DataBind();
        }

        // Botón Nueva Noticia
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Views/Noticias/CrearNoticia.aspx");
        }

        // Eventos del GridView (Editar / Eliminar)
        protected void gvNoticias_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // Obtener el índice de la fila desde CommandArgument
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            int noticiaId = Convert.ToInt32(gvNoticias.DataKeys[rowIndex].Value);

            if (e.CommandName == "Editar")
            {
                Response.Redirect($"~/CapaPresentacion/Views/Noticias/EditarNoticia.aspx?id={noticiaId}");
            }
            else if (e.CommandName == "Eliminar")
            {
                servicio.Eliminar(noticiaId);
                lblMensaje.Text = "✅ Noticia eliminada correctamente.";
                lblMensaje.CssClass = "alert alert-success d-block mb-3";
                lblMensaje.Visible = true;
                CargarNoticias();
            }
        }

        // Método para el badge de estado
        protected string GetBadgeClass(string estado)
        {
            switch (estado?.ToLower())
            {
                case "publicada":
                    return "badge-success";
                case "borrador":
                    return "badge-warning";
                case "rechazada":
                    return "badge-danger";
                default:
                    return "badge-secondary";
            }
        }
    }
}