<%@ Page Title="MasterGame | Catalogo" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Catalogo.aspx.cs" Inherits="MasterGame.Catalogo" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-grid"></i> Catalogo</div>
            <h1>Equipos para alquilar</h1>
            <p>Precios por hora. La disponibilidad se confirma al elegir fecha y horario.</p>
        </div>
        <asp:Panel runat="server" DefaultButton="btnBuscar" CssClass="d-flex gap-2">
            <asp:TextBox ID="txtBuscar" runat="server" CssClass="inp" placeholder="Buscar equipo..." MaxLength="60" />
            <asp:LinkButton ID="btnBuscar" runat="server" CssClass="btn-ghost" OnClick="btnBuscar_Click"><i class="bi bi-search"></i></asp:LinkButton>
        </asp:Panel>
    </div>

    <div class="chips" style="margin-bottom: 24px">
        <a class="chip <%: IdCategoria == 0 ? "on" : "" %>" href="Catalogo.aspx">Todos</a>
        <asp:Repeater ID="rptCategorias" runat="server">
            <ItemTemplate>
                <a class="chip <%# (int)Eval("IdCategoria") == IdCategoria ? "on" : "" %>" href="Catalogo.aspx?cat=<%#: Eval("IdCategoria") %>">
                    <i class="bi <%#: Eval("Icono") %>"></i><%#: Eval("Nombre") %>
                </a>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <div class="grid grid-auto">
        <asp:Repeater ID="rptEquipos" runat="server">
            <ItemTemplate>
                <div class="item-card">
                    <div class="item-top">
                        <span class="item-icon"><i class="bi <%#: Eval("Icono") %>"></i></span>
                        <span class="<%#: Fmt.ClaseEstado(Eval("Estado")) %>"><%#: Eval("Estado") %></span>
                    </div>
                    <div>
                        <div class="hint"><%#: Eval("Categoria") %></div>
                        <h3><%#: Eval("Nombre") %></h3>
                    </div>
                    <p class="desc"><%#: Eval("Descripcion") %></p>
                    <div class="hint"><i class="bi bi-box-seam"></i> <%#: Eval("Stock") %> en inventario &middot; <%#: Eval("StockDisponibleHoy") %> libres hoy</div>
                    <div class="item-meta">
                        <span class="price"><%#: Fmt.Soles(Eval("PrecioHora")) %> <small>/ hora</small></span>
                        <a class="btn-sm-mg primary <%# (string)Eval("Estado") == "Disponible" ? "" : "d-none" %>" href="Cliente/Reservar.aspx?equipo=<%#: Eval("IdEquipo") %>"><i class="bi bi-calendar-plus"></i> Reservar</a>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <asp:PlaceHolder ID="phVacio" runat="server" Visible="false">
        <div class="panel empty"><i class="bi bi-search"></i>No encontramos equipos con ese filtro.</div>
    </asp:PlaceHolder>
</asp:Content>
