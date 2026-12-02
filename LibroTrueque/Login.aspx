<%@ Page Title="Entrar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LibroTrueque.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tarjeta" style="max-width:400px; margin:auto;">
        <h2>Iniciar sesión</h2>
        <asp:Label ID="lblError" runat="server" CssClass="error" />
        <div class="campo">
            <label>Correo:</label>
            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" required="required" />
        </div>
        <div class="campo">
            <label>Contraseña:</label>
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" required="required" />
        </div>
        <asp:Button ID="btnEntrar" runat="server" Text="Iniciar sesión" CssClass="boton" OnClick="btnEntrar_Click" />
    </div>
</asp:Content>
