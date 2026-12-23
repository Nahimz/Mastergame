<%@ Page Title="MasterGame | Boleta" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Boleta.aspx.cs" Inherits="MasterGame.Boleta" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:PlaceHolder ID="phBoleta" runat="server">
        <div class="d-flex justify-content-between align-items-center no-print" style="max-width: 780px; margin: 0 auto 16px">
            <a href="javascript:history.back()" class="btn-sm-mg"><i class="bi bi-arrow-left"></i> Volver</a>
            <button type="button" class="btn-mg" onclick="window.print()"><i class="bi bi-printer"></i> Imprimir</button>
        </div>
        <div class="receipt">
            <div class="r-head">
                <div>
                    <div class="brand-name" style="font-size: 24px">MASTER<span>GAME</span></div>
                    <div><asp:Literal ID="litLocal" runat="server" Mode="Encode" /></div>
                    <div><asp:Literal ID="litLocalDir" runat="server" Mode="Encode" /></div>
                    <div><asp:Literal ID="litLocalTel" runat="server" Mode="Encode" /></div>
                </div>
                <div class="r-box">
                    <asp:PlaceHolder ID="phRuc" runat="server"><span>RUC <asp:Literal ID="litRuc" runat="server" Mode="Encode" /></span></asp:PlaceHolder>
                    <b>BOLETA DE VENTA</b>
                    <span><asp:Literal ID="litNumero" runat="server" Mode="Encode" /></span>
                </div>
            </div>

            <div class="r-grid">
                <div><div class="lbl-r">Cliente</div><asp:Literal ID="litCliente" runat="server" Mode="Encode" /></div>
                <div><div class="lbl-r">DNI</div><asp:Literal ID="litDni" runat="server" Mode="Encode" /></div>
                <div><div class="lbl-r">Fecha de emision</div><asp:Literal ID="litEmision" runat="server" Mode="Encode" /></div>
                <div><div class="lbl-r">Estado</div><asp:Literal ID="litEstado" runat="server" Mode="Encode" /></div>
                <div><div class="lbl-r">Fecha de uso</div><asp:Literal ID="litUso" runat="server" Mode="Encode" /></div>
                <div><div class="lbl-r">Entrega</div><asp:Literal ID="litEntrega" runat="server" Mode="Encode" /></div>
            </div>

            <table>
                <thead><tr><th>Descripcion</th><th class="num">Cant.</th><th class="num">Horas</th><th class="num">P. hora</th><th class="num">Importe</th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptDetalle" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%#: Eval("Equipo") %></td>
                                <td class="num"><%#: Eval("Cantidad") %></td>
                                <td class="num"><%#: Fmt.Num(Eval("Horas")) %></td>
                                <td class="num"><%#: Fmt.Soles(Eval("PrecioHora")) %></td>
                                <td class="num"><%#: Fmt.Soles(Eval("Subtotal")) %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:PlaceHolder ID="phDelivery" runat="server" Visible="false">
                        <tr><td>Servicio de delivery</td><td class="num">1</td><td class="num">-</td><td class="num"></td><td class="num"><asp:Literal ID="litDelivery" runat="server" Mode="Encode" /></td></tr>
                    </asp:PlaceHolder>
                </tbody>
            </table>

            <div class="r-totals">
                <div><span>Op. gravada</span><span><asp:Literal ID="litBase" runat="server" Mode="Encode" /></span></div>
                <div><span><asp:Literal ID="litIgvTexto" runat="server" Mode="Encode" /></span><span><asp:Literal ID="litIgv" runat="server" Mode="Encode" /></span></div>
                <div class="t"><span>Importe total</span><span><asp:Literal ID="litTotal" runat="server" Mode="Encode" /></span></div>
                <div><span>Pagado</span><span><asp:Literal ID="litPagado" runat="server" Mode="Encode" /></span></div>
                <div><span>Saldo</span><span><asp:Literal ID="litSaldo" runat="server" Mode="Encode" /></span></div>
            </div>

            <h3 style="font-size: 15px; margin-top: 22px">Pagos registrados</h3>
            <table>
                <thead><tr><th>Fecha</th><th>Tipo</th><th>Metodo</th><th class="num">Monto</th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptPagos" runat="server">
                        <ItemTemplate>
                            <tr><td><%#: Fmt.FechaHora(Eval("FechaPago")) %></td><td><%#: Eval("TipoPago") %></td><td><%#: Eval("MetodoPago") %></td><td class="num"><%#: Fmt.Soles(Eval("Monto")) %></td></tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
            <asp:PlaceHolder ID="phSinPagos" runat="server" Visible="false"><p style="color: #6a6f78">Sin pagos registrados.</p></asp:PlaceHolder>
            <p style="color: #6a6f78; font-size: 12px; margin-top: 24px; text-align: center">Gracias por jugar con MasterGame. Precios en soles con IGV incluido.</p>
        </div>
    </asp:PlaceHolder>
</asp:Content>
