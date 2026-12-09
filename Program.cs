using System;
using System.Windows.Forms;

namespace RentaCar
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Cambia el formulario inicial para ver cada diseño:
            // frmLogin, frmMenu, frmMantCliente, frmListaCliente, frmMantVehiculo,
            // frmListaVehiculo, frmMantContrato, frmMantUsuario, frmMensajes, frmMenuRoles
            Application.Run(new frmLogin());
        }
    }
}
