<%@ Page Title="MasterGame | Panel" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Panel.aspx.cs" Inherits="MasterGame.Gestion.Panel" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-speedometer2"></i> Gestion</div>
            <h1>Hola, <asp:Literal ID="litNombre" runat="server" Mode="Encode" /></h1>
            <p>Resumen de la operacion de hoy, <asp:Literal ID="litFecha" runat="server" Mode="Encode" />.</p>
        </div>
    </div>

    <div class="grid grid-4" style="margin-bottom: 22px">
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-calendar-day"></i></span><div><b><asp:Literal ID="litHoy" runat="server" /></b><span>Reservas para hoy</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-hourglass-split"></i></span><div><b><asp:Literal ID="litPendientes" runat="server" /></b><span>Pendientes de pago</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-person-exclamation"></i></span><div><b><asp:Literal ID="litSinAsignar" runat="server" /></b><span>Sin trabajador asignado</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-cash-coin"></i></span><div><b><asp:Literal ID="litCobradoMes" runat="server" /></b><span>Cobrado este mes</span></div></div></div>
    </div>

    <div class="split">
        <div class="panel">
            <div class="panel-title">
                <h2><i class="bi bi-calendar-week"></i> Proximas reservas</h2>
                <asp:HyperLink ID="lnkTodas" runat="server" NavigateUrl="~/Gestion/Reservas.aspx" CssClass="btn-sm-mg">Ver todas</asp:HyperLink>
            </div>
            <div class="table-wrap">
                <table class="tbl">
                    <thead><tr><th>#</th><th>Cliente</th><th>Fecha</th><th>Equipos</th><th>Estado</th><th>Trabajador</th></tr></thead>
                    <tbody>
                        <asp:Repeater ID="rptProximas" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td class="strong"><%#: Eval("IdReserva") %></td>
                                    <td><%#: Eval("Cliente") %></td>
                                    <td><%#: Fmt.Fecha(Eval("FechaReserva")) %><br /><span class="hint"><%#: Fmt.Hora(Eval("HoraInicio")) %> - <%#: Fmt.Hora(Eval("HoraFin")) %></span></td>
                                    <td class="hint"><%#: Eval("Equipos") %></td>
                                    <td><span class="<%#: Fmt.ClaseEstado(Eval("Estado")) %>"><%#: Eval("Estado") %></span></td>
                                    <td><%#: Eval("Trabajador") == DBNull.Value ? "-" : Eval("Trabajador") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
                <asp:PlaceHolder ID="phSinProximas" runat="server" Visible="false"><div class="empty"><i class="bi bi-calendar-check"></i>No hay reservas proximas.</div></asp:PlaceHolder>
            </div>
        </div>

        <div class="panel">
            <div class="panel-title"><h3><i class="bi bi-grid-1x2"></i> Accesos</h3></div>
            <div class="d-grid gap-2">
                <asp:HyperLink ID="lnkReservas" runat="server" NavigateUrl="~/Gestion/Reservas.aspx" CssClass="btn-ghost"><i class="bi bi-calendar-check"></i> Gestionar reservas</asp:HyperLink>
                <asp:HyperLink ID="lnkEquipos" runat="server" NavigateUrl="~/Gestion/Equipos.aspx" CssClass="btn-ghost"><i class="bi bi-joystick"></i> Equipos y categorias</asp:HyperLink>
                <asp:HyperLink ID="lnkEventos" runat="server" NavigateUrl="~/Gestion/Eventos.aspx" CssClass="btn-ghost"><i class="bi bi-calendar-event"></i> Eventos</asp:HyperLink>
                <asp:HyperLink ID="lnkReportes" runat="server" NavigateUrl="~/Gestion/Reportes.aspx" CssClass="btn-ghost"><i class="bi bi-bar-chart-line"></i> Reportes</asp:HyperLink>
                <asp:HyperLink ID="lnkUsuarios" runat="server" NavigateUrl="~/Gestion/Usuarios.aspx" CssClass="btn-ghost"><i class="bi bi-people"></i> Usuarios y permisos</asp:HyperLink>
                <asp:HyperLink ID="lnkAsignaciones" runat="server" NavigateUrl="~/Trabajador/Asignaciones.aspx" CssClass="btn-ghost"><i class="bi bi-clipboard-check"></i> Mis asignaciones</asp:HyperLink>
            </div>
            <h3 style="font-size: 15px; margin-top: 22px">Tus permisos</h3>
            <div class="chips"><asp:Literal ID="litPermisos" runat="server" /></div>
        </div>
    </div>
</asp:Content>
