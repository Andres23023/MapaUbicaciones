
namespace MapaUbicaciones.DB.entities
{
    public class Ubicaciones
    {
        public int IdUbicaciones { get; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public string Descripcion { get; set; }
        public int IdCategoria { get; }

        public Ubicaciones(int IdUbicaciones,double Latitud, double Longitud, string Descripcion,
            int IdCategoria)
        {
            this.IdUbicaciones = IdUbicaciones;
            this.Latitud = Latitud;
            this.Longitud = Longitud;
            this.Descripcion = Descripcion;
            this.IdCategoria = IdCategoria;
        }
        public Ubicaciones(double Latitud, double Longitud, string Descripcion,
            int IdCategoria)
        {
            this.Latitud = Latitud;
            this.Longitud = Longitud;
            this.Descripcion = Descripcion;
            this.IdCategoria = IdCategoria;
        }
    }
}
