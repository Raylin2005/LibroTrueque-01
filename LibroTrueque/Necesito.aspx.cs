using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace LibroTrueque
{
    public partial class Necesito : System.Web.UI.Page
    {
        private int usuarioId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null) Response.Redirect("~/Login.aspx");
            usuarioId = (int)Session["UsuarioId"];

            if (!IsPostBack) Cargar();
        }

        private void Cargar()
        {
            rptNecesito.DataSource = Conexion.Consultar(
                "SELECT * FROM LibrosNecesitados WHERE UsuarioId = @Uid ORDER BY Id DESC",
                new SqlParameter("@Uid", usuarioId));
            rptNecesito.DataBind();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            string titulo = txtTitulo.Text.Trim();
            string materia = txtMateria.Text.Trim();
            string grado = txtGrado.Text.Trim();

            if (titulo == "" || materia == "" || grado == "")
            {
                lblError.Text = "Completa todos los campos.";
                return;
            }

            Conexion.Ejecutar(
                "INSERT INTO LibrosNecesitados (UsuarioId, Titulo, Materia, Grado) VALUES (@Uid, @T, @M, @G)",
                new SqlParameter("@Uid", usuarioId),
                new SqlParameter("@T", titulo),
                new SqlParameter("@M", materia),
                new SqlParameter("@G", grado));

            txtTitulo.Text = "";
            txtMateria.Text = "";
            txtGrado.Text = "";
            lblError.Text = "";
            Cargar();
        }

        protected void rptNecesito_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "eliminar")
            {
                Conexion.Ejecutar(
                    "DELETE FROM LibrosNecesitados WHERE Id=@Id AND UsuarioId=@Uid",
                    new SqlParameter("@Id", Convert.ToInt32(e.CommandArgument)),
                    new SqlParameter("@Uid", usuarioId));
                Cargar();
            }
        }
    }
}
