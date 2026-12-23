<%@ Page Title="MasterGame | Crear cuenta" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="MasterGame.Registro" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth">
        <div class="auth-side">
            <div class="big"><i class="bi bi-person-badge"></i></div>
            <h2>Unete a MasterGame.</h2>
            <p>Crea tu cuenta gratis y reserva consolas, realidad virtual y karaoke por horas, en el local o a domicilio.</p>
        </div>
        <div class="auth-form">
            <asp:Panel runat="server" CssClass="box" DefaultButton="btnRegistrar">
                <div class="eyebrow">Cuenta nueva</div>
                <h1 style="font-size: 28px; margin-bottom: 22px">Crea tu cuenta</h1>

                <div class="field">
                    <label>Nombre completo</label>
                    <asp:TextBox ID="txtNombre" runat="server" MaxLength="120" autocomplete="name" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre" ErrorMessage="Ingresa tu nombre." CssClass="val" Display="Dynamic" />
                </div>
                <div class="row-fields">
                    <div class="field">
                        <label>Usuario</label>
                        <asp:TextBox ID="txtUsuario" runat="server" MaxLength="30" autocomplete="username" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsuario" ErrorMessage="Elige un usuario." CssClass="val" Display="Dynamic" />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtUsuario" ValidationExpression="^[A-Za-z0-9_.]{3,30}$" ErrorMessage="3 a 30 letras, numeros, punto o guion bajo." CssClass="val" Display="Dynamic" />
                    </div>
                    <div class="field">
                        <label>DNI <span class="hint">(opcional)</span></label>
                        <asp:TextBox ID="txtDni" runat="server" MaxLength="12" />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtDni" ValidationExpression="^[0-9]{8,12}$" ErrorMessage="DNI no valido." CssClass="val" Display="Dynamic" />
                    </div>
                </div>
                <div class="row-fields">
                    <div class="field">
                        <label>Correo</label>
                        <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="120" autocomplete="email" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCorreo" ErrorMessage="Ingresa tu correo." CssClass="val" Display="Dynamic" />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCorreo" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Correo no valido." CssClass="val" Display="Dynamic" />
                    </div>
                    <div class="field">
                        <label>Celular <span class="hint">(opcional)</span></label>
                        <asp:TextBox ID="txtTelefono" runat="server" MaxLength="20" autocomplete="tel" />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtTelefono" ValidationExpression="^[0-9 +]{6,20}$" ErrorMessage="Telefono no valido." CssClass="val" Display="Dynamic" />
                    </div>
                </div>
                <div class="row-fields">
                    <div class="field">
                        <label>Contrasena</label>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Crea una contrasena." CssClass="val" Display="Dynamic" />
                    </div>
                    <div class="field">
                        <label>Repetir contrasena</label>
                        <asp:TextBox ID="txtPassword2" runat="server" TextMode="Password" MaxLength="100" autocomplete="new-password" />
                        <asp:CompareValidator runat="server" ControlToValidate="txtPassword2" ControlToCompare="txtPassword" ErrorMessage="Las contrasenas no coinciden." CssClass="val" Display="Dynamic" />
                    </div>
                </div>
                <p class="hint" style="margin-top: -4px">Minimo 8 caracteres, con letras y numeros.</p>
                <asp:Button ID="btnRegistrar" runat="server" Text="Crear cuenta" CssClass="btn-mg btn-block" OnClick="btnRegistrar_Click" />
                <p class="hint" style="margin-top: 18px; text-align: center">
                    Ya tienes cuenta? <a href="Login.aspx">Ingresa aqui</a>
                </p>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
