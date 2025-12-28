using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapaUbicaciones.DB.entities
{
    public class UbicacionVM
    {
        public int IdUbicaciones { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string Descripcion { get; set; }
        public string NombreCategoria { get; set; }

    }
}
