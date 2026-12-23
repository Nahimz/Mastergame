<%@ Page Title="MasterGame | Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MasterGame._Default" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero">
        <div>
            <div class="eyebrow"><i class="bi bi-lightning-charge-fill"></i> Alquiler de consolas y eventos gamer</div>
            <h1>Tu sala gamer, <em>por horas</em>, donde la necesites.</h1>
            <p class="lead">PlayStation, Xbox, realidad virtual, karaoke y arcade. Elige tus equipos, separa tu horario y juega en nuestro local o recibelo en tu casa.</p>
            <div class="hero-actions">
                <asp:HyperLink ID="lnkAccion" runat="server" NavigateUrl="~/Registro.aspx" CssClass="btn-mg"><i class="bi bi-person-plus"></i> Crear cuenta gratis</asp:HyperLink>
                <a href="Catalogo.aspx" class="btn-ghost"><i class="bi bi-grid"></i> Ver catalogo</a>
            </div>
        </div>
        <div class="hero-art" aria-hidden="true">
            <div class="hero-tile"><i class="bi bi-headset-vr"></i></div>
            <div class="hero-tile"><i class="bi bi-mic-fill"></i></div>
            <div class="hero-tile"><i class="bi bi-dice-5-fill"></i></div>
            <div class="hero-tile"><i class="bi bi-tv-fill"></i></div>
            <div class="hero-tile hot"><i class="bi bi-controller"></i></div>
            <div class="hero-tile"><i class="bi bi-joystick"></i></div>
            <div class="hero-tile"><i class="bi bi-trophy-fill"></i></div>
            <div class="hero-tile"><i class="bi bi-truck"></i></div>
            <div class="hero-tile"><i class="bi bi-people-fill"></i></div>
        </div>
    </section>

    <div class="stats-strip">
        <div><b><asp:Literal ID="litEquipos" runat="server" /></b><span>Equipos para alquilar</span></div>
        <div><b><asp:Literal ID="litCategorias" runat="server" /></b><span>Categorias</span></div>
        <div><b><asp:Literal ID="litEventos" runat="server" /></b><span>Eventos proximos</span></div>
        <div><b><asp:Literal ID="litLocales" runat="server" /></b><span>Locales en Cusco</span></div>
    </div>

    <div class="section-head">
        <div>
            <div class="eyebrow">Alquiler por hora</div>
            <h2>Equipos destacados</h2>
        </div>
        <a href="Catalogo.aspx" class="btn-sm-mg">Ver todo <i class="bi bi-arrow-right"></i></a>
    </div>
    <div class="grid grid-auto">
        <asp:Repeater ID="rptEquipos" runat="server">
            <ItemTemplate>
                <div class="item-card">
                    <div class="item-top">
                        <span class="item-icon"><i class="bi <%#: Eval("Icono") %>"></i></span>
                        <span class="tag"><%#: Eval("Categoria") %></span>
                    </div>
                    <h3><%#: Eval("Nombre") %></h3>
                    <p class="desc"><%#: Eval("Descripcion") %></p>
                    <div class="item-meta">
                        <span class="price"><%#: Fmt.Soles(Eval("PrecioHora")) %> <small>/ hora</small></span>
                        <a class="btn-sm-mg primary" href="Cliente/Reservar.aspx?equipo=<%#: Eval("IdEquipo") %>">Reservar</a>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <div class="section-head" style="margin-top: 44px">
        <div>
            <div class="eyebrow">Comunidad</div>
            <h2>Proximos eventos</h2>
        </div>
        <a href="Eventos.aspx" class="btn-sm-mg">Todos los eventos <i class="bi bi-arrow-right"></i></a>
    </div>
    <div class="grid grid-3">
        <asp:Repeater ID="rptEventos" runat="server">
            <ItemTemplate>
                <div class="event">
                    <div class="event-date"><b><%#: Fmt.Dia(Eval("FechaEvento")) %></b><span><%#: Fmt.Mes(Eval("FechaEvento")) %></span></div>
                    <div class="event-body">
                        <span class="tag tag-red"><%#: Eval("Tipo") %></span>
                        <h3 style="margin-top: 8px"><%#: Eval("Nombre") %></h3>
                        <div class="event-info">
                            <span><i class="bi bi-clock"></i><%#: Fmt.Hora(Eval("HoraInicio")) %></span>
                            <span><i class="bi bi-ticket"></i><%#: Convert.ToDecimal(Eval("PrecioEntrada")) == 0 ? "Gratis" : Fmt.Soles(Eval("PrecioEntrada")) %></span>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <asp:PlaceHolder ID="phSinEventos" runat="server" Visible="false">
        <div class="panel empty"><i class="bi bi-calendar-x"></i>Pronto anunciaremos nuevos eventos.</div>
    </asp:PlaceHolder>

    <div class="grid grid-3" style="margin-top: 44px">
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-calendar2-check"></i></span><div><b style="font-size:17px">Reserva en linea</b><span>Disponibilidad al instante por fecha y horario.</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-truck"></i></span><div><b style="font-size:17px">Local o domicilio</b><span>Juega en el local o te lo llevamos por <asp:Literal ID="litDelivery" runat="server" />.</span></div></div></div>
        <div class="panel"><div class="kpi"><span class="kpi-icon"><i class="bi bi-wallet2"></i></span><div><b style="font-size:17px">Paga como quieras</b><span>Adelanto o pago total, con boleta electronica.</span></div></div></div>
    </div>
</asp:Content>
