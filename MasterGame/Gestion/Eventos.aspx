<%@ Page Title="MasterGame | Gestion de eventos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Eventos.aspx.cs" Inherits="MasterGame.Gestion.Eventos" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-calendar-event"></i> Gestion</div>
            <h1>Eventos</h1>
            <p>Programa torneos y actividades, controla los cupos y revisa a los inscritos.</p>
        </div>
    </div>

    <div class="split" style="grid-template-columns: minmax(0, 1fr) 380px">
        <div>
            <div class="table-wrap">
                <table class="tbl">
                    <thead><tr><th>Evento</th><th>Fecha</th><th class="num">Precio</th><th>Cupos</th><th>Estado</th><th></th></tr></thead>
                    <tbody>
                        <asp:Repeater ID="rptEventos" runat="server" OnItemCommand="rptEventos_ItemCommand">
                            <ItemTemplate>
                                <tr>
                                    <td><span class="strong"><%#: Eval("Nombre") %></span><br /><span class="hint"><%#: Eval("Tipo") %> &middot; <%#: Eval("Lugar") %></span></td>
                                    <td style="white-space: nowrap"><%#: Fmt.Fecha(Eval("FechaEvento")) %><br /><span class="hint"><%#: Fmt.Hora(Eval("HoraInicio")) %></span></td>
                                    <td class="num"><%#: Fmt.Soles(Eval("PrecioEntrada")) %></td>
                                    <td style="min-width: 120px"><span class="hint"><%#: Eval("Inscritos") %> / <%#: Eval("Cupo") %></span>
                                        <div class="bar"><span style="width: <%#: Math.Min(100, Convert.ToInt32(Eval("Inscritos")) * 100 / Math.Max(1, Convert.ToInt32(Eval("Cupo")))) %>%"></span></div></td>
                                    <td><span class="<%# (bool)Eval("Activo") ? "tag tag-green" : "tag tag-muted" %>"><%# (bool)Eval("Activo") ? "Publicado" : "Oculto" %></span>
                                        <%# Convert.ToDateTime(Eval("FechaEvento")) < DateTime.Today ? "<span class=\"tag tag-muted\">Pasado</span>" : "" %></td>
                                    <td><div class="acts">
                                        <asp:LinkButton runat="server" CssClass="btn-sm-mg" CommandName="Editar" CommandArgument='<%# Eval("IdEvento") %>'><i class="bi bi-pencil"></i></asp:LinkButton>
                                        <asp:LinkButton runat="server" CssClass="btn-sm-mg" CommandName="Inscritos" CommandArgument='<%# Eval("IdEvento") %>'><i class="bi bi-people"></i> Inscritos</asp:LinkButton>
                                    </div></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <asp:PlaceHolder ID="phInscritos" runat="server" Visible="false">
                <div class="panel" style="margin-top: 22px">
                    <div class="panel-title"><h2><i class="bi bi-people"></i> Inscritos: <asp:Literal ID="litEventoInscritos" runat="server" Mode="Encode" /></h2></div>
                    <div class="table-wrap">
                        <table class="tbl">
                            <thead><tr><th>Participante</th><th>Contacto</th><th class="num">Entradas</th><th class="num">Total</th><th>Fecha</th><th>Estado</th><th></th></tr></thead>
                            <tbody>
                                <asp:Repeater ID="rptInscritos" runat="server" OnItemCommand="rptInscritos_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td class="strong"><%#: Eval("NombreCompleto") %></td>
                                            <td class="hint"><%#: Eval("Correo") %><br /><%#: Eval("Telefono") %></td>
                                            <td class="num"><%#: Eval("Entradas") %></td>
                                            <td class="num"><%#: Fmt.Soles(Eval("Total")) %></td>
                                            <td><%#: Fmt.FechaHora(Eval("FechaInscripcion")) %></td>
                                            <td><span class="<%# (string)Eval("Estado") == "Confirmada" ? "tag tag-green" : "tag tag-muted" %>"><%#: Eval("Estado") %></span></td>
                                            <td><asp:LinkButton runat="server" CssClass="btn-sm-mg danger" CommandName="Cancelar" CommandArgument='<%# Eval("IdInscripcion") %>'
                                                Visible='<%# (string)Eval("Estado") == "Confirmada" %>' data-confirm="Cancelar esta inscripcion?">Cancelar</asp:LinkButton></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:PlaceHolder ID="phSinInscritos" runat="server" Visible="false"><div class="empty">Aun no hay inscritos.</div></asp:PlaceHolder>
                    </div>
                </div>
            </asp:PlaceHolder>
        </div>

        <asp:Panel runat="server" CssClass="panel summary" DefaultButton="btnGuardar">
            <div class="panel-title">
                <h3><i class="bi bi-plus-square"></i> <asp:Literal ID="litTitulo" runat="server" Text="Nuevo evento" /></h3>
                <asp:LinkButton ID="btnNuevo" runat="server" CssClass="btn-sm-mg" OnClick="btnNuevo_Click" CausesValidation="false" Visible="false">Nuevo</asp:LinkButton>
            </div>
            <asp:HiddenField ID="hfId" runat="server" />
            <div class="field"><label>Nombre</label>
                <asp:TextBox ID="txtNombre" runat="server" MaxLength="120" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre" ValidationGroup="ev" ErrorMessage="Ingresa el nombre." CssClass="val" Display="Dynamic" />
            </div>
            <div class="row-fields">
                <div class="field"><label>Tipo</label>
                    <asp:DropDownList ID="ddlTipo" runat="server">
                        <asp:ListItem>Torneo</asp:ListItem>
                        <asp:ListItem>Noche Gamer</asp:ListItem>
                        <asp:ListItem>Fiesta</asp:ListItem>
                        <asp:ListItem>Taller</asp:ListItem>
                        <asp:ListItem>Lanzamiento</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="field"><label>Lugar</label><asp:TextBox ID="txtLugar" runat="server" MaxLength="120" Text="Local MasterGame" /></div>
            </div>
            <div class="field"><label>Descripcion</label><asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" /></div>
            <div class="row-fields">
                <div class="field"><label>Fecha</label>
                    <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFecha" ValidationGroup="ev" ErrorMessage="Requerida." CssClass="val" Display="Dynamic" />
                </div>
                <div class="field"><label>Hora</label>
                    <asp:TextBox ID="txtHora" runat="server" TextMode="Time" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtHora" ValidationGroup="ev" ErrorMessage="Requerida." CssClass="val" Display="Dynamic" />
                </div>
            </div>
            <div class="row-fields">
                <div class="field"><label>Cupo</label><asp:TextBox ID="txtCupo" runat="server" TextMode="Number" min="1" /></div>
                <div class="field"><label>Precio entrada (S/)</label><asp:TextBox ID="txtPrecio" runat="server" Text="0.00" /></div>
            </div>
            <div class="field"><asp:CheckBox ID="chkActivo" runat="server" Checked="true" Text="&nbsp;Publicado (visible para los clientes)" /></div>
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar evento" CssClass="btn-mg btn-block" ValidationGroup="ev" OnClick="btnGuardar_Click" />
        </asp:Panel>
    </div>
</asp:Content>
