<%@ Page Title="MasterGame | Reservas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reservas.aspx.cs" Inherits="MasterGame.Gestion.Reservas" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-calendar-check"></i> Gestion</div>
            <h1>Reservas</h1>
            <p>Cambia estados, asigna al personal responsable y registra los cobros.</p>
        </div>
    </div>

    <asp:Panel runat="server" CssClass="panel" DefaultButton="btnFiltrar" style="margin-bottom: 18px">
        <div class="filters">
            <div class="field"><label>Estado</label>
                <asp:DropDownList ID="ddlFiltroEstado" runat="server">
                    <asp:ListItem Value="">Abiertas (pendiente / confirmada)</asp:ListItem>
                    <asp:ListItem Value="*">Todas</asp:ListItem>
                    <asp:ListItem>Pendiente</asp:ListItem>
                    <asp:ListItem>Confirmada</asp:ListItem>
                    <asp:ListItem>Finalizada</asp:ListItem>
                    <asp:ListItem>Cancelada</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="field"><label>Desde</label><asp:TextBox ID="txtDesde" runat="server" TextMode="Date" /></div>
            <div class="field"><label>Hasta</label><asp:TextBox ID="txtHasta" runat="server" TextMode="Date" /></div>
            <div class="field"><label>Cliente, DNI o # reserva</label><asp:TextBox ID="txtTexto" runat="server" MaxLength="60" /></div>
            <div class="field"><asp:LinkButton ID="btnFiltrar" runat="server" CssClass="btn-mg" OnClick="btnFiltrar_Click"><i class="bi bi-funnel"></i> Filtrar</asp:LinkButton></div>
        </div>
    </asp:Panel>

    <div class="<%: PuedePagos ? "split split-wide" : "" %>">
        <div class="table-wrap">
            <table class="tbl">
                <thead>
                    <tr><th>#</th><th>Cliente</th><th>Uso</th><th>Equipos / entrega</th><th class="num">Total</th><th class="num">Saldo</th><th>Estado y responsable</th><th></th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptReservas" runat="server" OnItemDataBound="rptReservas_ItemDataBound" OnItemCommand="rptReservas_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td class="strong"><%#: Eval("IdReserva") %></td>
                                <td><span class="strong"><%#: Eval("Cliente") %></span><br /><span class="hint">DNI <%#: Eval("Dni") == DBNull.Value ? "-" : Eval("Dni") %> &middot; <%#: Eval("Telefono") %></span></td>
                                <td style="white-space: nowrap"><%#: Fmt.Fecha(Eval("FechaReserva")) %><br /><span class="hint"><%#: Fmt.Hora(Eval("HoraInicio")) %> - <%#: Fmt.Hora(Eval("HoraFin")) %></span></td>
                                <td style="min-width: 200px"><%#: Eval("Equipos") %><br />
                                    <span class="hint"><i class="bi <%# (string)Eval("Modalidad") == "Domicilio" ? "bi-truck" : "bi-shop" %>"></i> <%#: (string)Eval("Modalidad") == "Domicilio" ? Eval("DireccionEntrega") : Eval("Local") %></span></td>
                                <td class="num"><%#: Fmt.Soles(Eval("Total")) %></td>
                                <td class="num <%# Convert.ToDecimal(Eval("Saldo")) > 0 ? "text-red" : "" %>"><%#: Fmt.Soles(Eval("Saldo")) %></td>
                                <td style="min-width: 220px">
                                    <span class="<%#: Fmt.ClaseEstado(Eval("Estado")) %>"><%#: Eval("Estado") %></span>
                                    <span class="hint d-block" style="margin-top: 4px"><i class="bi bi-person-badge"></i> <%#: Eval("Trabajador") == DBNull.Value ? "Sin asignar" : Eval("Trabajador") %></span>
                                    <asp:PlaceHolder ID="phEditar" runat="server">
                                        <div class="acts" style="margin-top: 8px">
                                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="inp inp-sm" style="width: auto">
                                                <asp:ListItem>Pendiente</asp:ListItem>
                                                <asp:ListItem>Confirmada</asp:ListItem>
                                                <asp:ListItem>Finalizada</asp:ListItem>
                                                <asp:ListItem>Cancelada</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:LinkButton runat="server" CssClass="btn-sm-mg" CommandName="Estado" CommandArgument='<%# Eval("IdReserva") %>' ToolTip="Cambiar estado"><i class="bi bi-check2"></i></asp:LinkButton>
                                        </div>
                                        <div class="acts" style="margin-top: 6px">
                                            <asp:DropDownList ID="ddlTrabajador" runat="server" CssClass="inp inp-sm" style="width: auto" DataTextField="NombreCompleto" DataValueField="IdUsuario" />
                                            <asp:LinkButton runat="server" CssClass="btn-sm-mg" CommandName="Asignar" CommandArgument='<%# Eval("IdReserva") %>' ToolTip="Asignar trabajador"><i class="bi bi-person-check"></i></asp:LinkButton>
                                        </div>
                                    </asp:PlaceHolder>
                                </td>
                                <td>
                                    <div class="acts">
                                        <asp:LinkButton ID="btnCobrar" runat="server" CssClass="btn-sm-mg primary" CommandName="Cobrar" CommandArgument='<%# Eval("IdReserva") %>'><i class="bi bi-cash"></i> Cobrar</asp:LinkButton>
                                        <asp:HyperLink ID="lnkBoleta" runat="server" CssClass="btn-sm-mg" Target="_blank" NavigateUrl='<%# "~/Boleta.aspx?id=" + Eval("IdReserva") %>'><i class="bi bi-file-earmark-text"></i></asp:HyperLink>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:PlaceHolder ID="phVacio" runat="server" Visible="false"><div class="empty"><i class="bi bi-inbox"></i>No hay reservas con esos filtros.</div></asp:PlaceHolder>
        </div>

        <asp:Panel ID="pnlCobro" runat="server" CssClass="panel summary" DefaultButton="btnRegistrarPago">
            <div class="panel-title"><h3><i class="bi bi-cash-coin"></i> Registrar cobro</h3></div>
            <div class="field">
                <label>Reserva con saldo</label>
                <asp:DropDownList ID="ddlCobroReserva" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCobroReserva_SelectedIndexChanged" />
            </div>
            <div class="line"><span>Saldo</span><b><asp:Literal ID="litCobroSaldo" runat="server" Mode="Encode" /></b></div>
            <div class="field" style="margin-top: 10px">
                <label>Monto (S/)</label>
                <asp:TextBox ID="txtCobroMonto" runat="server" CssClass="inp" />
            </div>
            <div class="field">
                <label>Metodo</label>
                <asp:DropDownList ID="ddlCobroMetodo" runat="server">
                    <asp:ListItem>Efectivo</asp:ListItem>
                    <asp:ListItem>Yape</asp:ListItem>
                    <asp:ListItem>Plin</asp:ListItem>
                    <asp:ListItem>Tarjeta</asp:ListItem>
                    <asp:ListItem>Transferencia</asp:ListItem>
                </asp:DropDownList>
            </div>
            <asp:Button ID="btnRegistrarPago" runat="server" Text="Registrar cobro" CssClass="btn-mg btn-block" OnClick="btnRegistrarPago_Click" />
            <p class="hint" style="margin: 10px 0 0">Al completar el total, la reserva pasa a <b>Confirmada</b>.</p>
        </asp:Panel>
    </div>
</asp:Content>
