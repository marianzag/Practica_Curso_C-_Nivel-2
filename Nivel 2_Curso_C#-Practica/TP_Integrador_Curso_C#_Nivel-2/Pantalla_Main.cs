using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Conexiones;
using Dominio;

namespace TP_Integrador_Curso_C__Nivel_2
{
    public partial class Pantalla_1 : Form
    {
        private List<Articulo> Articulos;
        private List<Articulo> Articulos_Filtrados_anterior; //necesario para evitar recargar el DataGrindView cuando los datos devueltos del filtrado son los mismos a los datos anteriores 
        public Pantalla_1()
        {
            InitializeComponent();
        }
        private void Pantalla_Load(object sender, EventArgs e)
        {
            try
            {
                Carga();
                Conexion_Marcas Marcas = new Conexion_Marcas();
                Conexion_Categorias Categorias = new Conexion_Categorias();

                List<Marca> Lista_M = Marcas.Listar();
                List<Categoria> Lista_C = Categorias.Listar();

                Marca marca = new Marca();
                marca.Descripcion = "...";
                marca.Id = -1;
                Lista_M.Insert(0, marca);

                Categoria categoria = new Categoria();
                categoria.Descripcion = "...";
                categoria.Id = -1;
                Lista_C.Insert(0, categoria);

                cmb_Campo.Items.Add("Nombre");
                cmb_Campo.Items.Add("Id");
                cmb_Campo.Items.Add("Codigo");
                cmb_Campo.SelectedIndex = 0;

                cmb_Marca.DataSource = Lista_M;
                cmb_Marca.ValueMember = "Id";
                cmb_Marca.DisplayMember = "Descripcion";
                cmb_Marca.SelectedIndex = 0;

                cmb_Categoria.DataSource = Lista_C;
                cmb_Categoria.ValueMember = "Id";
                cmb_Categoria.DisplayMember = "Descripcion";
                cmb_Categoria.SelectedIndex = 0;
            }
            catch (Exception)
            {
                MessageBox.Show("Complicaciones con la base de datos");
            }

        }
        private void Carga()
        {
            try
            {
                Conexion_Articulos DN = new Conexion_Articulos();
                Articulos = DN.listar();
                DGV_Articulos.DataSource = Articulos;
                DGV_Articulos.Columns["URL_Imagen"].Visible = false;
                DGV_Articulos.Columns["Codigo"].Visible = false;
                DGV_Articulos.Columns["Id"].Visible = false;
                Cargar_Imagen(Articulos[0].URL_Imagen);
            }
            catch (Exception)
            {
                MessageBox.Show("A ocurrido un error inesperado");
            }
        }
        private void Cargar_Imagen(string Imagen)
        {
            try
            {
                PB_Articulos.Load(Imagen); 
            }
            catch (Exception)
            {
                PB_Articulos.Load("https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQmVq-OmHL5H_5P8b1k306pFddOe3049-il2A&s");
            }
        }
        private void txt_Filtro_TextChanged(object sender, EventArgs e)//Busqueda rapida
        {
            //No habilitara las columnas de ID o Codigo, y se centrara en buscar por nombres.

            List<Articulo> Articulos_Filtrados = null;
            string Filtro = txt_Filtro.Text;


            if (Filtro != "" && Filtro.Length >= 2)
            {
                Articulos_Filtrados = Articulos.FindAll(x => x.Nombre.ToLower().Contains(Filtro.ToLower()));
            }
            else
            {
                Articulos_Filtrados = Articulos;
            }

            if (Articulos_Filtrados_anterior == null || !Articulos_Filtrados_anterior.SequenceEqual(Articulos_Filtrados))
            {
                try
                {
                    DGV_Articulos.DataSource = null;
                    DGV_Articulos.DataSource = Articulos_Filtrados;
                    DGV_Articulos.Columns["URL_Imagen"].Visible = false;
                    DGV_Articulos.Columns["Codigo"].Visible = false;
                    DGV_Articulos.Columns["Id"].Visible = false;
                    if ((DGV_Articulos.CurrentRow) == null)
                        Cargar_Imagen("");
                    else
                        Cargar_Imagen(((Articulo)DGV_Articulos.CurrentRow.DataBoundItem).URL_Imagen);
                }
                catch (Exception)
                {
                    MessageBox.Show("A ocurrido un error inesperado");
                }

                Articulos_Filtrados_anterior = Articulos_Filtrados;
            }
        }
        private void DGV_Articulos_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (DGV_Articulos.CurrentRow != null)
                {
                    Articulo Articulo_Seleccionado = (Articulo)DGV_Articulos.CurrentRow.DataBoundItem;
                    Cargar_Imagen(Articulo_Seleccionado.URL_Imagen); 
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Selección demasiado rápida para cargar datos");
            }

     
        }
        private void btn_Insertar_Click(object sender, EventArgs e)
        {
            try
            {
                Pantalla_Alta Alta = new Pantalla_Alta();
                Alta.ShowDialog();
                Carga();
            }
            catch (Exception)
            {
                MessageBox.Show("A ocurrido un error inesperado");
            }
        }
        private void btn_Modificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (DGV_Articulos.CurrentRow != null)
                {
                    Articulo Seleccionado = (Articulo)DGV_Articulos.CurrentRow.DataBoundItem;
                    Pantalla_Alta Modificar = new Pantalla_Alta(Seleccionado);
                    Modificar.ShowDialog();
                    Carga();
                }
                else
                {
                    MessageBox.Show("Seleccione un Articulo primero");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("A ocurrido un error inesperado");
            }
        }
        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            Conexion_Articulos CA = new Conexion_Articulos();

            try
            {
                if (DGV_Articulos.CurrentRow != null)
                {
                    Articulo Seleccionado = (Articulo)DGV_Articulos.CurrentRow.DataBoundItem;

                    DialogResult Respuesta = MessageBox.Show("¿Confirmar eliminación? (La eliminación será permanente)", "Eliminando", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                    if (Respuesta == DialogResult.Yes)
                    {
                        CA.Eliminar(Seleccionado.Id);
                    
                        MessageBox.Show("Eliminado exitosamente");
                        Carga();
                    
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione un Articulo primero");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btn_Buscar_Click(object sender, EventArgs e)//Busqueda avanzada
        {
            //Permitira ver el Codigo y el Id siempre y cuando la barra de busqueda no este vacia
            Conexion_Articulos CA = new Conexion_Articulos();
            try
            {
                string Filtro = txt_Filtro_Avanzado.Text;
                Marca M = (Marca)cmb_Marca.SelectedItem;
                Categoria C = (Categoria)cmb_Categoria.SelectedItem;
                string Criterio = cmb_Criterio.SelectedItem.ToString();
                string Campo = cmb_Campo.SelectedItem.ToString();

                if (Filtro == "" && M.Descripcion == "..." && C.Descripcion == "..." && Campo == "Nombre")
                {
                    Carga();
                }
                else
                {
                    DGV_Articulos.DataSource = null;
                    DGV_Articulos.DataSource = CA.Filtrar(Campo, Criterio, Filtro, M, C);
                }
            }
            catch (Exception)
            {
                DGV_Articulos.DataSource = null;
                DGV_Articulos.DataSource = CA.listar();
            }
        }
        private void cmb_Campo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Opcion = cmb_Campo.SelectedItem.ToString();

            if (Opcion == "Id")
            {
                cmb_Criterio.Items.Clear();
                cmb_Criterio.Items.Add("Mayor a");
                cmb_Criterio.Items.Add("Menor a");
                cmb_Criterio.Items.Add("Igual a");
                cmb_Criterio.SelectedIndex = 0;
            }
            else
            {
                cmb_Criterio.Items.Clear();
                cmb_Criterio.Items.Add("Comienza con");
                cmb_Criterio.Items.Add("Termina con");
                cmb_Criterio.Items.Add("Contiene");
                cmb_Criterio.SelectedIndex = 0;
            }
        }
    }
}
