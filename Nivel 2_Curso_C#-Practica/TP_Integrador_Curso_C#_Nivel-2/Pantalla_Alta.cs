using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;
using Conexiones;
using System.Configuration;
using static System.Net.Mime.MediaTypeNames;

namespace TP_Integrador_Curso_C__Nivel_2
{
    public partial class Pantalla_Alta : Form
    {
        private Articulo Art = null;
        private OpenFileDialog archivo = null;
        public Pantalla_Alta()
        {
            InitializeComponent();
        }
        public Pantalla_Alta(Articulo Art)
        {
            InitializeComponent();
            this.Art = Art;
        }
        private void Pantalla_Alta_Load(object sender, EventArgs e)
        {
            Conexion_Marcas Marcas = new Conexion_Marcas();
            Conexion_Categorias Categorias = new Conexion_Categorias();

            try
            {
                cmb_Marca.DataSource = Marcas.Listar();
                cmb_Marca.ValueMember = "Id";
                cmb_Marca.DisplayMember = "Descripcion";

                cmb_Categoria.DataSource = Categorias.Listar();
                cmb_Categoria.ValueMember = "Id";
                cmb_Categoria.DisplayMember = "Descripcion";


                if (Art != null)
                {
                    txt_Nombre.Text = Art.Nombre;
                    txt_Codigo.Text = Art.Codigo;
                    txt_Imagen.Text = Art.URL_Imagen;
                    txt_Descripcion.Text = Art.Descripcion;
                    txt_Precio.Text = Art.Precio.ToString();
                    cmb_Marca.SelectedValue = Art.MAR.Id;
                    cmb_Categoria.SelectedValue = Art.CAT.Id;
                }

            }
            catch (Exception)
            {
                MessageBox.Show("problemas con base de datos");
            }

            Cargar_Imagen(txt_Imagen.Text);
        }
        private void btn_Agregar_Imagen_Click(object sender, EventArgs e)
        {
            try
            {
                archivo = new OpenFileDialog();
                archivo.Filter = "jpg|*.jpg; |png|*.png";

                if (archivo.ShowDialog() == DialogResult.OK)
                {
                    txt_Imagen.Text = archivo.FileName;
                    Cargar_Imagen(archivo.FileName);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Problemas ingresando imagen");
            }
        }
        private void Cargar_Imagen(string Imagen)
        {
            try
            {
                PB_AgregarArticulo.Load(Imagen); 
            }
            catch (Exception)
            {
                PB_AgregarArticulo.Load("https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQmVq-OmHL5H_5P8b1k306pFddOe3049-il2A&s");
            }
        }
        private void btn_Aceptar_Click(object sender, EventArgs e)
        {
            Conexion_Articulos CA = new Conexion_Articulos(); //CA = Conexion Articulos

            try
            {
                if (Art == null)
                {
                    Art = new Articulo();
                }

                if (txt_Codigo.Text != Art.Codigo)
                {
                    if (Codigo_Repetido(txt_Codigo.Text))
                    {
                        MessageBox.Show("Este código ya se encuentra en uso");
                        return;
                    }
                }

                Art.Nombre = txt_Nombre.Text;
                Art.Precio = decimal.Parse(txt_Precio.Text);
                Art.Descripcion = txt_Descripcion.Text;
                Art.Codigo = txt_Codigo.Text;
                
                Art.MAR = (Marca)cmb_Marca.SelectedItem;
                Art.CAT = (Categoria)cmb_Categoria.SelectedItem;
                Art.URL_Imagen = txt_Imagen.Text;

                if (archivo != null && !txt_Imagen.Text.ToUpper().StartsWith("HTTP"))
                {
                    string rutaDestino = Path.Combine(ConfigurationManager.AppSettings["Integrador_Imagen"], archivo.SafeFileName);

                    if (!File.Exists(rutaDestino))
                    {
                        File.Copy(archivo.FileName, rutaDestino);
                    }
                }

                else if (archivo != null && !(File.Exists(txt_Imagen.Text)) && !(txt_Imagen.Text.ToUpper().StartsWith("HTTP")))
                {
                    Art.URL_Imagen = "";
                }

                if (Art.Id == 0)
                {
                    CA.Agregar(Art);
                }
                else
                {
                    CA.Modificar(Art);
                }
                Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Por favor, ingrese los datos correctamente");
            }
        }
        private bool Codigo_Repetido(string Codigo)
        {
            try
            {
                Conexion_Articulos CA = new Conexion_Articulos();
                List<Articulo> Articulos = CA.listar();

                foreach (Articulo x in Articulos)
                {
                    if (x.Codigo.ToLower() == Codigo.ToLower())
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                MessageBox.Show("Error al conectar a la base de datos");
                return true;
            }
            
        }
        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
