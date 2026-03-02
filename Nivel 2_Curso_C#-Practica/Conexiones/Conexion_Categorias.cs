using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;

namespace Conexiones
{
    public class Conexion_Categorias
    {
        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.Set_Query("Select Id, Descripcion from Categorias");
                datos.Ejecutar_Lectura();

                while (datos.Get_Lector.Read())
                {
                    Categoria Aux = new Categoria();

                    Aux.Id = (int)datos.Get_Lector["Id"];
                    Aux.Descripcion = (string)datos.Get_Lector["Descripcion"];
                    lista.Add(Aux);
                }

                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.Cerrar_Conexion();
            }

        }
    }
}
