
namespace MapaUbicaciones.DB.entities
{
    public class Categorias
    {
        public int IdCategorias { get; }
        public string Nombre { get; set; }

        public Categorias(int IdCategorias, string Nombre)
        {
            this.IdCategorias = IdCategorias;
            this.Nombre = Nombre;
        }
    }
}
