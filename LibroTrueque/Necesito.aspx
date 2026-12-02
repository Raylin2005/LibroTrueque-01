<%@ Page Title="Necesito" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Necesito.aspx.cs" Inherits="LibroTrueque.Necesito" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Libros que necesito</h2>
    <div class="tarjeta">
        <h3>Agregar libro que busco</h3>
        <asp:Label ID="lblError" runat="server" CssClass="error" />
        <div class="campo">
            <label>Título:</label>
            <asp:TextBox ID="txtTitulo" runat="server" required="required" />
        </div>
        <div class="campo">
            <label>Materia:</label>
            <asp:TextBox ID="txtMateria" runat="server" required="required" />
        </div>
        <div class="campo">
            <label>Grado:</label>
            <asp:TextBox ID="txtGrado" runat="server" required="required" />
        </div>
        <asp:Button ID="btnAgregar" runat="server" Text="Agregar a mi lista" CssClass="boton" OnClick="btnAgregar_Click" />
    </div>

    <div class="grid">
        <asp:Repeater ID="rptNecesito" runat="server" OnItemCommand="rptNecesito_ItemCommand">
            <ItemTemplate>
                <div class="tarjeta">
                    <h4><%#: Eval("Titulo") %></h4>
                    <p><strong>Materia:</strong> <%#: Eval("Materia") %> | <strong>Grado:</strong> <%#: Eval("Grado") %></p>
                    <asp:HyperLink runat="server" CssClass="boton"
                        NavigateUrl='<%# "~/Catalogo.aspx?buscar=" + Server.UrlEncode(Eval("Titulo").ToString()) %>'>Buscar en catálogo</asp:HyperLink>
                    <asp:LinkButton runat="server" CommandName="eliminar" CommandArgument='<%# Eval("Id") %>'
                        CssClass="boton rojo" CausesValidation="false"
                        OnClientClick="return confirm('¿Eliminar de mi lista?');">Eliminar</asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
