using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace LibroTrueque
{
    public partial class MisLibros : System.Web.UI.Page
    {
        private int usuarioId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null) Response.Redirect("~/Login.aspx");
            usuarioId = (int)Session["UsuarioId"];

            if (!IsPostBack) CargarLibros();
        }

        private void CargarLibros()
        {
            rptMisLibros.DataSource = Conexion.Consultar(
                "SELECT * FROM Libros WHERE UsuarioId = @Uid ORDER BY Id DESC",
                new SqlParameter("@Uid", usuarioId));
            rptMisLibros.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            string titulo = txtTitulo.Text.Trim();
            string materia = txtMateria.Text.Trim();
            string grado = txtGrado.Text.Trim();
            string editorial = txtEditorial.Text.Trim();
            string estado = ddlEstado.SelectedValue;

            if (titulo == "" || materia == "" || grado == "" || editorial == "")
            {
                lblError.Text = "Completa todos los campos.";
                return;
            }

            int libroId = 0;
            bool esNuevo = string.IsNullOrEmpty(hfLibroId.Value);
            if (!esNuevo && !int.TryParse(hfLibroId.Value, out libroId))
            {
                lblError.Text = "Libro no válido.";
                return;
            }

            if (esNuevo)
            {
                Conexion.Ejecutar(
                    "INSERT INTO Libros (UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico) " +
                    "VALUES (@Uid, @T, @M, @G, @E, @Est)",
                    new SqlParameter("@Uid", usuarioId),
                    new SqlParameter("@T", titulo),
                    new SqlParameter("@M", materia),
                    new SqlParameter("@G", grado),
                    new SqlParameter("@E", editorial),
                    new SqlParameter("@Est", estado));
            }
            else
            {
                // UsuarioId en el WHERE: solo se pueden editar los libros propios
                Conexion.Ejecutar(
                    "UPDATE Libros SET Titulo=@T, Materia=@M, Grado=@G, Editorial=@E, EstadoFisico=@Est " +
                    "WHERE Id=@Id AND UsuarioId=@Uid AND Disponible=1",
                    new SqlParameter("@T", titulo),
                    new SqlParameter("@M", materia),
                    new SqlParameter("@G", grado),
                    new SqlParameter("@E", editorial),
                    new SqlParameter("@Est", estado),
                    new SqlParameter("@Id", libroId),
                    new SqlParameter("@Uid", usuarioId));
            }

            Limpiar();
            CargarLibros();
        }

        protected void rptMisLibros_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "editar")
            {
                DataTable dt = Conexion.Consultar(
                    "SELECT * FROM Libros WHERE Id=@Id AND UsuarioId=@Uid AND Disponible=1",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@Uid", usuarioId));

                if (dt.Rows.Count > 0)
                {
                    DataRow f = dt.Rows[0];
                    hfLibroId.Value = id.ToString();
                    txtTitulo.Text = (string)f["Titulo"];
                    txtMateria.Text = (string)f["Materia"];
                    txtGrado.Text = (string)f["Grado"];
                    txtEditorial.Text = (string)f["Editorial"];
                    ddlEstado.SelectedValue = (string)f["EstadoFisico"];
                    lblFormTitulo.Text = "Editar libro";
                    btnCancelar.Visible = true;
                }
            }
            else if (e.CommandName == "eliminar")
            {
                // Una sola transacción: borra las propuestas del libro y el libro (solo si es mío)
                Conexion.Ejecutar(
                    "SET XACT_ABORT ON; BEGIN TRAN; " +
                    "DELETE FROM Intercambios WHERE (LibroSolicitadoId=@Id OR LibroOfrecidoId=@Id) " +
                    "AND EXISTS (SELECT 1 FROM Libros WHERE Id=@Id AND UsuarioId=@Uid AND Disponible=1); " +
                    "DELETE FROM Libros WHERE Id=@Id AND UsuarioId=@Uid AND Disponible=1; " +
                    "COMMIT;",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@Uid", usuarioId));

                Limpiar();
                CargarLibros();
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            hfLibroId.Value = "";
            txtTitulo.Text = "";
            txtMateria.Text = "";
            txtGrado.Text = "";
            txtEditorial.Text = "";
            ddlEstado.SelectedValue = "Bueno";
            lblError.Text = "";
            lblFormTitulo.Text = "Agregar libro";
            btnCancelar.Visible = false;
        }
    }
}
