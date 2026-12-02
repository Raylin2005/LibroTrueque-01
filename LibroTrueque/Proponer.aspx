<%@ Page Title="Proponer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Proponer.aspx.cs" Inherits="LibroTrueque.Proponer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Proponer intercambio</h2>
    <div class="tarjeta">
        <h3>Libro que deseas:</h3>
        <p><asp:Label ID="lblLibroDeseado" runat="server" Font-Bold="true" /></p>
        <hr />
        <h3>Selecciona cuál libro tuyo ofreces a cambio:</h3>
        <div class="campo">
            <asp:DropDownList ID="ddlMisLibros" runat="server" />
        </div>
        <asp:Button ID="btnEnviar" runat="server" Text="Enviar propuesta" CssClass="boton verde" OnClick="btnEnviar_Click" />
        <asp:Label ID="lblMensaje" runat="server" CssClass="error" />
    </div>
</asp:Content>
