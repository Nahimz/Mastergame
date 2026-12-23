<%@ Page Title="MasterGame | Nueva reserva" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reservar.aspx.cs" Inherits="MasterGame.Cliente.Reservar" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-calendar-plus"></i> Nueva reserva</div>
            <h1>Arma tu sesion de juego</h1>
            <p>Elige fecha y horario: te mostramos cuantas unidades quedan libres de cada equipo.</p>
        </div>
    </div>

    <div class="split" data-reserva="1" data-delivery="<%: Fmt.CostoDelivery.ToString(System.Globalization.CultureInfo.InvariantCulture) %>">
        <div>
            <div class="panel">
                <div class="panel-title"><h2><i class="bi bi-clock-history"></i> 1. Fecha y horario</h2></div>
                <div class="row-fields-3">
                    <div class="field">
                        <label>Fecha</label>
                        <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" AutoPostBack="true" OnTextChanged="Horario_Changed" />
                    </div>
                    <div class="field">
                        <label>Hora de inicio</label>
                        <asp:DropDownList ID="ddlHora" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Horario_Changed" />
                    </div>
                    <div class="field">
                        <label>Duracion</label>
                        <asp:DropDownList ID="ddlHoras" runat="server" data-horas="1" AutoPostBack="true" OnSelectedIndexChanged="Horario_Changed" />
                    </div>
                </div>
                <p class="hint" style="margin: 0"><i class="bi bi-info-circle"></i> Atendemos de 10:00 a 23:00. La reserva debe terminar el mismo dia.</p>
            </div>

            <div class="panel">
                <div class="panel-title">
                    <h2><i class="bi bi-controller"></i> 2. Equipos</h2>
                    <span class="hint">Disponibilidad para <asp:Literal ID="litHorario" runat="server" Mode="Encode" /></span>
                </div>
                <asp:Repeater ID="rptItems" runat="server" OnItemDataBound="rptItems_ItemDataBound">
                    <ItemTemplate>
                        <div class="pick-row" data-item="1" data-precio="<%#: Convert.ToDecimal(Eval("PrecioHora")).ToString(System.Globalization.CultureInfo.InvariantCulture) %>" data-nombre="<%#: Eval("Nombre") %>">
                            <span class="item-icon"><i class="bi <%#: Eval("Icono") %>"></i></span>
                            <div>
                                <h4><%#: Eval("Nombre") %></h4>
                                <span class="hint"><%#: Eval("Categoria") %> &middot; <%#: Fmt.Soles(Eval("PrecioHora")) %> / hora</span>
                            </div>
                            <span class="<%# Convert.ToInt32(Eval("Libres")) > 0 ? "tag tag-green" : "tag tag-muted" %>"><%#: Math.Max(0, Convert.ToInt32(Eval("Libres"))) %> libres</span>
                            <div>
                                <asp:HiddenField ID="hfId" runat="server" Value='<%# Eval("IdEquipo") %>' />
                                <asp:TextBox ID="txtCant" runat="server" TextMode="Number" min="0" max="10" Text="0" CssClass="inp inp-sm" />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="panel">
                <div class="panel-title"><h2><i class="bi bi-geo-alt"></i> 3. Entrega</h2></div>
                <div class="field">
                    <label>Local que atiende tu reserva</label>
                    <asp:DropDownList ID="ddlLocal" runat="server" DataTextField="Texto" DataValueField="IdLocal" />
                </div>
                <div class="field" data-modo="1">
                    <label>Modalidad</label>
                    <asp:RadioButtonList ID="rblModalidad" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="d-flex gap-4">
                        <asp:ListItem Value="Local" Selected="True">&nbsp;Juego en el local</asp:ListItem>
                        <asp:ListItem Value="Domicilio">&nbsp;Delivery a domicilio</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <div class="field" id="bloqueDireccion">
                    <label>Direccion de entrega</label>
                    <asp:TextBox ID="txtDireccion" runat="server" MaxLength="160" placeholder="Calle, numero, distrito y referencia" />
                </div>
                <div class="field">
                    <label>Observaciones <span class="hint">(opcional)</span></label>
                    <asp:TextBox ID="txtObs" runat="server" TextMode="MultiLine" Rows="2" MaxLength="300" />
                </div>
            </div>
        </div>

        <div class="panel summary">
            <div class="panel-title"><h3><i class="bi bi-bag-check"></i> Resumen</h3></div>
            <div class="line"><span>Equipos</span><span id="rsEquipos" class="text-end" style="max-width: 200px">-</span></div>
            <div class="line"><span>Duracion</span><span id="rsHoras">-</span></div>
            <div class="line"><span>Alquiler</span><span id="rsSub">S/ 0.00</span></div>
            <div class="line"><span>Delivery</span><span id="rsDel">S/ 0.00</span></div>
            <div class="line total"><span>Total</span><span id="rsTotal">S/ 0.00</span></div>
            <p class="hint" style="margin: 10px 0 16px">Precios con IGV incluido. Puedes pagar un adelanto ahora y el resto despues.</p>
            <asp:Button ID="btnReservar" runat="server" Text="Confirmar reserva" CssClass="btn-mg btn-block" OnClick="btnReservar_Click" />
        </div>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="Scripts" runat="server">
    <script>mgResumen();</script>
</asp:Content>
