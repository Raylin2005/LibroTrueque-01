<%@ Page Title="Catálogo" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Catalogo.aspx.cs" Inherits="LibroTrueque.Catalogo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Catálogo de libros de otros padres</h2>
    <asp:Panel runat="server" CssClass="tarjeta buscar" DefaultButton="btnBuscar">
        <asp:TextBox ID="txtFiltro" runat="server" placeholder="Buscar por título o grado..." />
        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="boton" OnClick="btnBuscar_Click" />
    </asp:Panel>

    <div class="grid">
        <asp:Repeater ID="rptCatalogo" runat="server">
            <ItemTemplate>
                <div class="tarjeta">
                    <h4><%#: Eval("Titulo") %></h4>
                    <p><strong>Materia:</strong> <%#: Eval("Materia") %> | <strong>Grado:</strong> <%#: Eval("Grado") %></p>
                    <p><strong>Editorial:</strong> <%#: Eval("Editorial") %> | <strong>Estado:</strong> <%#: Eval("EstadoFisico") %></p>
                    <p><strong>Dueño:</strong> <%#: Eval("Duenio") %></p>
                    <asp:HyperLink runat="server" CssClass="boton verde"
                        NavigateUrl='<%# "~/Proponer.aspx?id=" + Eval("Id") %>'>Proponer intercambio</asp:HyperLink>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
