using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaNegocio;
using System;

namespace PeriodicoDigital.CapaPresentacion.Views.Noticias
{
    public partial class EditarNoticia : System.Web.UI.Page
    {
        NoticiaService noticiaService = new NoticiaService();
        AutorService autorService = new AutorService();
        CategoriaService categoriaService = new CategoriaService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Validar que venga un ID por QueryString
                if (Request.QueryString["id"] == null)
                {
                    Response.Redirect("~/CapaPresentacion/Views/Noticias/ListadoNoticias.aspx");
                    return;
                }

                // Cargar DropDownLists
                CargarAutores();
                CargarCategorias();

                // Cargar datos de la noticia
                int id = int.Parse(Request.QueryString["id"]);
                CargarDatos(id);
            }
        }

        private void CargarAutores()
        {
            ddlAutor.DataSource = autorService.Listar();
            ddlAutor.DataTextField = "Nombre";
            ddlAutor.DataValueField = "AutorId";
            ddlAutor.DataBind();
            ddlAutor.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione --", ""));
        }

        private void CargarCategorias()
        {
            ddlCategoria.DataSource = categoriaService.Listar();
            ddlCategoria.DataTextField = "Nombre";
            ddlCategoria.DataValueField = "CategoriaId";
            ddlCategoria.DataBind();
            ddlCategoria.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione --", ""));
        }

        private void CargarDatos(int id)
        {
            Noticia noticia = noticiaService.BuscarPorId(id);

            if (noticia == null)
            {
                Response.Redirect("~/CapaPresentacion/Views/Noticias/ListadoNoticias.aspx");
                return;
            }

            // Guardamos el ID en el HiddenField para usarlo al guardar
            hfNoticiaId.Value = noticia.NoticiaId.ToString();

            // Llenamos los controles con los datos actuales
            txtTitulo.Text = noticia.Titulo;
            txtContenido.Text = noticia.Contenido;
            lblFecha.Text = noticia.FechaPublicacion.ToString("dd/MM/yyyy HH:mm");
            ddlAutor.SelectedValue = noticia.AutorId.ToString();
            ddlCategoria.SelectedValue = noticia.CategoriaId.ToString();
            rblEstado.SelectedValue = noticia.Estado;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validación del servidor
            if (!Page.IsValid) return;

            if (string.IsNullOrEmpty(hfNoticiaId.Value))
            {
                Response.Redirect("~/CapaPresentacion/Views/Noticias/ListadoNoticias.aspx");
                return;
            }

            Noticia noticia = new Noticia()
            {
                NoticiaId = int.Parse(hfNoticiaId.Value),
                Titulo = txtTitulo.Text.Trim(),
                Contenido = txtContenido.Text.Trim(),
                AutorId = int.Parse(ddlAutor.SelectedValue),
                CategoriaId = int.Parse(ddlCategoria.SelectedValue),
                Estado = rblEstado.SelectedValue,
                FechaPublicacion = DateTime.Now
            };

            noticiaService.Actualizar(noticia);

            // Mensaje con Session
            Session["Mensaje"] = "✅ Noticia actualizada correctamente.";
            Response.Redirect("~/CapaPresentacion/Views/Noticias/ListadoNoticias.aspx");
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Views/Noticias/ListadoNoticias.aspx");
        }
    }
}