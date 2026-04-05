using PeriodicoDigital.CapaNegocio;
using System;
using System.Web.UI.WebControls;

namespace PeriodicoDigital.CapaPresentacion.Views.Categorias
{
    public partial class ListadoCategorias : System.Web.UI.Page
    {
        CategoriaService servicio = new CategoriaService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarGrid();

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
            gvCategorias.DataSource = servicio.Listar();
            gvCategorias.DataBind();
        }

        public int ObtenerConteoNoticias(int categoriaId)
        {
            return servicio.ContarNoticias(categoriaId);
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Views/Categorias/CrearCategoria.aspx");
        }

        protected void gvCategorias_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int id = (int)gvCategorias.DataKeys[index].Value;

            if (e.CommandName == "Editar")
            {
                Response.Redirect("~/CapaPresentacion/Views/Categorias/EditarCategoria.aspx?id=" + id);
            }

            if (e.CommandName == "Eliminar")
            {
                if (servicio.ContarNoticias(id) > 0)
                {
                    lblMensaje.Text = "⚠️ No se puede eliminar, la categoría tiene noticias registradas.";
                    lblMensaje.CssClass = "alert alert-warning d-block mb-3";
                    lblMensaje.Visible = true;
                    return;
                }

                servicio.Eliminar(id);
                Session["Mensaje"] = "✅ Categoría eliminada correctamente.";
                Response.Redirect(Request.RawUrl);
            }
        }
    }
}