using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using MasterGame.Datos;

namespace MasterGame.Gestion
{
    public partial class Usuarios : PaginaBase
    {
        protected override string[] RolesPermitidos { get { return new[] { Roles.Administrador }; } }

        private static readonly string[] RolesValidos = { Roles.Cliente, Roles.Trabajador, Roles.Administrador };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            try
            {
                cblPermisos.DataSource = Db.Tabla("SELECT Codigo, Nombre FROM dbo.Permiso ORDER BY Nombre");
                cblPermisos.DataBind();
            }
            catch (Exception ex) { MostrarError(ex); }
            Cargar();
        }

        private void Cargar()
        {
            try
            {
                rptUsuarios.DataSource = Db.Tabla(@"
                    SELECT u.IdUsuario, u.NombreUsuario, u.NombreCompleto, u.Correo, u.Telefono, u.Rol, u.Activo, u.FechaRegistro,
                           (SELECT STRING_AGG(p.Nombre, ', ') FROM dbo.UsuarioPermiso up INNER JOIN dbo.Permiso p ON p.Codigo = up.Codigo
                            WHERE up.IdUsuario = u.IdUsuario) AS Permisos
                    FROM dbo.Usuario u
                    WHERE (@rol = '' OR u.Rol = @rol)
                    ORDER BY CASE u.Rol WHEN 'Administrador' THEN 0 WHEN 'Trabajador' THEN 1 ELSE 2 END, u.NombreCompleto",
                    Db.P("@rol", ddlFiltroRol.SelectedValue));
                rptUsuarios.DataBind();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void ddlFiltroRol_SelectedIndexChanged(object sender, EventArgs e) { Cargar(); }

        protected void rptUsuarios_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Editar") return;
            int id = Convert.ToInt32(e.CommandArgument);
            try
            {
                var dt = Db.Tabla("SELECT IdUsuario, NombreCompleto, Rol, Activo FROM dbo.Usuario WHERE IdUsuario = @id", Db.P("@id", id));
                if (dt.Rows.Count == 0) return;
                var r = dt.Rows[0];
                hfId.Value = id.ToString();
                litEditando.Text = (string)r["NombreCompleto"];
                ddlRol.SelectedValue = (string)r["Rol"];
                chkActivo.Checked = (bool)r["Activo"];
                txtNuevaPass.Text = "";

                var permisos = Db.Tabla("SELECT Codigo FROM dbo.UsuarioPermiso WHERE IdUsuario = @id", Db.P("@id", id));
                foreach (ListItem li in cblPermisos.Items)
                {
                    li.Selected = false;
                    foreach (DataRow p in permisos.Rows) if ((string)p["Codigo"] == li.Value) li.Selected = true;
                }
                pnlEditar.Visible = true;
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void btnCerrar_Click(object sender, EventArgs e) { pnlEditar.Visible = false; }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(hfId.Value, out id)) return;
            var rol = ddlRol.SelectedValue;
            if (Array.IndexOf(RolesValidos, rol) < 0) return;

            if (id == Usuario.IdUsuario && (rol != Roles.Administrador || !chkActivo.Checked))
            {
                Aviso("No puedes quitarte el rol de administrador ni desactivar tu propia cuenta.", "error");
                return;
            }

            string sal = null, hash = null;
            if (!string.IsNullOrEmpty(txtNuevaPass.Text))
            {
                var err = Seguridad.ValidarPassword(txtNuevaPass.Text);
                if (err != null) { Aviso(err, "error"); return; }
                sal = Seguridad.GenerarSal();
                hash = Seguridad.Hash(sal, txtNuevaPass.Text);
            }

            try
            {
                Db.EnTransaccion((cn, tx) =>
                {
                    using (var cmd = new SqlCommand("UPDATE dbo.Usuario SET Rol = @rol, Activo = @act WHERE IdUsuario = @id", cn, tx))
                    {
                        cmd.Parameters.Add(Db.P("@rol", rol));
                        cmd.Parameters.Add(Db.P("@act", chkActivo.Checked));
                        cmd.Parameters.Add(Db.P("@id", id));
                        cmd.ExecuteNonQuery();
                    }
                    if (hash != null)
                    {
                        using (var cmd = new SqlCommand("UPDATE dbo.Usuario SET Salt = @s, PasswordHash = @h WHERE IdUsuario = @id", cn, tx))
                        {
                            cmd.Parameters.Add(Db.P("@s", sal));
                            cmd.Parameters.Add(Db.P("@h", hash));
                            cmd.Parameters.Add(Db.P("@id", id));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    using (var cmd = new SqlCommand("DELETE FROM dbo.UsuarioPermiso WHERE IdUsuario = @id", cn, tx))
                    {
                        cmd.Parameters.Add(Db.P("@id", id));
                        cmd.ExecuteNonQuery();
                    }
                    if (rol == Roles.Trabajador)
                    {
                        foreach (ListItem li in cblPermisos.Items)
                        {
                            if (!li.Selected) continue;
                            using (var cmd = new SqlCommand(@"INSERT INTO dbo.UsuarioPermiso (IdUsuario, Codigo)
                                                              SELECT @id, Codigo FROM dbo.Permiso WHERE Codigo = @c", cn, tx))
                            {
                                cmd.Parameters.Add(Db.P("@id", id));
                                cmd.Parameters.Add(Db.P("@c", li.Value));
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                });
                Aviso("Cambios guardados para " + litEditando.Text + ".");
                pnlEditar.Visible = false;
                Cargar();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        protected void btnCrear_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            var rol = ddlRolNuevo.SelectedValue;
            if (rol != Roles.Trabajador && rol != Roles.Administrador) return;
            var err = Seguridad.ValidarPassword(txtPassword.Text);
            if (err != null) { Aviso(err, "error"); return; }
            try
            {
                var sal = Seguridad.GenerarSal();
                Db.SpEscalar("dbo.sp_RegistrarUsuario",
                    Db.P("@NombreUsuario", txtUsuario.Text.Trim()),
                    Db.P("@NombreCompleto", txtNombre.Text.Trim()),
                    Db.P("@Dni", txtDni.Text.Trim()),
                    Db.P("@Correo", txtCorreo.Text.Trim().ToLowerInvariant()),
                    Db.P("@Telefono", txtTelefono.Text.Trim()),
                    Db.P("@Salt", sal),
                    Db.P("@PasswordHash", Seguridad.Hash(sal, txtPassword.Text)),
                    Db.P("@Rol", rol));
                Aviso("Usuario " + txtUsuario.Text.Trim() + " creado como " + rol + ". Asignale permisos con Editar.");
                txtNombre.Text = txtUsuario.Text = txtCorreo.Text = txtDni.Text = txtTelefono.Text = "";
                Cargar();
            }
            catch (Exception ex) { MostrarError(ex); }
        }
    }
}
