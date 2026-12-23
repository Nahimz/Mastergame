<%@ Page Title="MasterGame | Mis asignaciones" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Asignaciones.aspx.cs" Inherits="MasterGame.Trabajador.Asignaciones" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-clipboard-check"></i> Mi trabajo</div>
            <h1>Reservas asignadas a ti</h1>
            <p>Prepara los equipos, atiende al cliente y marca la reserva como atendida al terminar.</p>
        </div>
    </div>

    <div class="grid grid-3" style="margin-bottom: 24px">
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-calendar-day"></i></span><div><b><asp:Literal ID="litHoy" runat="server" /></b><span>Para hoy</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-hourglass-split"></i></span><div><b><asp:Literal ID="litPendientes" runat="server" /></b><span>Por atender</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-check2-all"></i></span><div><b><asp:Literal ID="litFinalizadas" runat="server" /></b><span>Atendidas</span></div></div></div>
    </div>

    <div class="tabs">
        <a href="Asignaciones.aspx" class="<%: VerHistorial ? "" : "on" %>">Por atender</a>
        <a href="Asignaciones.aspx?ver=historial" class="<%: VerHistorial ? "on" : "" %>">Historial</a>
    </div>

    <asp:Repeater ID="rptAsignaciones" runat="server" OnItemCommand="rptAsignaciones_ItemCommand">
        <ItemTemplate>
            <div class="res-card">
                <div>
                    <h3>Reserva #<%#: Eval("IdReserva") %> <span class="<%#: Fmt.ClaseEstado(Eval("Estado")) %>"><%#: Eval("Estado") %></span></h3>
                    <div class="res-meta">
                        <span><i class="bi bi-calendar3"></i><%#: Fmt.FechaLarga(Eval("FechaReserva")) %></span>
                        <span><i class="bi bi-clock"></i><%#: Fmt.Hora(Eval("HoraInicio")) %> - <%#: Fmt.Hora(Eval("HoraFin")) %></span>
                        <span><i class="bi bi-person"></i><%#: Eval("Cliente") %></span>
                        <span><i class="bi bi-telephone"></i><%#: Eval("Telefono") %></span>
                    </div>
                    <div class="res-meta" style="margin-top: 4px">
                        <span><i class="bi <%# (string)Eval("Modalidad") == "Domicilio" ? "bi-truck" : "bi-shop" %>"></i><%#: (string)Eval("Modalidad") == "Domicilio" ? "Llevar a: " + Eval("DireccionEntrega") : "En " + Eval("Local") %></span>
                    </div>
                    <div style="margin-top: 8px; font-size: 14px"><i class="bi bi-controller text-red"></i> <%#: Eval("Equipos") %></div>
                    <asp:PlaceHolder runat="server" Visible='<%# Eval("Observaciones") != DBNull.Value %>'>
                        <div class="hint" style="margin-top: 6px"><i class="bi bi-chat-left-text"></i> <%#: Eval("Observaciones") %></div>
                    </asp:PlaceHolder>
                </div>
                <div class="res-side">
                    <span class="price"><%#: Fmt.Soles(Eval("Total")) %></span>
                    <span class="hint <%# Convert.ToDecimal(Eval("Saldo")) > 0 ? "text-red" : "" %>">Saldo por cobrar <%#: Fmt.Soles(Eval("Saldo")) %></span>
                </div>
                <div class="res-actions">
                    <a class="btn-sm-mg" href="../Boleta.aspx?id=<%#: Eval("IdReserva") %>" target="_blank"><i class="bi bi-file-earmark-text"></i> Boleta</a>
                    <asp:LinkButton runat="server" CssClass="btn-sm-mg primary" CommandName="Finalizar" CommandArgument='<%# Eval("IdReserva") %>'
                        Visible='<%# EsAbierta(Eval("Estado")) %>' data-confirm="Marcar esta reserva como atendida?"><i class="bi bi-check2-circle"></i> Marcar como atendida</asp:LinkButton>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
    <asp:PlaceHolder ID="phVacio" runat="server" Visible="false">
        <div class="panel empty"><i class="bi bi-cup-hot"></i>No tienes reservas en esta lista.</div>
    </asp:PlaceHolder>
</asp:Content>
