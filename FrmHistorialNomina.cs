using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace NominaWinForms
{
    public partial class FrmHistorialNomina : Form
    {
        private readonly HttpClient cliente = new HttpClient();
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

        private const string ApiNominas = "http://localhost:5199/api/Nomina";

        private DataGridView dgvHistorial;
        private Button btnCargar, btnCerrar;

        private readonly Color colorFondo = Color.FromArgb(18, 22, 33);
        private readonly Color colorPanel = Color.FromArgb(24, 30, 46);
        private readonly Color colorPanelClaro = Color.FromArgb(32, 40, 60);
        private readonly Color colorPrimario = Color.FromArgb(92, 106, 255);
        private readonly Color colorSecundario = Color.FromArgb(0, 188, 212);
        private readonly Color colorTexto = Color.White;
        private readonly Color colorTextoSuave = Color.FromArgb(190, 198, 220);

        public FrmHistorialNomina()
        {
            InitializeComponent();
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            Text = "Historial de Nominas";
            Width = 1100;
            Height = 620;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = colorFondo;
            Font = new Font("Segoe UI", 9F);
            Controls.Clear();

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = colorFondo,
                Padding = new Padding(20)
            };
            Controls.Add(panel);

            Label titulo = new Label
            {
                Text = "Historial de Nominas",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = colorTexto,
                Location = new Point(25, 20),
                AutoSize = true
            };
            panel.Controls.Add(titulo);

            Label subtitulo = new Label
            {
                Text = "Consulta general de pagos registrados.",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = colorTextoSuave,
                Location = new Point(28, 62),
                AutoSize = true
            };
            panel.Controls.Add(subtitulo);

            btnCargar = CrearBoton(panel, "Cargar historial", 25, 100, colorPrimario);
            btnCargar.Width = 145;
            btnCargar.Click += async (s, e) => await CargarHistorial();

            btnCerrar = CrearBoton(panel, "Cerrar", 185, 100, Color.FromArgb(72, 83, 110));
            btnCerrar.Click += (s, e) => Close();

            dgvHistorial = new DataGridView
            {
                Location = new Point(25, 155),
                Width = 1025,
                Height = 380,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = colorPanel,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(55, 65, 90),
                EnableHeadersVisualStyles = false,
                RowHeadersVisible = false
            };

            dgvHistorial.ColumnHeadersDefaultCellStyle.BackColor = colorPrimario;
            dgvHistorial.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHistorial.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvHistorial.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHistorial.ColumnHeadersHeight = 36;

            dgvHistorial.DefaultCellStyle.BackColor = colorPanelClaro;
            dgvHistorial.DefaultCellStyle.ForeColor = colorTexto;
            dgvHistorial.DefaultCellStyle.SelectionBackColor = colorSecundario;
            dgvHistorial.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvHistorial.DefaultCellStyle.Font = new Font("Segoe UI", 9);

            dgvHistorial.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(38, 47, 70);
            dgvHistorial.RowTemplate.Height = 30;

            panel.Controls.Add(dgvHistorial);
        }

        private async Task CargarHistorial()
        {
            try
            {
                string json = await cliente.GetStringAsync(ApiNominas);
                List<NominaResultado> lista = serializer.Deserialize<List<NominaResultado>>(json);

                dgvHistorial.DataSource = lista;
                AjustarColumnas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar historial de nominas: " + ex.Message);
            }
        }

        private void AjustarColumnas()
        {
            if (dgvHistorial.Columns.Count == 0) return;

            OcultarColumna("idNomina");
            OcultarColumna("nombreCompleto");

            ConfigurarColumna("idEmpleado", "ID Empleado", 95);
            ConfigurarColumna("nombreEmpleado", "Empleado", 220);
            ConfigurarColumna("fechaPago", "Fecha pago", 120);
            ConfigurarColumna("salarioBase", "Salario base", 120);
            ConfigurarColumna("horasExtras", "Horas extras", 110);
            ConfigurarColumna("bonificaciones", "Bonificaciones", 125);
            ConfigurarColumna("deducciones", "Deducciones", 120);
            ConfigurarColumna("salarioBruto", "Salario bruto", 130);
            ConfigurarColumna("salarioNeto", "Salario neto", 130);
        }

        private void OcultarColumna(string nombre)
        {
            if (!dgvHistorial.Columns.Contains(nombre)) return;
            dgvHistorial.Columns[nombre].Visible = false;
        }

        private void ConfigurarColumna(string nombre, string titulo, int ancho)
        {
            if (!dgvHistorial.Columns.Contains(nombre)) return;

            dgvHistorial.Columns[nombre].HeaderText = titulo;
            dgvHistorial.Columns[nombre].Width = ancho;
        }

        private Button CrearBoton(Control contenedor, string texto, int x, int y, Color color)
        {
            Button boton = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Width = 105,
                Height = 38,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            boton.FlatAppearance.BorderSize = 0;
            contenedor.Controls.Add(boton);
            return boton;
        }
    }


    public class NominaResultado
    {
        public int idNomina { get; set; }
        public int idEmpleado { get; set; }
        public string nombreEmpleado { get; set; }
        public string nombreCompleto { get; set; }
        public string fechaPago { get; set; }
        public decimal salarioBase { get; set; }
        public decimal horasExtras { get; set; }
        public decimal bonificaciones { get; set; }
        public decimal deducciones { get; set; }
        public decimal salarioBruto { get; set; }
        public decimal salarioNeto { get; set; }
    }




}