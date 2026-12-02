using System;
using System.Data.SqlClient;

namespace LibroTrueque
{
    public partial class Registro : System.Web.UI.Page
    {
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string correo = txtCorreo.Text.Trim().ToLower();
            string telefono = txtTelefono.Text.Trim();
            string clave = txtClave.Text;

            if (nombre == "" || correo == "" || telefono == "" || clave.Length < 6)
            {
                lblError.Text = "Completa todos los campos. La contraseña necesita al menos 6 caracteres.";
                return;
            }

            if (Conexion.Consultar("SELECT Id FROM Usuarios WHERE Correo = @Correo",
                    new SqlParameter("@Correo", correo)).Rows.Count > 0)
            {
                lblError.Text = "Ese correo ya está registrado.";
                return;
            }

            Conexion.Ejecutar(
                "INSERT INTO Usuarios (Nombre, Correo, Telefono, Contrasena) " +
                "VALUES (@Nombre, @Correo, @Telefono, @Clave)",
                new SqlParameter("@Nombre", nombre),
                new SqlParameter("@Correo", correo),
                new SqlParameter("@Telefono", telefono),
                new SqlParameter("@Clave", clave));

            Response.Redirect("~/Login.aspx");
        }
    }
}
