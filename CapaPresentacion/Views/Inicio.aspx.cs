using PeriodicoDigital.CapaDatos;
using PeriodicoDigital.CapaNegocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PeriodicoDigital.CapaPresentacion.Views
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCombos();
                cargarGrid();
            }
        }

        private void cargarGrid()
        {
            try
            {
                var service = new NoticiaService();

                gvNoticias.DataSource = service.ListarPublicadas();
                gvNoticias.DataBind();
            }
            catch (Exception ex)
            {

                MostrarAlerta("Error al cargar la lista: " + ex.Message);
            }
        }

        
        private void CargarCombos()
        {
            using (var db = new PeriodicoContext())
            {
                // Aqui cargar a los autores
                var autores = db.Autores.ToList();
                ddlAutor.DataSource = autores;
                ddlAutor.DataTextField = "Nombre";
                ddlAutor.DataValueField = "Id";
                ddlAutor.DataBind();
                ddlAutor.Items.Insert(0, new ListItem("-- Filtrar por Autores --", ""));

                // Aqui cargar las categorias
                var categorias = db.Categorias.ToList();
                ddlCategoria.DataSource = categorias;
                ddlCategoria.DataTextField = "Descripcion";
                ddlCategoria.DataValueField = "Id";
                ddlCategoria.DataBind();
                ddlCategoria.Items.Insert(0, new ListItem("-- Filtrar por categoria --", ""));
            }
        }

        private void CargarNoticias(int? autorId, int? categoriaId)
        {
            var service = new NoticiaService();
            gvNoticias.DataSource = service.ListarPublicadas(autorId, categoriaId);
            gvNoticias.DataBind();
        }


        
        private void AplicarFlitros()
        {
            int? autorId = string.IsNullOrEmpty(ddlAutor.SelectedValue) ? null : (int?)int.Parse(ddlAutor.SelectedValue);
            int? categoriaId = string.IsNullOrEmpty(ddlCategoria.SelectedValue) ? null : (int?)int.Parse(ddlCategoria.SelectedValue);
            CargarNoticias(autorId, categoriaId);
        }

        protected void ddlAutor_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarFlitros();
        }

        protected void ddlCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarFlitros();
        }

        private void MostrarAlerta(string mensaje)
        {
            string script = $"alert('{mensaje.Replace("'", "\\'")}');";
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", script, true);
        }
    }
}