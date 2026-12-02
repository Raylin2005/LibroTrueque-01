using System;

namespace LibroTrueque
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool conSesion = Session["UsuarioId"] != null;
            phUsuario.Visible = conSesion;
            phVisitante.Visible = !conSesion;

            if (conSesion)
            {
                lblNombre.Text = Server.HtmlEncode((string)Session["UsuarioNombre"]);
            }
        }
    }
}
