using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;
using static System.Net.Mime.MediaTypeNames;

namespace Conexiones
{
    public class Conexion_Articulos
    {
        public List<Articulo> listar()
        {
            string Consulta = "Select A.Id as Id, A.Codigo as Codigo, A.Nombre as Nombre, A.Descripcion as Descripcion, A.ImagenUrl as Imagen, A.Precio as Precio, C.Id as C_Id, C.Descripcion as C_Descripcion, " +
                "M.Id as M_Id, M.Descripcion as M_Descripcion From ARTICULOS as A, CATEGORIAS C, MARCAS M where A.IdMarca = M.Id and A.IdCategoria = C.id";

            try
            {
                return (Crear_Lista(Consulta));
            }
            catch (Exception)
            {
                throw;
            }
        }
        private List<Articulo> Crear_Lista(string Consulta)
        {
            List<Articulo> Lista = new List<Articulo>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.Set_Query(Consulta);
                datos.Ejecutar_Lectura();

                while (datos.Get_Lector.Read())
                {
                    Articulo Aux = new Articulo();


                    Aux.Id = (int)datos.Get_Lector["Id"];
                    Aux.Codigo = (string)datos.Get_Lector["Codigo"];
                    Aux.Nombre = (string)datos.Get_Lector["Nombre"];

                    if (!(datos.Get_Lector["Imagen"] is DBNull))
                        Aux.URL_Imagen = (string)datos.Get_Lector["Imagen"];
                    Aux.Descripcion = (string)datos.Get_Lector["Descripcion"];

                    Aux.Precio = (decimal)datos.Get_Lector["Precio"];

                    Aux.MAR.Id = (int)datos.Get_Lector["M_Id"];
                    Aux.MAR.Descripcion = (string)datos.Get_Lector["M_Descripcion"];

                    Aux.CAT.Id = (int)datos.Get_Lector["C_Id"];
                    Aux.CAT.Descripcion = (string)datos.Get_Lector["C_Descripcion"];

                    Lista.Add(Aux);
                }

                return Lista;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.Cerrar_Conexion();
            }

        }
        public void Agregar(Articulo Art_Nuevo)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.Set_Query("insert into ARTICULOS (Codigo, Nombre, Descripcion, IdMarca, IdCategoria, ImagenUrl, Precio) " +
                    "values (@Codigo, @Nombre, @Descripcion, @IdMarca , @IdCategoria, @ImagenUrl, @Precio)");

                datos.Set_Parametro("@IdMarca", Art_Nuevo.MAR.Id);
                datos.Set_Parametro("@IdCategoria", Art_Nuevo.CAT.Id);
                datos.Set_Parametro("@Codigo", Art_Nuevo.Codigo);
                datos.Set_Parametro("@ImagenUrl", Art_Nuevo.URL_Imagen);
                datos.Set_Parametro("@Nombre", Art_Nuevo.Nombre);
                datos.Set_Parametro("@Descripcion", Art_Nuevo.Descripcion);
                datos.Set_Parametro("@Precio", Art_Nuevo.Precio);
                datos.Ejecutar_Accion();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.Cerrar_Conexion();
            }
        }
        public void Modificar(Articulo Art_Modificado)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.Set_Query("Update ARTICULOS set Codigo = @Codigo, Nombre = @Nombre, " +
                    "Descripcion = @Descripcion, IdMarca = @IdMarca, IdCategoria = @IdCategoria, ImagenUrl = @ImagenUrl, Precio = @Precio where Id = @Id;");

                datos.Set_Parametro("@Id", Art_Modificado.Id);
                datos.Set_Parametro("@IdMarca", Art_Modificado.MAR.Id);
                datos.Set_Parametro("@IdCategoria", Art_Modificado.CAT.Id);
                datos.Set_Parametro("@Codigo", Art_Modificado.Codigo);
                datos.Set_Parametro("@ImagenUrl", Art_Modificado.URL_Imagen);
                datos.Set_Parametro("@Nombre", Art_Modificado.Nombre);
                datos.Set_Parametro("@Descripcion", Art_Modificado.Descripcion);
                datos.Set_Parametro("@Precio", Art_Modificado.Precio);
                datos.Ejecutar_Accion();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.Cerrar_Conexion();
            }
        }
        public void Eliminar(int Id) //Eliminacion Fisica
        {
            try
            {
                AccesoDatos datos = new AccesoDatos();
                datos.Set_Query("Delete from ARTICULOS where Id = @Id");
                datos.Set_Parametro("@Id", Id);
                datos.Ejecutar_Accion();

            }
            catch (Exception)
            {
                throw;
            }

        }
        public List<Articulo> Filtrar(string Campo, string Criterio, string Filtro, Marca Mar, Categoria Cat)
        {
            try
            {
                string Consulta = "Select A.Id as Id, A.Codigo as Codigo, A.Nombre as Nombre, A.Descripcion as Descripcion, A.ImagenUrl as Imagen, A.Precio as Precio, C.Id as C_Id, C.Descripcion as C_Descripcion, " +
                                    "M.Id as M_Id, M.Descripcion as M_Descripcion From ARTICULOS as A, CATEGORIAS C, MARCAS M Where A.IdCategoria = C.Id and A.IdMarca = M.ID";
                
                //Primera parte del filtrado
                if (Cat.Descripcion != "...")
                {
                    Consulta += " and A.IdCategoria = " + Cat.Id;
                }
                if (Mar.Descripcion != "...")
                {
                    Consulta += " and A.IdMarca = " + Mar.Id;
                }

                //Segunda parte del filtrado
                Consulta += " and A." + Campo;

                if (Campo == "Nombre" || Campo == "Codigo")
                {
                    switch (Criterio)
                    {
                        case "Comienza con":
                            Consulta += " like '" + Filtro + "%'";
                            break;

                        case "Termina con":
                            Consulta += " like '%" + Filtro + "'";
                            break;

                        default:
                            Consulta += " like '%" + Filtro + "%'";
                            break;
                    }
                }
                else
                {
                    switch (Criterio)
                    {
                        case "Mayor a":
                            Consulta += " > " + Filtro;
                            break;

                        case "Menor a":
                            Consulta += " < " + Filtro;
                            break;

                        default:
                            Consulta += " = " + Filtro;
                            break;
                    }
                }

                return Crear_Lista(Consulta);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
