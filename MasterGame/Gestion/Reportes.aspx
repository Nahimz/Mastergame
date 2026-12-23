<%@ Page Title="MasterGame | Reportes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reportes.aspx.cs" Inherits="MasterGame.Gestion.Reportes" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-bar-chart-line"></i> Gestion</div>
            <h1>Reportes</h1>
            <p>Ingresos por fecha de uso y equipos con mas demanda (no incluye reservas canceladas).</p>
        </div>
        <asp:Panel runat="server" DefaultButton="btnVer" CssClass="d-flex gap-2 align-items-end">
            <div class="field" style="margin: 0"><label>Desde</label><asp:TextBox ID="txtDesde" runat="server" TextMode="Date" /></div>
            <div class="field" style="margin: 0"><label>Hasta</label><asp:TextBox ID="txtHasta" runat="server" TextMode="Date" /></div>
            <asp:LinkButton ID="btnVer" runat="server" CssClass="btn-mg" OnClick="btnVer_Click"><i class="bi bi-arrow-repeat"></i> Ver</asp:LinkButton>
        </asp:Panel>
    </div>

    <div class="grid grid-4" style="margin-bottom: 22px">
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-receipt"></i></span><div><b><asp:Literal ID="litReservas" runat="server" /></b><span>Reservas</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-graph-up-arrow"></i></span><div><b><asp:Literal ID="litReservado" runat="server" /></b><span>Total reservado</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-cash-stack"></i></span><div><b><asp:Literal ID="litCobrado" runat="server" /></b><span>Total cobrado</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-hourglass"></i></span><div><b><asp:Literal ID="litPorCobrar" runat="server" /></b><span>Por cobrar</span></div></div></div>
    </div>

    <div class="grid grid-2">
        <div class="panel">
            <div class="panel-title"><h2><i class="bi bi-calendar3"></i> Ingresos por fecha</h2></div>
            <asp:Repeater ID="rptFechas" runat="server">
                <ItemTemplate>
                    <div class="hbar">
                        <span><%#: Fmt.Fecha(Eval("FechaReserva")) %> <span class="hint">(<%#: Eval("CantidadReservas") %>)</span></span>
                        <div class="track"><span style="width: <%#: Ancho(Eval("TotalReservado"), MaxFecha) %>%"></span></div>
                        <span class="num strong" style="text-align: right"><%#: Fmt.Soles(Eval("TotalReservado")) %></span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:PlaceHolder ID="phSinFechas" runat="server" Visible="false"><div class="empty"><i class="bi bi-bar-chart"></i>Sin reservas en ese rango.</div></asp:PlaceHolder>
        </div>

        <div class="panel">
            <div class="panel-title"><h2><i class="bi bi-trophy"></i> Equipos mas reservados</h2></div>
            <asp:Repeater ID="rptTop" runat="server">
                <ItemTemplate>
                    <div class="hbar">
                        <span><span class="strong"><%#: Eval("Equipo") %></span><br /><span class="hint"><%#: Eval("Categoria") %></span></span>
                        <div class="track"><span style="width: <%#: Ancho(Eval("VecesReservado"), MaxTop) %>%"></span></div>
                        <span class="num" style="text-align: right"><b><%#: Eval("VecesReservado") %></b> uds<br /><span class="hint"><%#: Fmt.Soles(Eval("IngresoGenerado")) %></span></span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <div class="panel" style="margin-top: 22px">
        <div class="panel-title"><h2><i class="bi bi-table"></i> Ingresos por equipo (historico)</h2></div>
        <div class="table-wrap">
            <table class="tbl">
                <thead><tr><th>Equipo</th><th>Categoria</th><th class="num">Reservas</th><th class="num">Ingreso</th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptIngresos" runat="server">
                        <ItemTemplate>
                            <tr><td class="strong"><%#: Eval("Equipo") %></td><td><%#: Eval("Categoria") %></td><td class="num"><%#: Eval("TotalReservas") %></td><td class="num"><%#: Fmt.Soles(Eval("IngresoTotal")) %></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
