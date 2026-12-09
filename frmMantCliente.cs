using System;
using System.Windows.Forms;
using myLibreria2026;

namespace RentaCar
{
    public partial class frmMantCliente : Form
    {
        public frmMantCliente()
        {
            InitializeComponent();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string cedula = txtCedula.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string apellido1 = txtApellido1.Text.Trim();
            string apellido2 = txtApellido2.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrEmpty(cedula) || string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido1))
            {
                MessageBox.Show("Complete al menos cédula, nombre y primer apellido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql = "INSERT INTO CLIENTES (id_tipo_doc, cedula, nombre, apellido1, apellido2, telefono, correo) " +
                         "VALUES (1, " +
                         "'" + cedula.Replace("'", "''") + "', " +
                         "'" + nombre.Replace("'", "''") + "', " +
                         "'" + apellido1.Replace("'", "''") + "', " +
                         "'" + apellido2.Replace("'", "''") + "', " +
                         "'" + telefono.Replace("'", "''") + "', " +
                         "'" + correo.Replace("'", "''") + "')";

            Utilitarios.ejecutar(sql);
            MessageBox.Show("Cliente guardado correctamente en la base de datos.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            txtCedula.Clear();
            txtNombre.Clear();
            txtApellido1.Clear();
            txtApellido2.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnMenuClientes_Click(object sender, EventArgs e)
        {
            if (SesionActual.Rol == "Cliente")
            {
                frmListaCliente lista = new frmListaCliente();
                lista.ShowDialog();
            }
            else
            {
                frmMantCliente mant = new frmMantCliente();
                mant.ShowDialog();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
