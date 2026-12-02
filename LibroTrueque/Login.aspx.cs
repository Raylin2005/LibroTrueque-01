using System;
using System.Data;
using System.Data.SqlClient;

namespace LibroTrueque
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            DataTable dt = Conexion.Consultar(
                "SELECT Id, Nombre FROM Usuarios WHERE Correo = @Correo AND Contrasena = @Clave",
                new SqlParameter("@Correo", txtCorreo.Text.Trim().ToLower()),
                new SqlParameter("@Clave", txtClave.Text));

            if (dt.Rows.Count > 0)
            {
                Session["UsuarioId"] = (int)dt.Rows[0]["Id"];
                Session["UsuarioNombre"] = (string)dt.Rows[0]["Nombre"];
                Response.Redirect("~/MisLibros.aspx");
            }

            lblError.Text = "Correo o contraseña incorrectos.";
        }
    }
}
