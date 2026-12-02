<%@ Page Title="Intercambios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Intercambios.aspx.cs" Inherits="LibroTrueque.Intercambios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Propuestas recibidas</h2>
    <div class="grid">
        <asp:Repeater ID="rptRecibidas" runat="server" OnItemCommand="rptRecibidas_ItemCommand">
            <ItemTemplate>
                <div class="tarjeta">
                    <p><strong>De:</strong> <%#: Eval("Solicitante") %></p>
                    <p><strong>Te pide tu libro:</strong> <%#: Eval("LibroPedido") %></p>
                    <p><strong>Te ofrece:</strong> <%#: Eval("LibroOfrecido") %></p>
                    <p><strong>Estado:</strong> <%#: Eval("Estado") %></p>
                    <asp:Panel runat="server" CssClass="info" Visible='<%# Eval("Estado").ToString() == "Aceptado" %>'>
                        <strong>Teléfonos:</strong><br />
                        <%#: Eval("Solicitante") %>: <%#: Eval("TelSolicitante") %><br />
                        <%#: Eval("Duenio") %>: <%#: Eval("TelDuenio") %>
                    </asp:Panel>
                    <asp:LinkButton runat="server" CommandName="aceptar" CommandArgument='<%# Eval("Id") %>'
                        CssClass="boton verde" Visible='<%# Eval("Estado").ToString() == "Pendiente" %>'
                        OnClientClick="return confirm('¿Aceptar este intercambio?');">Aceptar</asp:LinkButton>
                    <asp:LinkButton runat="server" CommandName="rechazar" CommandArgument='<%# Eval("Id") %>'
                        CssClass="boton rojo" Visible='<%# Eval("Estado").ToString() == "Pendiente" %>'
                        OnClientClick="return confirm('¿Rechazar esta propuesta?');">Rechazar</asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <h2>Propuestas enviadas</h2>
    <div class="grid">
        <asp:Repeater ID="rptEnviadas" runat="server">
            <ItemTemplate>
                <div class="tarjeta">
                    <p><strong>Para:</strong> <%#: Eval("Duenio") %></p>
                    <p><strong>Pediste su libro:</strong> <%#: Eval("LibroPedido") %></p>
                    <p><strong>Ofreciste tu libro:</strong> <%#: Eval("LibroOfrecido") %></p>
                    <p><strong>Estado:</strong> <%#: Eval("Estado") %></p>
                    <asp:Panel runat="server" CssClass="info" Visible='<%# Eval("Estado").ToString() == "Aceptado" %>'>
                        <strong>Teléfonos:</strong><br />
                        <%#: Eval("Solicitante") %>: <%#: Eval("TelSolicitante") %><br />
                        <%#: Eval("Duenio") %>: <%#: Eval("TelDuenio") %>
                    </asp:Panel>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
