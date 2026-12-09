using myLibreria2026;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace RentaCar
{
    public partial class frmMantVehiculo : Form
    {
        private string rutaImagen = "";
        private string _placaEditar = null;
        public frmMantVehiculo()
        {
            InitializeComponent();
        }

        public frmMantVehiculo(string placa) : this()
        {
            _placaEditar = placa;
        }

        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        if (!System.IO.File.Exists(ofd.FileName))
                        {
                            MessageBox.Show("El archivo de imagen seleccionado no existe.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        rutaImagen = ofd.FileName;
                        picVehiculo.ImageLocation = rutaImagen;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al seleccionar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmMantVehiculo_Load(object sender, EventArgs e)
        {
            try
            {
                cmbClase.Items.Clear();
                cmbClase.Items.AddRange(new object[]
                {
                    "Economico",
                    "Compacto",
                    "Sedan",
                    "SUV",
                    "Pick-Up",
                    "Van"
                });

                cmbTipo.Items.Clear();
                cmbTipo.Items.AddRange(new object[]
                {
                    "Hatchback",
                    "Sedan",
                    "SUV",
                    "Pick-Up",
                    "Minivan",
                    "Panel"
                });

                cmbMarca.Items.Clear();
                cmbMarca.Items.AddRange(new object[]
                {
                    "Toyota",
                    "Hyundai",
                    "Kia",
                    "Nissan",
                    "Suzuki",
                    "Honda",
                    "Mazda",
                    "Mitsubishi",
                    "Ford",
                    "Chevrolet",
                    "Volkswagen",
                    "Jeep"
                });

                cmbColor.Items.Clear();
                cmbColor.Items.AddRange(new object[]
                {
                    "Blanco",
                    "Plateado",
                    "Gris",
                    "Negro",
                    "Azul",
                    "Rojo",
                    "Verde",
                    "Beige"
                });

                if (!string.IsNullOrWhiteSpace(_placaEditar))
                {
                    CargarVehiculoParaEditar(_placaEditar);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el formulario de vehículos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarVehiculoParaEditar(string placa)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(placa))
                {
                    MessageBox.Show("La placa a editar no es válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string placaLimpia = placa.Trim();
                string sql = "SELECT placa, marca, modelo, anio, clase, tipo, color, combustible, transmision, precio_diario, estado, foto_path " +
                             "FROM VEHICULOS WHERE LTRIM(RTRIM(placa)) = '" + placaLimpia.Replace("'", "''") + "'";
                DataSet ds = Utilitarios.ejecutar(sql);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("No se encontró el vehículo con placa: " + placaLimpia, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow fila = ds.Tables[0].Rows[0];

                txtPlaca.Text = fila["placa"]?.ToString().Trim() ?? "";
                txtPlaca.ReadOnly = true;

                cmbMarca.Text = fila["marca"]?.ToString().Trim() ?? "";
                txtModelo.Text = fila["modelo"]?.ToString().Trim() ?? "";
                cmbAnio.Text = fila["anio"] == DBNull.Value ? "" : fila["anio"].ToString().Trim();
                cmbClase.Text = fila["clase"]?.ToString().Trim() ?? "";
                cmbTipo.Text = fila["tipo"]?.ToString().Trim() ?? "";
                cmbColor.Text = fila["color"]?.ToString().Trim() ?? "";
                cmbCombustible.Text = fila["combustible"]?.ToString().Trim() ?? "";
                cmbTransmision.Text = fila["transmision"]?.ToString().Trim() ?? "";

                decimal precio;
                string precioRaw = fila["precio_diario"]?.ToString().Trim() ?? "0";
                if (decimal.TryParse(precioRaw, NumberStyles.Any, CultureInfo.InvariantCulture, out precio) ||
                    decimal.TryParse(precioRaw, out precio))
                {
                    if (precio < nudPrecioDiario.Minimum) precio = nudPrecioDiario.Minimum;
                    if (precio > nudPrecioDiario.Maximum) precio = nudPrecioDiario.Maximum;
                    nudPrecioDiario.Value = precio;
                }
                else
                {
                    nudPrecioDiario.Value = nudPrecioDiario.Minimum;
                }

                string estado = fila["estado"]?.ToString().Trim() ?? "Disponible";
                rdoDisponible.Checked = estado == "Disponible";
                rdoAlquilado.Checked = estado == "Alquilado";
                rdoMantenimiento.Checked = estado == "En mantenimiento";

                rutaImagen = fila["foto_path"]?.ToString().Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(rutaImagen) && System.IO.File.Exists(rutaImagen))
                {
                    picVehiculo.ImageLocation = rutaImagen;
                }
                else
                {
                    picVehiculo.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos del vehículo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ObtenerEstadoSeleccionado() 
        {
            try
            {
                if (rdoDisponible.Checked) return "Disponible";
                if (rdoAlquilado.Checked) return "Alquilado";
                if (rdoMantenimiento.Checked) return "En mantenimiento";
                return "Disponible";
            }
            catch
            {
                return "Disponible";
            }
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string placa = txtPlaca.Text.Trim();
                string marca = cmbMarca.Text.Trim();
                string modelo = txtModelo.Text.Trim();
                string clase = cmbClase.Text.Trim();
                string tipo = cmbTipo.Text.Trim();
                string color = cmbColor.Text.Trim();
                string combustible = cmbCombustible.Text.Trim();
                string transmision = cmbTransmision.Text.Trim();
                string estado = ObtenerEstadoSeleccionado();

                if (string.IsNullOrWhiteSpace(placa) || string.IsNullOrWhiteSpace(marca) || string.IsNullOrWhiteSpace(modelo))
                {
                    MessageBox.Show("Complete al menos placa, marca y modelo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int anioNum;
                string anioTexto = cmbAnio.Text.Trim();
                string anioSql = "NULL";
                if (!string.IsNullOrWhiteSpace(anioTexto))
                {
                    if (!int.TryParse(anioTexto, out anioNum) || anioNum < 1950 || anioNum > DateTime.Now.Year + 1)
                    {
                        MessageBox.Show("Ingrese un año válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cmbAnio.Focus();
                        return;
                    }
                    anioSql = anioNum.ToString();
                }

                decimal precioNum;
                string precioTexto = nudPrecioDiario.Text.Trim().Replace(',', '.');
                if (!decimal.TryParse(precioTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out precioNum) || precioNum < 0)
                {
                    MessageBox.Show("Ingrese un precio diario válido (0 o mayor).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudPrecioDiario.Focus();
                    return;
                }
                string precioSql = precioNum.ToString(CultureInfo.InvariantCulture);

                if (string.IsNullOrWhiteSpace(_placaEditar))
                {
                    string sqlExiste = "SELECT COUNT(*) FROM VEHICULOS WHERE LTRIM(RTRIM(placa)) = '" + placa.Replace("'", "''") + "'";
                    DataSet dsExiste = Utilitarios.ejecutar(sqlExiste);

                    if (dsExiste != null && dsExiste.Tables.Count > 0 && dsExiste.Tables[0].Rows.Count > 0)
                    {
                        int cantidad = Convert.ToInt32(dsExiste.Tables[0].Rows[0][0]);
                        if (cantidad > 0)
                        {
                            MessageBox.Show("Ya existe un vehículo registrado con la placa " + placa + ".", "Placa duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtPlaca.Focus();
                            return;
                        }
                    }
                }

                string sql;
                if (!string.IsNullOrWhiteSpace(_placaEditar))
                {
                    sql = "UPDATE VEHICULOS SET " +
                          "marca = '" + marca.Replace("'", "''") + "', " +
                          "modelo = '" + modelo.Replace("'", "''") + "', " +
                          "anio = " + anioSql + ", " +
                          "clase = '" + clase.Replace("'", "''") + "', " +
                          "tipo = '" + tipo.Replace("'", "''") + "', " +
                          "color = '" + color.Replace("'", "''") + "', " +
                          "combustible = '" + combustible.Replace("'", "''") + "', " +
                          "transmision = '" + transmision.Replace("'", "''") + "', " +
                          "precio_diario = " + precioSql + ", " +
                          "estado = '" + estado.Replace("'", "''") + "', " +
                          "foto_path = '" + rutaImagen.Replace("'", "''") + "' " +
                          "WHERE placa = '" + _placaEditar.Replace("'", "''") + "'";
                }
                else
                {
                    sql = "INSERT INTO VEHICULOS (placa, marca, modelo, anio, clase, tipo, color, combustible, transmision, precio_diario, estado, foto_path) " +
                          "VALUES (" +
                          "'" + placa.Replace("'", "''") + "', " +
                          "'" + marca.Replace("'", "''") + "', " +
                          "'" + modelo.Replace("'", "''") + "', " +
                          anioSql + ", " +
                          "'" + clase.Replace("'", "''") + "', " +
                          "'" + tipo.Replace("'", "''") + "', " +
                          "'" + color.Replace("'", "''") + "', " +
                          "'" + combustible.Replace("'", "''") + "', " +
                          "'" + transmision.Replace("'", "''") + "', " +
                          precioSql + ", " +
                          "'" + estado.Replace("'", "''") + "', " +
                          "'" + rutaImagen.Replace("'", "''") + "')";
                }

                Utilitarios.ejecutar(sql);

                MessageBox.Show(
                    !string.IsNullOrWhiteSpace(_placaEditar) ? "Vehículo actualizado correctamente." : "Vehículo guardado correctamente en RentaCarDB.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                if (!string.IsNullOrWhiteSpace(_placaEditar))
                {
                    this.Close();
                }
                else
                {
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al guardar el vehículo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos() 
        {
            try
            {
                _placaEditar = null;
                txtPlaca.ReadOnly = false;
                txtPlaca.Clear();
                cmbMarca.SelectedIndex = -1;
                cmbMarca.Text = "";
                txtModelo.Clear();
                cmbAnio.SelectedIndex = -1;
                cmbAnio.Text = "";
                cmbClase.SelectedIndex = -1;
                cmbClase.Text = "";
                cmbTipo.SelectedIndex = -1;
                cmbTipo.Text = "";
                cmbColor.SelectedIndex = -1;
                cmbColor.Text = "";
                cmbCombustible.SelectedIndex = -1;
                cmbCombustible.Text = "";
                cmbTransmision.SelectedIndex = -1;
                cmbTransmision.Text = "";
                nudPrecioDiario.Value = nudPrecioDiario.Minimum;
                rdoDisponible.Checked = true;
                rutaImagen = "";
                picVehiculo.Image = null;
                picVehiculo.ImageLocation = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al limpiar los campos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerLista_Click(object sender, EventArgs e)
        {
            try
            {
                using (frmListaVehiculo frmLista = new frmListaVehiculo())
                {
                    frmLista.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la lista de vehículos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cerrar el formulario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnMenuVehiculos_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al volver al menú: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
