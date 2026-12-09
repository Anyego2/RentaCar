using myLibreria2026;
using System;
using System.Data;
using System.Windows.Forms;

namespace RentaCar
{
    public static class SesionActual
    {
        public static string Cedula { get; set; }
        public static string Correo { get; set; }
        public static string Rol { get; set; }
    }
    public partial class frmLogin : Form

    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string claveIngresada = txtContrasena.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(claveIngresada))
            {
                MessageBox.Show("Ingrese su usuario y contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string claveCodificada = Utilitarios.codificar(claveIngresada);

            //Busca por cédula o correo y compara contraseña codificada en Base64
            string consulta = "SELECT cedula, correo, rol, contrasena FROM USUARIOS " +
                              "WHERE (cedula = '" + usuario.Replace("'", "''") + "' OR correo = '" + usuario.Replace("'", "''") + "')";

            DataSet ds = Utilitarios.ejecutar(consulta);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("Usuario no encontrado.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow fila = ds.Tables[0].Rows[0];
            string claveBD = fila["contrasena"].ToString();

            //Si en la BD está en Base64 coincide con claveCodificada; si está en texto plano, también se contempla
            if (claveBD != claveCodificada && claveBD != claveIngresada)
            {
                MessageBox.Show("Contraseña incorrecta.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SesionActual.Cedula = fila["cedula"].ToString();
            SesionActual.Correo = fila["correo"].ToString();
            SesionActual.Rol = fila["rol"].ToString();

            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();                                                                                         
        }
    }
}
