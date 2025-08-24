using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms.Markers;
using MapaUbicaciones.MAPADataSetTableAdapters;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MapaUbicaciones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Variable global para marcadores:D
        GMarkerGoogle markers;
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
            };

            CargarMarcadores();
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

            MAPADataSetTableAdapters.VerUbicacionesTableAdapter adaptador = new MAPADataSetTableAdapters.VerUbicacionesTableAdapter();
            MAPADataSet.VerUbicacionesDataTable tabla = new MAPADataSet.VerUbicacionesDataTable();
            tabla = adaptador.GetData();
            foreach (var row in tabla)
            {
                markers = new GMarkerGoogle(
                    new PointLatLng(row.Latitud, row.Longitud),
                    GMarkerGoogleType.red_dot);
                gMapControl1.Overlays.Add(new GMap.NET.WindowsForms.GMapOverlay("markers"));
                gMapControl1.Overlays[0].Markers.Add(markers);
                //AgregarMarcador(row.Latitud, row.Longitud, row.Categoria, row.Descripcion);
            }

            //markers = new GMarkerGoogle(
            //    new PointLatLng(18.005230, -92.937446),
            //    GMarkerGoogleType.red_dot);
            //gMapControl1.Overlays.Add(new GMap.NET.WindowsForms.GMapOverlay("markers"));
            //gMapControl1.Overlays[0].Markers.Add(markers);
        }

        public void RecargarGrid()
        {
            verUbicacionesTableAdapter.Fill(mAPADataSet.VerUbicaciones);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mAPADataSet.Categorias' table. You can move, or remove it, as needed.
            this.categoriasTableAdapter.Fill(this.mAPADataSet.Categorias);
            // TODO: This line of code loads data into the 'mAPADataSet.VerUbicaciones' table. You can move, or remove it, as needed.
            this.verUbicacionesTableAdapter.Fill(this.mAPADataSet.VerUbicaciones);

            CargarMapa();
            //CargarMarcadores();

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            QueriesTableAdapter adaptador = new QueriesTableAdapter();
            if(string.IsNullOrEmpty(txtLatitud.Text) || string.IsNullOrEmpty(txtLongitud.Text) || string.IsNullOrEmpty(txtDescripcion.Text) || cboCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Faltan datos por capturar");
                return;
            }
            adaptador.InsertUbicaciones(
                float.Parse(txtLatitud.Text),
                float.Parse(txtLongitud.Text),
                txtDescripcion.Text,
                int.Parse(cboCategoria.SelectedValue.ToString())
                );
            MessageBox.Show("Ubicación agregada correctamente");
            txtLatitud.Clear();
            txtLongitud.Clear();
            txtDescripcion.Clear();
            cboCategoria.SelectedIndex = -1;
            CargarMapa();
            RecargarGrid();

        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //cargar en el mapa la ubicacion seleccionada
            double latitud = double.Parse(dataGridView1.Rows[e.RowIndex].Cells["latitudDataGridViewTextBoxColumn"].Value.ToString());
            double longitud = double.Parse(dataGridView1.Rows[e.RowIndex].Cells["longitudDataGridViewTextBoxColumn"].Value.ToString());
            CargarMapa(latitud, longitud, 16);
            txtLatitud.Text = latitud.ToString();
            txtLongitud.Text = longitud.ToString();
            txtDescripcion.Text = dataGridView1.Rows[e.RowIndex].Cells["descripcionDataGridViewTextBoxColumn"].Value.ToString();
            var cboVal = dataGridView1.Rows[e.RowIndex].Cells["categoriaDataGridViewTextBoxColumn"].Value.ToString();
            cboCategoria.SelectedIndex = cboCategoria.FindStringExact(cboVal);
        }
    }
}
