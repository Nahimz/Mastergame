<%@ Page Title="MasterGame | Ingresar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MasterGame.Login" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth">
        <div class="auth-side">
            <div class="big"><i class="bi bi-controller"></i></div>
            <h2>Bienvenido de vuelta, player.</h2>
            <p>Revisa tus reservas, paga tus adelantos y separa entradas para los proximos torneos.</p>
        </div>
        <div class="auth-form">
            <asp:Panel runat="server" CssClass="box" DefaultButton="btnIngresar">
                <div class="eyebrow">Iniciar sesion</div>
                <h1 style="font-size: 28px; margin-bottom: 22px">Ingresa a tu cuenta</h1>

                <div class="field">
                    <label for="<%= txtUsuario.ClientID %>">Usuario o correo</label>
                    <asp:TextBox ID="txtUsuario" runat="server" MaxLength="120" autocomplete="username" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsuario" ErrorMessage="Ingresa tu usuario o correo." CssClass="val" Display="Dynamic" />
                </div>
                <div class="field">
                    <label for="<%= txtPassword.ClientID %>">Contrasena</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="100" autocomplete="current-password" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Ingresa tu contrasena." CssClass="val" Display="Dynamic" />
                </div>
                <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn-mg btn-block" OnClick="btnIngresar_Click" style="margin-top: 6px" />
                <p class="hint" style="margin-top: 18px; text-align: center">
                    Aun no tienes cuenta? <asp:HyperLink ID="lnkRegistro" runat="server" NavigateUrl="~/Registro.aspx">Registrate gratis</asp:HyperLink>
                </p>
            </asp:Panel>
        </div>
    </div>
</asp:Content>
