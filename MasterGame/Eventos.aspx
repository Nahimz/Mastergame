<%@ Page Title="MasterGame | Eventos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Eventos.aspx.cs" Inherits="MasterGame.Eventos" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-trophy"></i> Comunidad</div>
            <h1>Torneos, noches gamer y talleres</h1>
            <p>Separa tus entradas en linea. Maximo 10 entradas por persona.</p>
        </div>
    </div>

    <div class="grid grid-2">
        <asp:Repeater ID="rptEventos" runat="server" OnItemCommand="rptEventos_ItemCommand">
            <ItemTemplate>
                <div class="event">
                    <div class="event-date"><b><%#: Fmt.Dia(Eval("FechaEvento")) %></b><span><%#: Fmt.Mes(Eval("FechaEvento")) %></span></div>
                    <div class="event-body">
                        <span class="tag tag-red"><%#: Eval("Tipo") %></span>
                        <h3 style="margin-top: 8px"><%#: Eval("Nombre") %></h3>
                        <p class="muted" style="font-size: 14px; margin: 0"><%#: Eval("Descripcion") %></p>
                        <div class="event-info">
                            <span><i class="bi bi-calendar3"></i><%#: Fmt.FechaLarga(Eval("FechaEvento")) %></span>
                            <span><i class="bi bi-clock"></i><%#: Fmt.Hora(Eval("HoraInicio")) %></span>
                            <span><i class="bi bi-geo-alt"></i><%#: Eval("Lugar") %></span>
                        </div>
                        <div class="d-flex justify-content-between hint" style="margin-bottom: 6px">
                            <span><%#: Eval("Inscritos") %> / <%#: Eval("Cupo") %> inscritos</span>
                            <span class="strong"><%#: Convert.ToDecimal(Eval("PrecioEntrada")) == 0 ? "Entrada libre" : Fmt.Soles(Eval("PrecioEntrada")) + " c/u" %></span>
                        </div>
                        <div class="bar"><span style="width: <%#: Porcentaje(Eval("Inscritos"), Eval("Cupo")) %>%"></span></div>
                        <div class="d-flex gap-2 align-items-center" style="margin-top: 14px">
                            <asp:PlaceHolder runat="server" Visible='<%# Convert.ToInt32(Eval("CuposDisponibles")) > 0 %>'>
                                <asp:TextBox ID="txtEntradas" runat="server" TextMode="Number" Text="1" min="1" max="10" CssClass="inp inp-sm" Width="80" />
                                <asp:LinkButton runat="server" CssClass="btn-sm-mg primary" CommandName="Inscribir" CommandArgument='<%# Eval("IdEvento") %>'><i class="bi bi-ticket-perforated"></i> Separar entradas</asp:LinkButton>
                            </asp:PlaceHolder>
                            <asp:PlaceHolder runat="server" Visible='<%# Convert.ToInt32(Eval("CuposDisponibles")) <= 0 %>'>
                                <span class="tag tag-muted">Agotado</span>
                            </asp:PlaceHolder>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <asp:PlaceHolder ID="phVacio" runat="server" Visible="false">
        <div class="panel empty"><i class="bi bi-calendar-x"></i>No hay eventos programados por ahora.</div>
    </asp:PlaceHolder>
</asp:Content>
