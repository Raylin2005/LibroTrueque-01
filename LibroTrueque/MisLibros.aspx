<%@ Page Title="Mis libros" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisLibros.aspx.cs" Inherits="LibroTrueque.MisLibros" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Mis libros disponibles</h2>
    <div class="tarjeta">
        <h3><asp:Label ID="lblFormTitulo" runat="server" Text="Agregar libro" /></h3>
        <asp:Label ID="lblError" runat="server" CssClass="error" />
        <asp:HiddenField ID="hfLibroId" runat="server" />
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
        <div class="campo">
            <label>Editorial:</label>
            <asp:TextBox ID="txtEditorial" runat="server" required="required" />
        </div>
        <div class="campo">
            <label>Estado físico:</label>
            <asp:DropDownList ID="ddlEstado" runat="server">
                <asp:ListItem>Nuevo</asp:ListItem>
                <asp:ListItem Selected="True">Bueno</asp:ListItem>
                <asp:ListItem>Usado</asp:ListItem>
            </asp:DropDownList>
        </div>
        <asp:Button ID="btnGuardar" runat="server" Text="Guardar libro" CssClass="boton" OnClick="btnGuardar_Click" />
        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="boton rojo" Visible="false"
            UseSubmitBehavior="false" OnClick="btnCancelar_Click" />
    </div>

    <h3>Libros registrados</h3>
    <div class="grid">
        <asp:Repeater ID="rptMisLibros" runat="server" OnItemCommand="rptMisLibros_ItemCommand">
            <ItemTemplate>
                <div class="tarjeta">
                    <h4><%#: Eval("Titulo") %></h4>
                    <p><strong>Materia:</strong> <%#: Eval("Materia") %> | <strong>Grado:</strong> <%#: Eval("Grado") %></p>
                    <p><strong>Editorial:</strong> <%#: Eval("Editorial") %> | <strong>Estado:</strong> <%#: Eval("EstadoFisico") %></p>
                    <p><strong>Trueque:</strong> <%# (bool)Eval("Disponible") ? "Disponible" : "Intercambiado" %></p>
                    <asp:LinkButton runat="server" CommandName="editar" CommandArgument='<%# Eval("Id") %>'
                        CssClass="boton" CausesValidation="false" Visible='<%# (bool)Eval("Disponible") %>'>Editar</asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="eliminar" CommandArgument='<%# Eval("Id") %>'
                        CssClass="boton rojo" CausesValidation="false" Visible='<%# (bool)Eval("Disponible") %>'
                        OnClientClick="return confirm('¿Eliminar este libro?');">Eliminar</asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
