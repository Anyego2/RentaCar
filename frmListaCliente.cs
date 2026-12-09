using System;
using System.Data;
using System.Windows.Forms;
using myLibreria2026;

namespace RentaCar
{
    public partial class frmListaCliente : Form
    {
        public frmListaCliente()
        {
            InitializeComponent();
            CargarClientes();
        }
        private void CargarClientes()
        {
            string sql = "SELECT id_cliente, cedula, nombre, apellido1, apellido2, telefono, correo FROM CLIENTES";
            DataSet ds = Utilitarios.ejecutar(sql);

            dgvClientes.Rows.Clear();

            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow fila in ds.Tables[0].Rows)
                {
                    dgvClientes.Rows.Add(
                        fila["id_cliente"].ToString(),
                        fila["cedula"].ToString(),
                        fila["nombre"].ToString(),
                        fila["apellido1"].ToString(),
                        fila["apellido2"].ToString(),
                        fila["telefono"].ToString(),
                        fila["correo"].ToString()
                    );
                }
            }
        }

        private void btnMenuClientes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            using (frmMantCliente mant = new frmMantCliente())
            {
                mant.ShowDialog();
            }
            CargarClientes(); //Actualizara la grilla si se agregara un cliente nuevo
        }
    }
}
