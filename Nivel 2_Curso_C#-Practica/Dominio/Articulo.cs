using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Articulo
    {
        public Articulo()
        {
            CAT = new Categoria();
            MAR = new Marca();
        }

        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string URL_Imagen { get; set; }
        public decimal Precio { get; set; }

        [DisplayName("Categoría")]
        public Categoria CAT { get; set; }

        [DisplayName("Marca")]
        public Marca MAR { get; set; }
    }
}
