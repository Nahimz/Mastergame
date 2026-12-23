<%@ Page Title="MasterGame | Mis entradas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisEventos.aspx.cs" Inherits="MasterGame.Cliente.MisEventos" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-ticket-perforated"></i> Mi cuenta</div>
            <h1>Mis entradas a eventos</h1>
            <p>El pago de la entrada se realiza el dia del evento en el local.</p>
        </div>
        <a href="../Eventos.aspx" class="btn-ghost"><i class="bi bi-trophy"></i> Ver eventos</a>
    </div>

    <div class="table-wrap">
        <table class="tbl">
            <thead>
                <tr><th>Evento</th><th>Fecha</th><th>Lugar</th><th class="num">Entradas</th><th class="num">Total</th><th>Estado</th><th></th></tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptInscripciones" runat="server" OnItemCommand="rptInscripciones_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><span class="strong"><%#: Eval("Evento") %></span><br /><span class="hint"><%#: Eval("Tipo") %></span></td>
                            <td><%#: Fmt.Fecha(Eval("FechaEvento")) %> <span class="hint"><%#: Fmt.Hora(Eval("HoraInicio")) %></span></td>
                            <td><%#: Eval("Lugar") %></td>
                            <td class="num"><%#: Eval("Entradas") %></td>
                            <td class="num"><%#: Fmt.Soles(Eval("Total")) %></td>
                            <td><span class="<%# (string)Eval("Estado") == "Confirmada" ? "tag tag-green" : "tag tag-muted" %>"><%#: Eval("Estado") %></span></td>
                            <td>
                                <asp:LinkButton runat="server" CssClass="btn-sm-mg danger" CommandName="Cancelar" CommandArgument='<%# Eval("IdInscripcion") %>'
                                    Visible='<%# (string)Eval("Estado") == "Confirmada" && Convert.ToDateTime(Eval("FechaEvento")) >= DateTime.Today %>'
                                    data-confirm="Cancelar tu inscripcion a este evento?">Cancelar</asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
        <asp:PlaceHolder ID="phVacio" runat="server" Visible="false">
            <div class="empty"><i class="bi bi-ticket"></i>Todavia no separaste entradas.</div>
        </asp:PlaceHolder>
    </div>
</asp:Content>
