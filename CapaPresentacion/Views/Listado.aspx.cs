using System;
using System.Web.UI;
using System.Linq;
using PeriodicoDigital.CapaDatos; 
using PeriodicoDigital.CapaDatos.Entidades;
using PeriodicoDigital.CapaPresentacion;

namespace PeriodicoDigital.CapaPresentacion.Views
{

    public partial class Listado : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.GridView gvNoticias;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarNoticias();
            }
        }
        private void CargarNoticias()
        {
           
            try
            {
                using (var contexto = new PeriodicoContext())
                {
                    
                    var datos = contexto.Noticias.ToList();

                    // 👇 ESTA LÍNEA TE DICE CUÁNTOS REGISTROS HAY
                    Response.Write("Cantidad de noticias: " + datos.Count + "<br>");

                    gvNoticias.DataSource = datos;
                    gvNoticias.DataBind();
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }
        }
    }
}









