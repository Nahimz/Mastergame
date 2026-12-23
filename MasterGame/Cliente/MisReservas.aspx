<%@ Page Title="MasterGame | Mis reservas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisReservas.aspx.cs" Inherits="MasterGame.Cliente.MisReservas" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-receipt"></i> Mi cuenta</div>
            <h1>Mis reservas</h1>
            <p>Tu reserva se confirma cuando completas el pago.</p>
        </div>
        <a href="Reservar.aspx" class="btn-mg"><i class="bi bi-calendar-plus"></i> Nueva reserva</a>
    </div>

    <div class="split">
        <div>
            <asp:Repeater ID="rptReservas" runat="server" OnItemCommand="rptReservas_ItemCommand">
                <ItemTemplate>
                    <div class="res-card">
                        <div>
                            <h3>Reserva #<%#: Eval("IdReserva") %> <span class="<%#: Fmt.ClaseEstado(Eval("Estado")) %>"><%#: Eval("Estado") %></span></h3>
                            <div class="res-meta">
                                <span><i class="bi bi-calendar3"></i><%#: Fmt.FechaLarga(Eval("FechaReserva")) %></span>
                                <span><i class="bi bi-clock"></i><%#: Fmt.Hora(Eval("HoraInicio")) %> - <%#: Fmt.Hora(Eval("HoraFin")) %></span>
                                <span><i class="bi <%# (string)Eval("Modalidad") == "Domicilio" ? "bi-truck" : "bi-shop" %>"></i><%#: (string)Eval("Modalidad") == "Domicilio" ? "Delivery: " + Eval("DireccionEntrega") : Eval("Local") %></span>
                            </div>
                            <div style="margin-top: 8px; font-size: 14px"><i class="bi bi-controller text-red"></i> <%#: Eval("Equipos") %></div>
                        </div>
                        <div class="res-side">
                            <span class="price"><%#: Fmt.Soles(Eval("Total")) %></span>
                            <span class="hint">Pagado <%#: Fmt.Soles(Eval("Pagado")) %></span><br />
                            <span class="hint <%# Convert.ToDecimal(Eval("Saldo")) > 0 && EsAbierta(Eval("Estado")) ? "text-red" : "" %>">Saldo <%#: Fmt.Soles(Eval("Saldo")) %></span>
                        </div>
                        <div class="res-actions">
                            <a class="btn-sm-mg" href="../Boleta.aspx?id=<%#: Eval("IdReserva") %>" target="_blank"><i class="bi bi-file-earmark-text"></i> Boleta</a>
                            <asp:LinkButton runat="server" CssClass="btn-sm-mg primary" CommandName="Pagar" CommandArgument='<%# Eval("IdReserva") %>'
                                Visible='<%# Convert.ToDecimal(Eval("Saldo")) > 0 && EsAbierta(Eval("Estado")) %>'><i class="bi bi-wallet2"></i> Pagar</asp:LinkButton>
                            <asp:LinkButton runat="server" CssClass="btn-sm-mg danger" CommandName="Cancelar" CommandArgument='<%# Eval("IdReserva") %>'
                                Visible='<%# EsAbierta(Eval("Estado")) %>' data-confirm="Cancelar esta reserva? Esta accion no se puede deshacer."><i class="bi bi-x-circle"></i> Cancelar</asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <asp:PlaceHolder ID="phVacio" runat="server" Visible="false">
                <div class="panel empty"><i class="bi bi-calendar-x"></i>Aun no tienes reservas. <a href="Reservar.aspx">Haz la primera</a>.</div>
            </asp:PlaceHolder>
        </div>

        <asp:Panel ID="pnlPago" runat="server" CssClass="panel summary" DefaultButton="btnPagar">
            <div class="panel-title"><h3><i class="bi bi-wallet2"></i> Registrar pago</h3></div>
            <asp:PlaceHolder ID="phPagoForm" runat="server">
                <div class="field">
                    <label>Reserva</label>
                    <asp:DropDownList ID="ddlReservaPago" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlReservaPago_SelectedIndexChanged" />
                </div>
                <div class="line"><span>Saldo pendiente</span><b><asp:Literal ID="litSaldo" runat="server" /></b></div>
                <div class="field" style="margin-top: 10px">
                    <label>Monto a pagar (S/)</label>
                    <asp:TextBox ID="txtMonto" runat="server" CssClass="inp" />
                    <span class="hint">Puedes pagar un adelanto o el saldo completo.</span>
                </div>
                <div class="field">
                    <label>Metodo de pago</label>
                    <asp:DropDownList ID="ddlMetodo" runat="server">
                        <asp:ListItem>Yape</asp:ListItem>
                        <asp:ListItem>Plin</asp:ListItem>
                        <asp:ListItem>Tarjeta</asp:ListItem>
                        <asp:ListItem>Transferencia</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <asp:Button ID="btnPagar" runat="server" Text="Pagar" CssClass="btn-mg btn-block" OnClick="btnPagar_Click" />
            </asp:PlaceHolder>
            <asp:PlaceHolder ID="phSinSaldo" runat="server" Visible="false">
                <p class="muted" style="margin: 0"><i class="bi bi-check2-circle text-red"></i> No tienes saldos pendientes.</p>
            </asp:PlaceHolder>
        </asp:Panel>
    </div>
</asp:Content>
