<%@ Page Title="MasterGame | Usuarios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="MasterGame.Gestion.Usuarios" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <div>
            <div class="eyebrow"><i class="bi bi-people"></i> Administracion</div>
            <h1>Usuarios y permisos</h1>
            <p>El administrador tiene acceso total. A cada trabajador le das solo las paginas que necesita.</p>
        </div>
        <div class="d-flex gap-2">
            <asp:DropDownList ID="ddlFiltroRol" runat="server" CssClass="inp" AutoPostBack="true" OnSelectedIndexChanged="ddlFiltroRol_SelectedIndexChanged" style="width: auto">
                <asp:ListItem Value="">Todos los roles</asp:ListItem>
                <asp:ListItem>Cliente</asp:ListItem>
                <asp:ListItem>Trabajador</asp:ListItem>
                <asp:ListItem>Administrador</asp:ListItem>
            </asp:DropDownList>
        </div>
    </div>

    <div class="split" style="grid-template-columns: minmax(0, 1fr) 380px">
        <div class="table-wrap">
            <table class="tbl">
                <thead><tr><th>Usuario</th><th>Contacto</th><th>Rol</th><th>Permisos</th><th>Estado</th><th></th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptUsuarios" runat="server" OnItemCommand="rptUsuarios_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><span class="strong"><%#: Eval("NombreCompleto") %></span><br /><span class="hint">@<%#: Eval("NombreUsuario") %> &middot; desde <%#: Fmt.Fecha(Eval("FechaRegistro")) %></span></td>
                                <td class="hint"><%#: Eval("Correo") %><br /><%#: Eval("Telefono") %></td>
                                <td><span class="<%# (string)Eval("Rol") == "Administrador" ? "tag tag-red" : (string)Eval("Rol") == "Trabajador" ? "tag tag-blue" : "tag" %>"><%#: Eval("Rol") %></span></td>
                                <td class="hint" style="max-width: 220px"><%#: (string)Eval("Rol") == "Administrador" ? "Todos" : Eval("Permisos") == DBNull.Value ? "-" : Eval("Permisos") %></td>
                                <td><span class="<%# (bool)Eval("Activo") ? "tag tag-green" : "tag tag-muted" %>"><%# (bool)Eval("Activo") ? "Activo" : "Inactivo" %></span></td>
                                <td><asp:LinkButton runat="server" CssClass="btn-sm-mg" CommandName="Editar" CommandArgument='<%# Eval("IdUsuario") %>'><i class="bi bi-pencil"></i> Editar</asp:LinkButton></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <div>
            <asp:Panel ID="pnlEditar" runat="server" CssClass="panel" Visible="false" DefaultButton="btnGuardar">
                <div class="panel-title">
                    <h3><i class="bi bi-person-gear"></i> <asp:Literal ID="litEditando" runat="server" Mode="Encode" /></h3>
                    <asp:LinkButton ID="btnCerrar" runat="server" CssClass="btn-sm-mg" OnClick="btnCerrar_Click" CausesValidation="false"><i class="bi bi-x"></i></asp:LinkButton>
                </div>
                <asp:HiddenField ID="hfId" runat="server" />
                <div class="row-fields">
                    <div class="field"><label>Rol</label>
                        <asp:DropDownList ID="ddlRol" runat="server">
                            <asp:ListItem>Cliente</asp:ListItem>
                            <asp:ListItem>Trabajador</asp:ListItem>
                            <asp:ListItem>Administrador</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="field"><label>Estado</label><asp:CheckBox ID="chkActivo" runat="server" Text="&nbsp;Cuenta activa" /></div>
                </div>
                <div class="field">
                    <label>Permisos por pagina <span class="hint">(solo para trabajadores)</span></label>
                    <asp:CheckBoxList ID="cblPermisos" runat="server" CssClass="check-list" RepeatLayout="UnorderedList" DataTextField="Nombre" DataValueField="Codigo" />
                </div>
                <div class="field">
                    <label>Nueva contrasena <span class="hint">(opcional)</span></label>
                    <asp:TextBox ID="txtNuevaPass" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
                </div>
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar cambios" CssClass="btn-mg btn-block" OnClick="btnGuardar_Click" CausesValidation="false" />
            </asp:Panel>

            <asp:Panel runat="server" CssClass="panel" DefaultButton="btnCrear">
                <div class="panel-title"><h3><i class="bi bi-person-plus"></i> Nuevo usuario del personal</h3></div>
                <div class="field"><label>Nombre completo</label>
                    <asp:TextBox ID="txtNombre" runat="server" MaxLength="120" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre" ValidationGroup="nu" ErrorMessage="Requerido." CssClass="val" Display="Dynamic" />
                </div>
                <div class="row-fields">
                    <div class="field"><label>Usuario</label>
                        <asp:TextBox ID="txtUsuario" runat="server" MaxLength="30" />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtUsuario" ValidationGroup="nu" ValidationExpression="^[A-Za-z0-9_.]{3,30}$" ErrorMessage="3 a 30 caracteres." CssClass="val" Display="Dynamic" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsuario" ValidationGroup="nu" ErrorMessage="Requerido." CssClass="val" Display="Dynamic" />
                    </div>
                    <div class="field"><label>Rol</label>
                        <asp:DropDownList ID="ddlRolNuevo" runat="server">
                            <asp:ListItem>Trabajador</asp:ListItem>
                            <asp:ListItem>Administrador</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="field"><label>Correo</label>
                    <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="120" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCorreo" ValidationGroup="nu" ErrorMessage="Requerido." CssClass="val" Display="Dynamic" />
                </div>
                <div class="row-fields">
                    <div class="field"><label>DNI</label><asp:TextBox ID="txtDni" runat="server" MaxLength="12" /></div>
                    <div class="field"><label>Celular</label><asp:TextBox ID="txtTelefono" runat="server" MaxLength="20" /></div>
                </div>
                <div class="field"><label>Contrasena inicial</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ValidationGroup="nu" ErrorMessage="Requerida." CssClass="val" Display="Dynamic" />
                </div>
                <asp:Button ID="btnCrear" runat="server" Text="Crear usuario" CssClass="btn-ghost btn-block" ValidationGroup="nu" OnClick="btnCrear_Click" />
            </asp:Panel>
        </div>
    </div>
</asp:Content>
