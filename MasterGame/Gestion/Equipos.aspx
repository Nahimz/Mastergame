<%@ Page Title="MasterGame | Equipos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="MasterGame.Gestion.Equipos" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-joystick"></i> Gestion</div>
            <h1>Inventario de equipos</h1>
            <p>Los equipos en <b>Mantenimiento</b> o <b>Baja</b> no se pueden reservar.</p>
        </div>
    </div>

    <div class="split" style="grid-template-columns: minmax(0, 1fr) 360px">
        <div>
            <div class="table-wrap">
                <table class="tbl">
                    <thead><tr><th>Equipo</th><th>Categoria</th><th class="num">Precio / h</th><th class="num">Stock</th><th>Estado</th><th></th></tr></thead>
                    <tbody>
                        <asp:Repeater ID="rptEquipos" runat="server" OnItemCommand="rptEquipos_ItemCommand">
                            <ItemTemplate>
                                <tr>
                                    <td><span class="strong"><%#: Eval("Nombre") %></span><br /><span class="hint"><%#: Eval("Descripcion") %></span></td>
                                    <td><i class="bi <%#: Eval("Icono") %> text-red"></i> <%#: Eval("Categoria") %></td>
                                    <td class="num"><%#: Fmt.Soles(Eval("PrecioHora")) %></td>
                                    <td class="num"><%#: Eval("Stock") %></td>
                                    <td><span class="<%#: Fmt.ClaseEstado(Eval("Estado")) %>"><%#: Eval("Estado") %></span></td>
                                    <td><asp:LinkButton runat="server" CssClass="btn-sm-mg" CommandName="Editar" CommandArgument='<%# Eval("IdEquipo") %>'><i class="bi bi-pencil"></i> Editar</asp:LinkButton></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <div class="panel" style="margin-top: 22px">
                <div class="panel-title"><h2><i class="bi bi-tags"></i> Categorias</h2></div>
                <div class="table-wrap">
                    <table class="tbl">
                        <thead><tr><th>Icono</th><th>Nombre</th><th>Descripcion</th><th class="num">Equipos</th><th></th></tr></thead>
                        <tbody>
                            <asp:Repeater ID="rptCategorias" runat="server" OnItemCommand="rptCategorias_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td><span class="item-icon" style="width: 36px; height: 36px; font-size: 17px"><i class="bi <%#: Eval("Icono") %>"></i></span></td>
                                        <td class="strong"><%#: Eval("Nombre") %></td>
                                        <td class="hint"><%#: Eval("Descripcion") %></td>
                                        <td class="num"><%#: Eval("Equipos") %></td>
                                        <td><asp:LinkButton runat="server" CssClass="btn-sm-mg" CommandName="Editar" CommandArgument='<%# Eval("IdCategoria") %>'><i class="bi bi-pencil"></i></asp:LinkButton></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <div>
            <asp:Panel runat="server" CssClass="panel" DefaultButton="btnGuardarEquipo">
                <div class="panel-title">
                    <h3><i class="bi bi-plus-square"></i> <asp:Literal ID="litTituloEquipo" runat="server" Text="Nuevo equipo" /></h3>
                    <asp:LinkButton ID="btnNuevoEquipo" runat="server" CssClass="btn-sm-mg" OnClick="btnNuevoEquipo_Click" CausesValidation="false" Visible="false">Nuevo</asp:LinkButton>
                </div>
                <asp:HiddenField ID="hfIdEquipo" runat="server" />
                <div class="field"><label>Nombre</label>
                    <asp:TextBox ID="txtNombre" runat="server" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre" ValidationGroup="eq" ErrorMessage="Ingresa el nombre." CssClass="val" Display="Dynamic" />
                </div>
                <div class="field"><label>Categoria</label><asp:DropDownList ID="ddlCategoria" runat="server" DataTextField="Nombre" DataValueField="IdCategoria" /></div>
                <div class="field"><label>Descripcion</label><asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="2" MaxLength="300" /></div>
                <div class="row-fields">
                    <div class="field"><label>Precio por hora (S/)</label>
                        <asp:TextBox ID="txtPrecio" runat="server" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPrecio" ValidationGroup="eq" ErrorMessage="Requerido." CssClass="val" Display="Dynamic" />
                    </div>
                    <div class="field"><label>Stock</label>
                        <asp:TextBox ID="txtStock" runat="server" TextMode="Number" min="0" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtStock" ValidationGroup="eq" ErrorMessage="Requerido." CssClass="val" Display="Dynamic" />
                    </div>
                </div>
                <div class="field"><label>Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server">
                        <asp:ListItem>Disponible</asp:ListItem>
                        <asp:ListItem>Mantenimiento</asp:ListItem>
                        <asp:ListItem>Baja</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <asp:Button ID="btnGuardarEquipo" runat="server" Text="Guardar equipo" CssClass="btn-mg btn-block" ValidationGroup="eq" OnClick="btnGuardarEquipo_Click" />
            </asp:Panel>

            <asp:Panel runat="server" CssClass="panel" DefaultButton="btnGuardarCategoria">
                <div class="panel-title">
                    <h3><i class="bi bi-tag"></i> <asp:Literal ID="litTituloCategoria" runat="server" Text="Nueva categoria" /></h3>
                    <asp:LinkButton ID="btnNuevaCategoria" runat="server" CssClass="btn-sm-mg" OnClick="btnNuevaCategoria_Click" CausesValidation="false" Visible="false">Nueva</asp:LinkButton>
                </div>
                <asp:HiddenField ID="hfIdCategoria" runat="server" />
                <div class="field"><label>Nombre</label>
                    <asp:TextBox ID="txtCatNombre" runat="server" MaxLength="60" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCatNombre" ValidationGroup="cat" ErrorMessage="Ingresa el nombre." CssClass="val" Display="Dynamic" />
                </div>
                <div class="field"><label>Descripcion</label><asp:TextBox ID="txtCatDescripcion" runat="server" MaxLength="200" /></div>
                <div class="field"><label>Icono</label>
                    <asp:DropDownList ID="ddlIcono" runat="server">
                        <asp:ListItem Value="bi-controller">Control</asp:ListItem>
                        <asp:ListItem Value="bi-headset-vr">Realidad virtual</asp:ListItem>
                        <asp:ListItem Value="bi-mic-fill">Microfono</asp:ListItem>
                        <asp:ListItem Value="bi-dice-5-fill">Dado</asp:ListItem>
                        <asp:ListItem Value="bi-tv-fill">Pantalla</asp:ListItem>
                        <asp:ListItem Value="bi-joystick">Joystick</asp:ListItem>
                        <asp:ListItem Value="bi-speaker-fill">Parlante</asp:ListItem>
                        <asp:ListItem Value="bi-pc-display">PC</asp:ListItem>
                        <asp:ListItem Value="bi-camera-video-fill">Camara</asp:ListItem>
                        <asp:ListItem Value="bi-lightbulb-fill">Luces</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <asp:Button ID="btnGuardarCategoria" runat="server" Text="Guardar categoria" CssClass="btn-ghost btn-block" ValidationGroup="cat" OnClick="btnGuardarCategoria_Click" />
            </asp:Panel>
        </div>
    </div>
</asp:Content>
