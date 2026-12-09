using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
using myLibreria2026;

namespace RentaCar
{
    public partial class frmListaVehiculo : Form
    {
        public frmListaVehiculo()
        {
            InitializeComponent();
            CargarVehiculos();
        }

        private Image CargarImagenDesdeRuta(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta))
            {
                return null;
            }

            try
            {
                using (var fs = new FileStream(ruta, FileMode.Open, FileAccess.Read))
                {
                    using (var imgTemp = Image.FromStream(fs))
                    {
                        return new Bitmap(imgTemp);
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        private void CargarVehiculos() 
        {
            try
            {
                string sql = "SELECT placa, marca, modelo, anio, clase, tipo, color, combustible, transmision, precio_diario, estado, foto_path FROM VEHICULOS";
                DataSet ds = Utilitarios.ejecutar(sql);

                dgvVehiculos.Rows.Clear();

                DataTable dt = null;
                if (ds != null && ds.Tables.Count > 0)
                {
                    dt = ds.Tables[0];
                }

                if (dt != null)
                {
                    foreach (DataRow fila in dt.Rows)
                    {
                        string rutaFoto = dt.Columns.Contains("foto_path") ? fila["foto_path"].ToString() : "";
                        Image imgVehiculo = CargarImagenDesdeRuta(rutaFoto);

                        dgvVehiculos.Rows.Add(
                            dt.Columns.Contains("placa") ? fila["placa"].ToString() : "",
                            dt.Columns.Contains("marca") ? fila["marca"].ToString() : "",
                            dt.Columns.Contains("modelo") ? fila["modelo"].ToString() : "",
                            dt.Columns.Contains("anio") ? fila["anio"].ToString() : "",
                            dt.Columns.Contains("clase") ? fila["clase"].ToString() : "",
                            dt.Columns.Contains("tipo") ? fila["tipo"].ToString() : "",
                            dt.Columns.Contains("color") ? fila["color"].ToString() : "",
                            dt.Columns.Contains("combustible") ? fila["combustible"].ToString() : "",
                            dt.Columns.Contains("transmision") ? fila["transmision"].ToString() : "",
                            dt.Columns.Contains("precio_diario") ? fila["precio_diario"].ToString() : "",
                            dt.Columns.Contains("estado") ? fila["estado"].ToString() : "",
                            imgVehiculo
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista de vehículos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ObtenerPlacaSeleccionada()
        {
            if (dgvVehiculos.CurrentRow == null || dgvVehiculos.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona un vehículo de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            string placa = dgvVehiculos.CurrentRow.Cells[0]?.Value?.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(placa))
            {
                MessageBox.Show("No se pudo leer la placa del vehículo seleccionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return placa;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                string placa = ObtenerPlacaSeleccionada();
                if (placa == null) return;

                using (frmMantVehiculo frm = new frmMantVehiculo(placa))
                {
                    frm.ShowDialog();
                }

                CargarVehiculos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el vehículo para editar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                string placa = ObtenerPlacaSeleccionada();
                if (placa == null) return;

                DialogResult confirmacion = MessageBox.Show(
                    $"¿Seguro que deseas eliminar el vehículo con placa {placa}?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacion == DialogResult.Yes)
                {
                    string sql = "DELETE FROM VEHICULOS WHERE placa = '" + placa.Replace("'", "''") + "'";
                    Utilitarios.ejecutar(sql);
                    CargarVehiculos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el vehículo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMenuVehiculos_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
