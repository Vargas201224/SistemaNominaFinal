using System;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace NominaWinForms
{
    public partial class FrmNomina : Form
    {
        private readonly HttpClient cliente = new HttpClient();
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

        private const string ApiEmpleados = "http://localhost:5199/api/Empleados";
        private const string ApiNominas = "http://localhost:5199/api/Nomina/calcular";

        private readonly int idEmpleado;

        private Label lblEmpleado, lblSalario, lblSalarioBruto, lblInss, lblIr, lblDeducciones, lblSalarioNeto;
        private TextBox txtHorasExtras, txtBonificaciones, txtOtrasDeducciones;
        private Button btnCalcular, btnGuardar, btnHistorial, btnCerrar;

        private decimal salarioMensual = 0;
        private decimal salarioBruto = 0;
        private decimal inss = 0;
        private decimal ir = 0;
        private decimal totalDeducciones = 0;
        private decimal salarioNeto = 0;

        private readonly Color colorFondo = Color.FromArgb(18, 22, 33);
        private readonly Color colorPanel = Color.FromArgb(24, 30, 46);
        private readonly Color colorPanelClaro = Color.FromArgb(32, 40, 60);
        private readonly Color colorPrimario = Color.FromArgb(92, 106, 255);
        private readonly Color colorSecundario = Color.FromArgb(0, 188, 212);
        private readonly Color colorTexto = Color.White;
        private readonly Color colorTextoSuave = Color.FromArgb(190, 198, 220);

        public FrmNomina(int idEmpleado)
        {
            InitializeComponent();
            this.idEmpleado = idEmpleado;
            CrearInterfaz();
            CargarDatosEmpleado();
        }

        private void CrearInterfaz()
        {
            Text = "Calculo de Nomina";
            Width = 720;
            Height = 580;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = colorFondo;
            Font = new Font("Segoe UI", 9F);
            Controls.Clear();

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = colorPanel,
                Padding = new Padding(25)
            };
            Controls.Add(panel);

            Label titulo = new Label
            {
                Text = "Calculo de Nomina",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = colorTexto,
                Location = new Point(25, 20),
                AutoSize = true
            };
            panel.Controls.Add(titulo);

            Label subtitulo = new Label
            {
                Text = "Ingrese los datos adicionales del periodo para calcular el pago del empleado.",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = colorTextoSuave,
                Location = new Point(28, 62),
                AutoSize = true
            };
            panel.Controls.Add(subtitulo);

            lblEmpleado = CrearInfo(panel, "Empleado: cargando...", 30, 105, 620);
            lblSalario = CrearInfo(panel, "Salario mensual: C$ 0.00", 30, 138, 620);

            int x1 = 35;
            int x2 = 220;
            int y = 190;
            int salto = 45;

            CrearLabel(panel, "Horas extras:", x1, y);
            txtHorasExtras = CrearTextBox(panel, x2, y);
            txtHorasExtras.Text = "0";
            y += salto;

            CrearLabel(panel, "Bonificaciones:", x1, y);
            txtBonificaciones = CrearTextBox(panel, x2, y);
            txtBonificaciones.Text = "0";
            y += salto;

            CrearLabel(panel, "Otras deducciones:", x1, y);
            txtOtrasDeducciones = CrearTextBox(panel, x2, y);
            txtOtrasDeducciones.Text = "0";
            y += salto + 10;

            Panel panelResultados = new Panel
            {
                Location = new Point(35, y),
                Width = 610,
                Height = 145,
                BackColor = colorPanelClaro
            };
            panel.Controls.Add(panelResultados);

            lblSalarioBruto = CrearResultado(panelResultados, "Salario bruto: C$ 0.00", 18, 15);
            lblInss = CrearResultado(panelResultados, "INSS: C$ 0.00", 18, 42);
            lblIr = CrearResultado(panelResultados, "IR: C$ 0.00", 18, 69);
            lblDeducciones = CrearResultado(panelResultados, "Total deducciones: C$ 0.00", 18, 96);
            lblSalarioNeto = CrearResultado(panelResultados, "Salario neto: C$ 0.00", 330, 55);
            lblSalarioNeto.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblSalarioNeto.ForeColor = colorSecundario;

            y += 165;

            btnCalcular = CrearBoton(panel, "Calcular", 35, y, colorPrimario);
            btnCalcular.Click += (s, e) => CalcularNomina();

            btnGuardar = CrearBoton(panel, "Guardar", 155, y, Color.FromArgb(0, 150, 136));
            btnGuardar.Click += async (s, e) => await GuardarNomina();

            btnHistorial = CrearBoton(panel, "Historial", 275, y, colorSecundario);
            btnHistorial.Click += (s, e) =>
            {
                FrmHistorialNomina historial = new FrmHistorialNomina();
                historial.Show();
            };

            btnCerrar = CrearBoton(panel, "Cerrar", 395, y, Color.FromArgb(72, 83, 110));
            btnCerrar.Click += (s, e) => Close();
        }

        private async void CargarDatosEmpleado()
        {
            try
            {
                string json = await cliente.GetStringAsync(ApiEmpleados + "/" + idEmpleado);
                Empleado empleado = serializer.Deserialize<Empleado>(json);

                salarioMensual = empleado.salarioMensual;

                lblEmpleado.Text = "Empleado: " + empleado.nombres + " " + empleado.apellidos;
                lblSalario.Text = "Salario mensual: C$ " + salarioMensual.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos del empleado: " + ex.Message);
            }
        }

        private void CalcularNomina()
        {
            decimal horasExtras;
            decimal bonificaciones;
            decimal otrasDeducciones;

            if (!decimal.TryParse(txtHorasExtras.Text.Trim(), out horasExtras))
            {
                MessageBox.Show("Las horas extras deben ser un numero.");
                return;
            }

            if (!decimal.TryParse(txtBonificaciones.Text.Trim(), out bonificaciones))
            {
                MessageBox.Show("Las bonificaciones deben ser un numero.");
                return;
            }

            if (!decimal.TryParse(txtOtrasDeducciones.Text.Trim(), out otrasDeducciones))
            {
                MessageBox.Show("Las otras deducciones deben ser un numero.");
                return;
            }

            if (horasExtras < 0 || bonificaciones < 0 || otrasDeducciones < 0)
            {
                MessageBox.Show("Los valores no pueden ser negativos.");
                return;
            }

            decimal valorHora = salarioMensual / 30 / 8;
            decimal pagoHorasExtras = horasExtras * valorHora * 2;

            salarioBruto = salarioMensual + pagoHorasExtras + bonificaciones;
            inss = salarioBruto * 0.07m;
            ir = CalcularIR(salarioBruto - inss);
            totalDeducciones = inss + ir + otrasDeducciones;
            salarioNeto = salarioBruto - totalDeducciones;

            lblSalarioBruto.Text = "Salario bruto: C$ " + salarioBruto.ToString("N2");
            lblInss.Text = "INSS: C$ " + inss.ToString("N2");
            lblIr.Text = "IR: C$ " + ir.ToString("N2");
            lblDeducciones.Text = "Total deducciones: C$ " + totalDeducciones.ToString("N2");
            lblSalarioNeto.Text = "Salario neto: C$ " + salarioNeto.ToString("N2");
        }

        private decimal CalcularIR(decimal salarioBase)
        {
            decimal salarioAnual = salarioBase * 12;
            decimal irAnual = 0;

            if (salarioAnual <= 100000)
            {
                irAnual = 0;
            }
            else if (salarioAnual <= 200000)
            {
                irAnual = (salarioAnual - 100000) * 0.15m;
            }
            else if (salarioAnual <= 350000)
            {
                irAnual = 15000 + ((salarioAnual - 200000) * 0.20m);
            }
            else if (salarioAnual <= 500000)
            {
                irAnual = 45000 + ((salarioAnual - 350000) * 0.25m);
            }
            else
            {
                irAnual = 82500 + ((salarioAnual - 500000) * 0.30m);
            }

            return irAnual / 12;
        }

        private async Task GuardarNomina()
        {
            try
            {
                CalcularNomina();

                if (salarioBruto <= 0 || salarioNeto <= 0)
                {
                    MessageBox.Show("Primero debe calcular la nomina.");
                    return;
                }

                decimal horasExtras;
                decimal bonificaciones;
                decimal otrasDeducciones;

                if (!decimal.TryParse(txtHorasExtras.Text.Trim(), out horasExtras))
                {
                    MessageBox.Show("Las horas extras deben ser un numero.");
                    return;
                }

                if (!decimal.TryParse(txtBonificaciones.Text.Trim(), out bonificaciones))
                {
                    MessageBox.Show("Las bonificaciones deben ser un numero.");
                    return;
                }

                if (!decimal.TryParse(txtOtrasDeducciones.Text.Trim(), out otrasDeducciones))
                {
                    MessageBox.Show("Las otras deducciones deben ser un numero.");
                    return;
                }

                object nomina = new
                {
                    idEmpleado = idEmpleado,
                    fechaPago = DateTime.Now.ToString("yyyy-MM-dd"),
                    salarioBase = salarioMensual,
                    horasExtras = horasExtras,
                    bonificaciones = bonificaciones,
                    deducciones = totalDeducciones,
                    inss = inss,
                    ir = ir,
                    otrasDeducciones = otrasDeducciones,
                    salarioBruto = salarioBruto,
                    salarioNeto = salarioNeto
                };

                string json = serializer.Serialize(nomina);
                HttpContent contenido = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage respuesta = await cliente.PostAsync(ApiNominas, contenido);
                string detalle = await respuesta.Content.ReadAsStringAsync();

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show("Nomina guardada correctamente.");
                }
                else
                {
                    MessageBox.Show(
                        "Error al guardar nomina." +
                        "\nCodigo: " + (int)respuesta.StatusCode +
                        "\nEstado: " + respuesta.ReasonPhrase +
                        "\nDetalle: " + detalle
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar nomina: " + ex.Message);
            }
        }

        private Label CrearInfo(Control contenedor, string texto, int x, int y, int ancho)
        {
            Label label = new Label
            {
                Text = texto,
                Location = new Point(x, y),
                Width = ancho,
                Height = 24,
                ForeColor = colorTexto,
                BackColor = colorPanel,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            contenedor.Controls.Add(label);
            return label;
        }

        private Label CrearResultado(Control contenedor, string texto, int x, int y)
        {
            Label label = new Label
            {
                Text = texto,
                Location = new Point(x, y),
                Width = 270,
                Height = 25,
                ForeColor = colorTexto,
                BackColor = colorPanelClaro,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };

            contenedor.Controls.Add(label);
            return label;
        }

        private void CrearLabel(Control contenedor, string texto, int x, int y)
        {
            Label label = new Label
            {
                Text = texto,
                Location = new Point(x, y + 5),
                Width = 170,
                ForeColor = colorTextoSuave,
                BackColor = colorPanel,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };

            contenedor.Controls.Add(label);
        }

        private TextBox CrearTextBox(Control contenedor, int x, int y)
        {
            TextBox textBox = new TextBox
            {
                Location = new Point(x, y),
                Width = 190,
                BackColor = colorPanelClaro,
                ForeColor = colorTexto,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };

            contenedor.Controls.Add(textBox);
            return textBox;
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



}