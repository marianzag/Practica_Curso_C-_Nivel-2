using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conexiones
{
    public class AccesoDatos
    {
        private SqlConnection Conexion;
        private SqlCommand Comando;
        private SqlDataReader Lector;
        public AccesoDatos()
        {
            Conexion = new SqlConnection("server = .\\SQLEXPRESS; database=CATALOGO_DB; integrated Security=true");
            Comando = new SqlCommand();
        }
        public void Set_Query(string Consulta)
        {
            Comando.CommandType = CommandType.Text;
            Comando.CommandText = Consulta;

        }
        public SqlDataReader Get_Lector
        {
            get { return Lector; }
        }
        public void Set_Parametro(string Nom, object Valor)
        {
            Comando.Parameters.AddWithValue(Nom, Valor);
        }
        public void Ejecutar_Accion()
        {
            Comando.Connection = Conexion;
            try
            {
                Conexion.Open();
                Comando.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void Ejecutar_Lectura()
        {
            Comando.Connection = Conexion;
            try
            {
                Conexion.Open();
                Lector = Comando.ExecuteReader();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void Cerrar_Conexion()
        {
            if (Lector != null)
            {
                Lector.Close();
            }
            Conexion.Close();
        }
    }
}
