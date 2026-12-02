<%@ Page Title="Registro" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="LibroTrueque.Registro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tarjeta" style="max-width:400px; margin:auto;">
        <h2>Registro de usuario</h2>
        <asp:Label ID="lblError" runat="server" CssClass="error" />
        <div class="campo">
            <label>Nombre:</label>
            <asp:TextBox ID="txtNombre" runat="server" required="required" />
        </div>
        <div class="campo">
            <label>Correo:</label>
            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" required="required" />
        </div>
        <div class="campo">
            <label>Teléfono:</label>
            <asp:TextBox ID="txtTelefono" runat="server" TextMode="Phone" required="required" />
        </div>
        <div class="campo">
            <label>Contraseña (mínimo 6 caracteres):</label>
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" required="required" />
        </div>
        <asp:Button ID="btnGuardar" runat="server" Text="Crear cuenta" CssClass="boton" OnClick="btnGuardar_Click" />
    </div>
</asp:Content>
