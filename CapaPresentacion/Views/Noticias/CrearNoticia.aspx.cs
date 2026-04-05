using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaNegocio;
using System;

namespace PeriodicoDigital.CapaPresentacion.Views.Noticias
{
    public partial class CrearNoticia : System.Web.UI.Page
    {
        // Servicios de la capa de negocio
        NoticiaService noticiaService = new NoticiaService();
        AutorService autorService = new AutorService();
        CategoriaService categoriaService = new CategoriaService();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Solo cargamos los DropDownList la primera vez
            if (!IsPostBack)
            {
                CargarAutores();
                CargarCategorias();
            }
        }

        // Carga los autores en el DropDownList
        private void CargarAutores()
        {
            ddlAutor.DataSource = autorService.Listar();
            ddlAutor.DataTextField = "Nombre";
            ddlAutor.DataValueField = "AutorId";
            ddlAutor.DataBind();
            ddlAutor.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione --", ""));
        }

        // Carga las categorías en el DropDownList
        private void CargarCategorias()
        {
            ddlCategoria.DataSource = categoriaService.Listar();
            ddlCategoria.DataTextField = "Nombre";
            ddlCategoria.DataValueField = "CategoriaId";
            ddlCategoria.DataBind();
            ddlCategoria.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione --", ""));
        }

        // Guardar nueva noticia
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validación del servidor
            if (!Page.IsValid) return;

            Noticia noticia = new Noticia()
            {
                Titulo = txtTitulo.Text.Trim(),
                Contenido = txtContenido.Text.Trim(),
                AutorId = int.Parse(ddlAutor.SelectedValue),
                CategoriaId = int.Parse(ddlCategoria.SelectedValue),
                Estado = rblEstado.SelectedValue,
                FechaPublicacion = DateTime.Now  // fecha automática
            };

            noticiaService.Insertar(noticia);

            // Guardamos mensaje en Session para mostrarlo en el listado
            Session["Mensaje"] = "✅ Noticia creada correctamente.";
            Response.Redirect("~/CapaPresentacion/Views/Noticias/ListadoNoticias.aspx");
        }

        // Cancelar y volver al listado
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Views/Noticias/ListadoNoticias.aspx");
        }
    }
}