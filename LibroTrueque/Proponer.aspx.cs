using System;
using System.Data;
using System.Data.SqlClient;

namespace LibroTrueque
{
    public partial class Proponer : System.Web.UI.Page
    {
        private int usuarioId;
        private int libroSolicitadoId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null) Response.Redirect("~/Login.aspx");
            usuarioId = (int)Session["UsuarioId"];

            if (!int.TryParse(Request.QueryString["id"], out libroSolicitadoId))
                Response.Redirect("~/Catalogo.aspx");

            if (!IsPostBack)
            {
                // El libro pedido debe estar disponible y no ser mío
                DataTable dt = Conexion.Consultar(
                    "SELECT Titulo FROM Libros WHERE Id=@Id AND Disponible=1 AND UsuarioId<>@Uid",
                    new SqlParameter("@Id", libroSolicitadoId),
                    new SqlParameter("@Uid", usuarioId));
                if (dt.Rows.Count == 0) Response.Redirect("~/Catalogo.aspx");

                lblLibroDeseado.Text = Server.HtmlEncode((string)dt.Rows[0]["Titulo"]);

                ddlMisLibros.DataSource = Conexion.Consultar(
                    "SELECT Id, Titulo FROM Libros WHERE UsuarioId=@Uid AND Disponible=1 ORDER BY Titulo",
                    new SqlParameter("@Uid", usuarioId));
                ddlMisLibros.DataTextField = "Titulo";
                ddlMisLibros.DataValueField = "Id";
                ddlMisLibros.DataBind();

                if (ddlMisLibros.Items.Count == 0)
                {
                    btnEnviar.Enabled = false;
                    lblMensaje.Text = "No tienes libros disponibles para ofrecer.";
                }
            }
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            int libroOfrecidoId;
            if (!int.TryParse(ddlMisLibros.SelectedValue, out libroOfrecidoId))
            {
                lblMensaje.Text = "Elige uno de tus libros.";
                return;
            }

            // Se vuelve a comprobar en el servidor: el pedido es ajeno y disponible,
            // el ofrecido es mío y disponible, y no hay otra propuesta pendiente igual
            DataTable ok = Conexion.Consultar(
                "SELECT 1 FROM Libros A, Libros B " +
                "WHERE A.Id=@Sol AND A.Disponible=1 AND A.UsuarioId<>@Uid " +
                "AND B.Id=@Ofr AND B.Disponible=1 AND B.UsuarioId=@Uid " +
                "AND NOT EXISTS (SELECT 1 FROM Intercambios WHERE LibroSolicitadoId=@Sol " +
                "AND LibroOfrecidoId=@Ofr AND Estado='Pendiente')",
                new SqlParameter("@Sol", libroSolicitadoId),
                new SqlParameter("@Ofr", libroOfrecidoId),
                new SqlParameter("@Uid", usuarioId));

            if (ok.Rows.Count == 0)
            {
                lblMensaje.Text = "No se puede enviar la propuesta (libro no disponible o propuesta repetida).";
                return;
            }

            Conexion.Ejecutar(
                "INSERT INTO Intercambios (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId) " +
                "VALUES (@Sol, @Ofr, @Uid)",
                new SqlParameter("@Sol", libroSolicitadoId),
                new SqlParameter("@Ofr", libroOfrecidoId),
                new SqlParameter("@Uid", usuarioId));

            Response.Redirect("~/Intercambios.aspx");
        }
    }
}
