using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaNegocio;
using System;

namespace PeriodicoDigital.CapaPresentacion.Views.Categorias
{
    public partial class EditarCategoria : System.Web.UI.Page
    {
        CategoriaService servicio = new CategoriaService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] == null)
                {
                    Response.Redirect("~/CapaPresentacion/Views/Categorias/ListadoCategorias.aspx");
                    return;
                }

                int id = int.Parse(Request.QueryString["id"]);
                CargarDatos(id);
            }
        }

        private void CargarDatos(int id)
        {
            Categoria categoria = servicio.BuscarPorId(id);

            if (categoria == null)
            {
                Response.Redirect("~/CapaPresentacion/Views/Categorias/ListadoCategorias.aspx");
                return;
            }

            hfCategoriaId.Value = categoria.CategoriaId.ToString();
            txtNombre.Text = categoria.Nombre;
            txtDescripcion.Text = categoria.Descripcion;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (string.IsNullOrEmpty(hfCategoriaId.Value))
            {
                Response.Redirect("~/CapaPresentacion/Views/Categorias/ListadoCategorias.aspx");
                return;
            }

            Categoria categoria = new Categoria()
            {
                CategoriaId = int.Parse(hfCategoriaId.Value),
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim()
            };

            servicio.Actualizar(categoria);

            Session["Mensaje"] = "✅ Categoría actualizada correctamente.";
            Response.Redirect("~/CapaPresentacion/Views/Categorias/ListadoCategorias.aspx");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Views/Categorias/ListadoCategorias.aspx");
        }
    }
}