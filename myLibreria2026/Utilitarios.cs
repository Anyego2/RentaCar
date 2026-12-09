using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//agregar librerias
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web;

namespace myLibreria2026
{
    public class Utilitarios
    {

        public static DataSet ejecutar(string comando)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=FalconTF7600\MSSQLSERVER2026;Initial Catalog=RentaCarDB;Integrated Security=True");
            DataSet ds = new DataSet();

            try
            {
                conn.Open();
                SqlDataAdapter adaptador = new SqlDataAdapter(comando, conn);
                adaptador.Fill(ds);
                return ds;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        //metodo que codifica la contraseña
        public static string codificar(string contrasena)
        {
            byte [] datos = Encoding.UTF8.GetBytes(contrasena);
            return System.Convert.ToBase64String(datos);
        }

        //metodo que decodifica la contraseña
        public static string decodificar(string contrasena)
        {
            byte[] datos = Convert.FromBase64String(contrasena);
            return Encoding.UTF8.GetString(datos, 0, datos.Length);
        }

    }
}
