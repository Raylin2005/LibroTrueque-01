using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace LibroTrueque
{
    public partial class Intercambios : System.Web.UI.Page
    {
        private int usuarioId;

        // Los teléfonos solo salen de la base de datos cuando la propuesta está aceptada
        private const string Consulta =
            "SELECT I.Id, I.Estado, US.Nombre AS Solicitante, UD.Nombre AS Duenio, " +
            "L1.Titulo AS LibroPedido, L2.Titulo AS LibroOfrecido, " +
            "CASE WHEN I.Estado = 'Aceptado' THEN US.Telefono END AS TelSolicitante, " +
            "CASE WHEN I.Estado = 'Aceptado' THEN UD.Telefono END AS TelDuenio " +
            "FROM Intercambios I " +
            "INNER JOIN Libros L1 ON I.LibroSolicitadoId = L1.Id " +
            "INNER JOIN Libros L2 ON I.LibroOfrecidoId = L2.Id " +
            "INNER JOIN Usuarios US ON I.SolicitanteId = US.Id " +
            "INNER JOIN Usuarios UD ON L1.UsuarioId = UD.Id ";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null) Response.Redirect("~/Login.aspx");
            usuarioId = (int)Session["UsuarioId"];

            if (!IsPostBack) Cargar();
        }

        private void Cargar()
        {
            // Recibidas: el libro pedido es mío
            rptRecibidas.DataSource = Conexion.Consultar(
                Consulta + "WHERE L1.UsuarioId = @Uid ORDER BY I.Id DESC",
                new SqlParameter("@Uid", usuarioId));
            rptRecibidas.DataBind();

            // Enviadas: yo hice la propuesta
            rptEnviadas.DataSource = Conexion.Consultar(
                Consulta + "WHERE I.SolicitanteId = @Uid ORDER BY I.Id DESC",
                new SqlParameter("@Uid", usuarioId));
            rptEnviadas.DataBind();
        }

        protected void rptRecibidas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "aceptar")
            {
                // Una sola transacción. Solo acepta el dueño del libro pedido, si la propuesta
                // está pendiente y los dos libros siguen disponibles; si no, no cambia nada.
                Conexion.Ejecutar(
                    "SET XACT_ABORT ON; BEGIN TRAN; " +
                    "DECLARE @A INT, @B INT; " +
                    "SELECT @A = I.LibroSolicitadoId, @B = I.LibroOfrecidoId " +
                    "FROM Intercambios I INNER JOIN Libros L ON L.Id = I.LibroSolicitadoId " +
                    "WHERE I.Id = @Id AND I.Estado = 'Pendiente' AND L.UsuarioId = @Uid; " +
                    "IF @A IS NULL OR (SELECT COUNT(*) FROM Libros " +
                    "WHERE Id IN (@A, @B) AND Disponible = 1) <> 2 " +
                    "BEGIN ROLLBACK; RETURN; END " +
                    "UPDATE Libros SET Disponible = 0 WHERE Id IN (@A, @B); " +
                    "UPDATE Intercambios SET Estado = 'Aceptado' WHERE Id = @Id; " +
                    "UPDATE Intercambios SET Estado = 'Rechazado' " +
                    "WHERE Estado = 'Pendiente' AND Id <> @Id " +
                    "AND (LibroSolicitadoId IN (@A, @B) OR LibroOfrecidoId IN (@A, @B)); " +
                    "COMMIT;",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@Uid", usuarioId));
            }
            else if (e.CommandName == "rechazar")
            {
                Conexion.Ejecutar(
                    "UPDATE Intercambios SET Estado = 'Rechazado' " +
                    "WHERE Id = @Id AND Estado = 'Pendiente' " +
                    "AND LibroSolicitadoId IN (SELECT Id FROM Libros WHERE UsuarioId = @Uid)",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@Uid", usuarioId));
            }

            Cargar();
        }
    }
}
