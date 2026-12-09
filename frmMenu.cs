using System;
using System.Data;
using System.Windows.Forms;
using myLibreria2026;

namespace RentaCar
{
    // Solo diseño: aquí se agregará la lógica más adelante.
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            try
            {
                InitializeComponent();
                ConfigurarSesionYPermisos();
                CargarResumenDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inicializar el menú principal: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ConfigurarSesionYPermisos()
        {
            try
            {
                string rol = SesionActual.Rol?.Trim();

                if (!string.IsNullOrWhiteSpace(rol))
                {
                    lblUsuarioRol.Text = (SesionActual.Cedula ?? "Usuario") + " - " + rol;
                }
                else
                {
                    lblUsuarioRol.Text = "Usuario - Administrador";
                }

                // Reiniciar habilitación antes de aplicar reglas
                btnMenuClientes.Enabled = true;
                btnMenuVehiculos.Enabled = true;
                btnMenuContratos.Enabled = true;
                btnMenuEmpleados.Enabled = true;
                btnMenuReportes.Enabled = true;
                btnMenuConfiguracion.Enabled = true;

                if (rol == "Recepcionista")
                {
                    btnMenuEmpleados.Enabled = false;
                    btnMenuConfiguracion.Enabled = false;
                }
                else if (rol == "Cliente")
                {
                    btnMenuEmpleados.Enabled = false;
                    btnMenuConfiguracion.Enabled = false;
                    btnMenuReportes.Enabled = false;
                    btnMenuContratos.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al configurar permisos de sesión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarResumenDashboard()
        {
            try
            {
                lblCantidadClientes.Text = ObtenerConteoSeguro("SELECT COUNT(*) FROM CLIENTES").ToString();
                lblCantidadVehiculos.Text = ObtenerConteoSeguro("SELECT COUNT(*) FROM VEHICULOS").ToString();
                lblCantidadAlquileres.Text = ObtenerConteoSeguro("SELECT COUNT(*) FROM RESERVACIONES").ToString();
                lblCantidadEmpleados.Text = ObtenerConteoSeguro("SELECT COUNT(*) FROM USUARIOS WHERE rol <> 'Cliente'").ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los indicadores del menú: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int ObtenerConteoSeguro(string sql)
        {
            try
            {
                DataSet ds = Utilitarios.ejecutar(sql);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                }
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private void AbrirFormulario(Form formulario)
        {
            try
            {
                if (formulario == null) return;

                using (formulario)
                {
                    formulario.ShowDialog();
                }

                // Refrescar contadores al volver de cualquier módulo
                CargarResumenDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el módulo seleccionado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMenuClientes_Click(object sender, EventArgs e)
        {
            //Se puede cambiar a frmMantCliente si se prefiere abrir primero el mantenimiento
            AbrirFormulario(new frmListaCliente());
        }

        private void btnMenuVehiculos_Click(object sender, EventArgs e)
        {
            try
            {
                if (SesionActual.Rol == "Cliente")
                {
                    // El cliente solo consulta el catálogo de vehículos
                    AbrirFormulario(new frmListaVehiculo());
                }
                else
                {
                    // El Administrador y Recepcionista entran al mantenimiento para registrar/gestionar
                    AbrirFormulario(new frmMantVehiculo());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al acceder al módulo de vehículos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMenuContratos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmMantContrato());
        }

        private void btnMenuEmpleados_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmMantUsuario());
        }

        private void btnMenuReportes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de reportes aún no implementado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMenuConfiguracion_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de configuración aún no implementado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            try
            {
                SesionActual.Cedula = null;
                SesionActual.Correo = null;
                SesionActual.Rol = null;

                frmLogin login = new frmLogin();
                login.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cerrar sesión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        
    }
}
