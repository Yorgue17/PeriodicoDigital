using PeriodicoDigital.CapaNegocio;
using System;
using System.Collections.Generic;
using PeriodicoDigital.CapaDatos.Entidades;

namespace PeriodicoDigital.CapaPresentacion.Views
{
    public partial class Inicio : System.Web.UI.Page
    {
        NoticiaService noticiaService = new NoticiaService();
        AutorService autorService = new AutorService();
        CategoriaService categoriaService = new CategoriaService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarFiltros();
                CargarNoticias();
            }
        }

        // Carga los DropDownList de filtros
        private void CargarFiltros()
        {
            // Filtro de autores
            ddlAutor.DataSource = autorService.Listar();
            ddlAutor.DataTextField = "Nombre";
            ddlAutor.DataValueField = "AutorId";
            ddlAutor.DataBind();
            ddlAutor.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Todos los autores --", "0"));

            // Filtro de categorías
            ddlCategoria.DataSource = categoriaService.Listar();
            ddlCategoria.DataTextField = "Nombre";
            ddlCategoria.DataValueField = "CategoriaId";
            ddlCategoria.DataBind();
            ddlCategoria.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Todas las categorías --", "0"));
        }

        // Carga todas las noticias publicadas
        private void CargarNoticias()
        {
            List<Noticia> noticias = noticiaService.ListarPublicadas;
            MostrarNoticias(noticias);
        }

        // Muestra las noticias en el Repeater
        private void MostrarNoticias(List<Noticia> noticias)
        {
            if (noticias.Count == 0)
            {
                rptNoticias.Visible = false;
                lblSinResultados.Visible = true;
            }
            else
            {
                rptNoticias.Visible = true;
                lblSinResultados.Visible = false;
                rptNoticias.DataSource = noticias;
                rptNoticias.DataBind();
            }

            lblConteo.Text = $"Mostrando {noticias.Count} noticia(s) publicada(s).";
        }

        // Filtrar por autor
        protected void ddlAutor_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Resetear categoría
            ddlCategoria.SelectedIndex = 0;

            int autorId = int.Parse(ddlAutor.SelectedValue);
            if (autorId == 0)
            {
                CargarNoticias();
                return;
            }

            // Guardar filtro en Session
            Session["FiltroAutor"] = autorId;
            Session["FiltroCategoria"] = null;

            var noticias = noticiaService.FiltrarPorAutor(autorId);
            MostrarNoticias(noticias);
        }

        // Filtrar por categoría
        protected void ddlCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Resetear autor
            ddlAutor.SelectedIndex = 0;

            int categoriaId = int.Parse(ddlCategoria.SelectedValue);
            if (categoriaId == 0)
            {
                CargarNoticias();
                return;
            }

            // Guardar filtro en Session
            Session["FiltroCategoria"] = categoriaId;
            Session["FiltroAutor"] = null;

            var noticias = noticiaService.FiltrarPorCategoria(categoriaId);
            MostrarNoticias(noticias);
        }

        // Limpiar filtros
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            Session["FiltroAutor"] = null;
            Session["FiltroCategoria"] = null;
            ddlAutor.SelectedIndex = 0;
            ddlCategoria.SelectedIndex = 0;
            CargarNoticias();
        }
    }
}