using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms.Markers;
using MapaUbicaciones.DB;
using MapaUbicaciones.DB.entities;
using System;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MapaUbicaciones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }
        //Variables globales
        GMarkerGoogle markers;
        CRUD c = new CRUD();
        public void CargarMapa(double latitud = 17.997232425210033, double longitud = -92.9397017828475, int zoom = 8)
        {
            gMapControl1.Overlays.Clear();
            gMapControl1.MapProvider = GMapProviders.GoogleMap;
            gMapControl1.Position = new PointLatLng(latitud,longitud );
            gMapControl1.MinZoom = 6;
            gMapControl1.MaxZoom = 20;
            gMapControl1.Zoom = zoom;
            gMapControl1.ShowCenter = false;
            gMapControl1.OnMapDoubleClick += (PointLatLng point, MouseEventArgs e) =>
            {
                //Agrega la ubicacion en los textbox
                txtLatitud.Text = point.Lat.ToString();
                txtLongitud.Text = point.Lng.ToString();
                txtDescripcion.Text = "";
                cboCategoria.SelectedIndex = -1;
            };

            CargarMarcadores();
            CargarGrid();
        }
        public void AgregarMarcador(double latitud, double longitud, string categoria, string descripcion)
        {

           markers = new GMarkerGoogle(
                new PointLatLng(latitud, longitud),
                GMarkerGoogleType.red_dot);
            if (gMapControl1.Overlays.Count == 0)
            {
                gMapControl1.Overlays.Add(new GMap.NET.WindowsForms.GMapOverlay("markers"));
            }
            gMapControl1.Overlays[0].Markers.Add(markers);
        }

        public void CargarMarcadores()
        {
            /*Ejemplo de como se cargaria una posicion
            GMarkerGoogle marker = new GMarkerGoogle(
                new GMap.NET.PointLatLng(18.005230, -92.937446),
                GMarkerGoogleType.red_dot);*/

           //MAPADataSetTableAdapters.VerUbicacionesTableAdapter adaptador = new MAPADataSetTableAdapters.VerUbicacionesTableAdapter();
            //MAPADataSet.VerUbicacionesDataTable tabla = new MAPADataSet.VerUbicacionesDataTable();
            
            var tabla = c.GetUbicaciones();
            foreach (var row in tabla)
            {
                markers = new GMarkerGoogle(
                    new PointLatLng(row.Latitud, row.Longitud),
                    GMarkerGoogleType.red_dot);
                gMapControl1.Overlays.Add(new GMap.NET.WindowsForms.GMapOverlay("markers"));
                gMapControl1.Overlays[0].Markers.Add(markers);
            }
        }

        public void CargarGrid()
        {
            dataGridView1.DataSource = c.GetUbicaciones();
        }
        public void Limpiar()
        {
            txtLongitud.Clear();
            txtLatitud.Clear();
            txtDescripcion.Clear();
            cboCategoria.SelectedIndex = -1;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cboCategoria.DataSource = c.GetCategorias().OrderBy(c => c.IdCategorias).ToList();
            cboCategoria.SelectedIndex = - 1;
            CargarMapa();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtLatitud.Text) || string.IsNullOrEmpty(txtLongitud.Text) || string.IsNullOrEmpty(txtDescripcion.Text) || cboCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Faltan datos por capturar");
                return;
            }else if(txtIdUbicacion.Text != "")
            {
                Ubicaciones u = new Ubicaciones(Convert.ToInt32(txtIdUbicacion.Text),Convert.ToDouble(txtLatitud.Text), Convert.ToDouble(txtLongitud.Text), txtDescripcion.Text, cboCategoria.SelectedIndex);
                c.UpdateUbicacion(u);
                MessageBox.Show("Ubicacion actualizada correctamente");
            }
            else
            {
                Ubicaciones u = new Ubicaciones(Convert.ToDouble(txtLatitud.Text), Convert.ToDouble(txtLongitud.Text), txtDescripcion.Text, cboCategoria.SelectedIndex);
                c.InsertUbicacion(u);
                MessageBox.Show("Ubicacion agregada correctamente");
            }
            CargarMapa();
            CargarGrid();
            Limpiar();

        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //cargar en el mapa la ubicacion seleccionada
            double latitud = double.Parse(dataGridView1.Rows[e.RowIndex].Cells["Latitud"].Value.ToString());
            double longitud = double.Parse(dataGridView1.Rows[e.RowIndex].Cells["Longitud"].Value.ToString());
            CargarMapa(latitud, longitud, 16);
            txtLatitud.Text = latitud.ToString();
            txtLongitud.Text = longitud.ToString();
            txtDescripcion.Text = dataGridView1.Rows[e.RowIndex].Cells["Descripcion"].Value.ToString();
            txtIdUbicacion.Text = dataGridView1.Rows[e.RowIndex].Cells["IdUbicaciones"].Value.ToString();
            string cboVal = dataGridView1.Rows[e.RowIndex].Cells["NombreCategoria"].Value.ToString();

            var categorias = c.GetCategorias();
            var categoria = categorias.FirstOrDefault(cat => cat.Nombre == cboVal);
            cboCategoria.SelectedIndex = categoria.IdCategorias - 1;
            //cboCategoria.SelectedIndex = cboVal - 1;
        }

        private void gMapControl1_Load(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdUbicacion.Text))
            {
                MessageBox.Show("Seleccione una ubicacion para eliminar");
                return;
            }
            c.DeleteUbicacion(Convert.ToInt32(txtIdUbicacion.Text));
            MessageBox.Show("Ubicacion eliminada correctamente");
            CargarMapa();
            CargarGrid();
            Limpiar();
        }
    }
}
