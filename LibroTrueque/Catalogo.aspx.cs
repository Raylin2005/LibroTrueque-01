using System;
using System.Data.SqlClient;

namespace LibroTrueque
{
    public partial class Catalogo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null) Response.Redirect("~/Login.aspx");

            if (!IsPostBack)
            {
                if (Request.QueryString["buscar"] != null)
                    txtFiltro.Text = Request.QueryString["buscar"];
                Cargar();
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Cargar();
        }

        // Solo libros disponibles de otros usuarios, filtrados por título o grado
        private void Cargar()
        {
            string filtro = "%" + txtFiltro.Text.Trim() + "%";

            rptCatalogo.DataSource = Conexion.Consultar(
                "SELECT L.*, U.Nombre AS Duenio " +
                "FROM Libros L INNER JOIN Usuarios U ON L.UsuarioId = U.Id " +
                "WHERE L.Disponible = 1 AND L.UsuarioId <> @Uid " +
                "AND (L.Titulo LIKE @F OR L.Grado LIKE @F) " +
                "ORDER BY L.Titulo",
                new SqlParameter("@Uid", (int)Session["UsuarioId"]),
                new SqlParameter("@F", filtro));
            rptCatalogo.DataBind();
        }
    }
}
