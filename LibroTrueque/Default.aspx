<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LibroTrueque.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tarjeta" style="text-align:center; padding:40px 20px;">
        <h1>Bienvenido a LibroTrueque</h1>
        <p>Intercambia los libros escolares del año pasado con otros padres sin gastar dinero.</p>

        <asp:PlaceHolder ID="phVisitante" runat="server">
            <a href="Login.aspx" class="boton">Iniciar sesión</a>
            <a href="Registro.aspx" class="boton verde">Crear cuenta</a>
        </asp:PlaceHolder>

        <asp:PlaceHolder ID="phUsuario" runat="server">
            <p>Hola, <strong><asp:Label ID="lblNombre" runat="server" /></strong>.
               Usa el menú superior para gestionar tus libros y trueques.</p>
        </asp:PlaceHolder>
    </div>
</asp:Content>
