using System;

namespace LibroTrueque
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool conSesion = Session["UsuarioId"] != null;
            phUsuario.Visible = conSesion;
            phVisitante.Visible = !conSesion;

            if (conSesion)
            {
                lblUsuario.Text = Server.HtmlEncode((string)Session["UsuarioNombre"]);
            }
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Login.aspx");
        }
    }
}
