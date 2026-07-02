using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace NominaWinForms
{
    public partial class Form1 : Form
    {
        private readonly HttpClient cliente = new HttpClient();
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

        private const string ApiBase = "http://localhost:5199/api/Empleados";

        private TextBox txtId, txtCodigo, txtNombres, txtApellidos, txtCedula, txtTelefono, txtDireccion, txtUsuario, txtSalario;
        private ComboBox cboCargo, cboDepartamento;
        private DateTimePicker dtpFechaIngreso;
        private CheckBox chkEstado;
        private DataGridView dgvEmpleados;
        private Button btnCargar, btnGuardar, btnEditar, btnInactivar, btnLimpiar, btnNomina;

        private readonly Color colorFondo = Color.FromArgb(18, 22, 33);
        private readonly Color colorPanel = Color.FromArgb(24, 30, 46);
        private readonly Color colorPanelClaro = Color.FromArgb(32, 40, 60);
        private readonly Color colorPrimario = Color.FromArgb(92, 106, 255);
        private readonly Color colorSecundario = Color.FromArgb(0, 188, 212);
        private readonly Color colorTexto = Color.White;
        private readonly Color colorTextoSuave = Color.FromArgb(190, 198, 220);

        public Form1()
        {
            InitializeComponent();
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            Text = "Sistema de Nomina - Empleados";
            Width = 1250;
            Height = 720;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = colorFondo;
            Font = new Font("Segoe UI", 9F);
            Controls.Clear();

            SplitContainer separador = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                BackColor = colorFondo,
                SplitterWidth = 3
            };

            Controls.Add(separador);
            separador.SplitterDistance = 390;

            Panel panelFormulario = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = colorPanel,
                Padding = new Padding(22)
            };
            separador.Panel1.Controls.Add(panelFormulario);

            Label titulo = new Label
            {
                Text = "Gestion de Empleados",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = colorTexto,
                Location = new Point(22, 18),
                AutoSize = true
            };
            panelFormulario.Controls.Add(titulo);

            Label subtitulo = new Label
            {
                Text = "Registro, edicion e inactivacion de empleados",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = colorTextoSuave,
                Location = new Point(24, 58),
                AutoSize = true
            };
            panelFormulario.Controls.Add(subtitulo);

            int x1 = 25;
            int x2 = 165;
            int y = 100;
            int salto = 35;

            CrearLabel(panelFormulario, "Id automatico:", x1, y);
            txtId = CrearTextBox(panelFormulario, x2, y);
            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(45, 52, 72);
            y += salto;

            CrearLabel(panelFormulario, "Codigo:", x1, y);
            txtCodigo = CrearTextBox(panelFormulario, x2, y);
            y += salto;

            CrearLabel(panelFormulario, "Nombres:", x1, y);
            txtNombres = CrearTextBox(panelFormulario, x2, y);
            y += salto;

            CrearLabel(panelFormulario, "Apellidos:", x1, y);
            txtApellidos = CrearTextBox(panelFormulario, x2, y);
            y += salto;

            CrearLabel(panelFormulario, "Cedula:", x1, y);
            txtCedula = CrearTextBox(panelFormulario, x2, y);
            y += salto;

            CrearLabel(panelFormulario, "Telefono:", x1, y);
            txtTelefono = CrearTextBox(panelFormulario, x2, y);
            y += salto;

            CrearLabel(panelFormulario, "Direccion:", x1, y);
            txtDireccion = CrearTextBox(panelFormulario, x2, y);
            y += salto;

            CrearLabel(panelFormulario, "Usuario:", x1, y);
            txtUsuario = CrearTextBox(panelFormulario, x2, y);
            y += salto;

            CrearLabel(panelFormulario, "Cargo:", x1, y);
            cboCargo = CrearComboBox(panelFormulario, x2, y);
            y += salto;

            CrearLabel(panelFormulario, "Departamento:", x1, y);
            cboDepartamento = CrearComboBox(panelFormulario, x2, y);
            y += salto;

            CrearLabel(panelFormulario, "Fecha ingreso:", x1, y);
            dtpFechaIngreso = new DateTimePicker
            {
                Location = new Point(x2, y),
                Width = 180,
                Format = DateTimePickerFormat.Short,
                CalendarForeColor = colorTexto,
                CalendarMonthBackground = colorPanelClaro
            };
            panelFormulario.Controls.Add(dtpFechaIngreso);
            y += salto;

            CrearLabel(panelFormulario, "Salario:", x1, y);
            txtSalario = CrearTextBox(panelFormulario, x2, y);
            y += salto;

            chkEstado = new CheckBox
            {
                Text = "Empleado activo",

                Location = new Point(x2, y + 2),
                Checked = true,
                AutoSize = true,
                ForeColor = colorTexto,
                BackColor = colorPanel
            };
            panelFormulario.Controls.Add(chkEstado);
            y += salto;

            CargarCombos();

            btnCargar = CrearBoton(panelFormulario, "Cargar", 25, y + 12, colorSecundario);
            btnCargar.Click += async (s, e) => await CargarEmpleados();

            btnGuardar = CrearBoton(panelFormulario, "Registrar", 125, y + 12, colorPrimario);
            btnGuardar.Click += async (s, e) => await GuardarEmpleado();

            btnEditar = CrearBoton(panelFormulario, "Editar", 245, y + 12, Color.FromArgb(123, 97, 255));
            btnEditar.Click += async (s, e) => await EditarEmpleado();

            btnInactivar = CrearBoton(panelFormulario, "Inactivar", 25, y + 58, Color.FromArgb(229, 76, 95));
            btnInactivar.Width = 105;
            btnInactivar.Click += async (s, e) => await InactivarEmpleado();

            btnLimpiar = CrearBoton(panelFormulario, "Limpiar", 140, y + 58, Color.FromArgb(72, 83, 110));
            btnLimpiar.Click += (s, e) => LimpiarCampos();

            btnNomina = CrearBoton(panelFormulario, "Nomina", 245, y + 58, Color.FromArgb(0, 150, 136));
            btnNomina.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    MessageBox.Show("Seleccione un empleado de la tabla para calcular su nomina.");
                    return;
                }

                FrmNomina frmNomina = new FrmNomina(int.Parse(txtId.Text));
                frmNomina.Show();
            };

            Panel panelTabla = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = colorFondo,
                Padding = new Padding(18)
            };
            separador.Panel2.Controls.Add(panelTabla);

            Label tituloTabla = new Label
            {
                Text = "Listado de Empleados",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = colorTexto,
                BackColor = colorFondo
            };
            panelTabla.Controls.Add(tituloTabla);

            dgvEmpleados = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = colorPanel,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(55, 65, 90),
                EnableHeadersVisualStyles = false,
                RowHeadersVisible = false
            };

            dgvEmpleados.ColumnHeadersDefaultCellStyle.BackColor = colorPrimario;
            dgvEmpleados.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEmpleados.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvEmpleados.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvEmpleados.ColumnHeadersHeight = 36;

            dgvEmpleados.DefaultCellStyle.BackColor = colorPanelClaro;
            dgvEmpleados.DefaultCellStyle.ForeColor = colorTexto;
            dgvEmpleados.DefaultCellStyle.SelectionBackColor = colorSecundario;
            dgvEmpleados.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvEmpleados.DefaultCellStyle.Font = new Font("Segoe UI", 9);

            dgvEmpleados.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(38, 47, 70);
            dgvEmpleados.RowTemplate.Height = 30;

            dgvEmpleados.CellClick += dgvEmpleados_CellClick;
            panelTabla.Controls.Add(dgvEmpleados);
            dgvEmpleados.BringToFront();
        }

        private void CargarCombos()
        {
            cboCargo.DataSource = new List<OpcionCombo>
            {
                new OpcionCombo { Id = 1, Nombre = "Gerente" },
                new OpcionCombo { Id = 2, Nombre = "Contador" },
                new OpcionCombo { Id = 3, Nombre = "Auxiliar Administrativo" },
                new OpcionCombo { Id = 4, Nombre = "Vendedor" },
                new OpcionCombo { Id = 5, Nombre = "Operario" },
                new OpcionCombo { Id = 22, Nombre = "Programador" },
                new OpcionCombo { Id = 23, Nombre = "Ingeniero de Sistemas" },
                new OpcionCombo { Id = 24, Nombre = "Administrador" },
                new OpcionCombo { Id = 25, Nombre = "Desarrollador Full Stack" },
                new OpcionCombo { Id = 26, Nombre = "Desarrollador Backend" },
                new OpcionCombo { Id = 27, Nombre = "Desarrollador Frontend" },
                new OpcionCombo { Id = 28, Nombre = "Arquitecto de Software" },
                new OpcionCombo { Id = 29, Nombre = "Ingeniero Civil" }
            };
            cboCargo.DisplayMember = "Nombre";
            cboCargo.ValueMember = "Id";

            cboDepartamento.DataSource = new List<OpcionCombo>
            {
                new OpcionCombo { Id = 1, Nombre = "Administracion" },
                new OpcionCombo { Id = 2, Nombre = "Recursos Humanos" },
                new OpcionCombo { Id = 3, Nombre = "Contabilidad" },
                new OpcionCombo { Id = 4, Nombre = "Ventas" },
                new OpcionCombo { Id = 5, Nombre = "Operaciones" },
                new OpcionCombo { Id = 6, Nombre = "Tecnologia" },
                new OpcionCombo { Id = 7, Nombre = "Desarrollo de Software" },
                new OpcionCombo { Id = 8, Nombre = "Infraestructura" },
                new OpcionCombo { Id = 9, Nombre = "Proyectos" },
                new OpcionCombo { Id = 10, Nombre = "Ingenieria" }
            };
            cboDepartamento.DisplayMember = "Nombre";
            cboDepartamento.ValueMember = "Id";
        }

        private Button CrearBoton(Control contenedor, string texto, int x, int y, Color color)
        {
            Button boton = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Width = 95,
                Height = 36,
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

        private void CrearLabel(Control contenedor, string texto, int x, int y)
        {
            Label label = new Label
            {
                Text = texto,
                Location = new Point(x, y + 5),
                Width = 135,
                ForeColor = colorTextoSuave,
                BackColor = colorPanel,
                Font = new Font("Segoe UI", 9, FontStyle.Regular)
            };

            contenedor.Controls.Add(label);
        }

        private TextBox CrearTextBox(Control contenedor, int x, int y)
        {
            TextBox textBox = new TextBox
            {
                Location = new Point(x, y),
                Width = 180,
                BackColor = colorPanelClaro,
                ForeColor = colorTexto,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9)
            };

            contenedor.Controls.Add(textBox);
            return textBox;
        }

        private ComboBox CrearComboBox(Control contenedor, int x, int y)
        {
            ComboBox combo = new ComboBox
            {
                Location = new Point(x, y),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = colorPanelClaro,
                ForeColor = colorTexto,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };

            contenedor.Controls.Add(combo);
            return combo;
        }

        private async Task CargarEmpleados()
        {
            try
            {
                string json = await cliente.GetStringAsync(ApiBase);
                List<EmpleadoVista> empleados = serializer.Deserialize<List<EmpleadoVista>>(json);

                dgvEmpleados.DataSource = empleados;
                AjustarColumnas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message);
            }
        }

        private void AjustarColumnas()
        {
            if (dgvEmpleados.Columns.Count == 0) return;

            dgvEmpleados.Columns["idEmpleado"].HeaderText = "ID";
            dgvEmpleados.Columns["codigoEmpleado"].HeaderText = "Codigo";
            dgvEmpleados.Columns["nombreCompleto"].HeaderText = "Nombre completo";
            dgvEmpleados.Columns["cedula"].HeaderText = "Cedula";
            dgvEmpleados.Columns["usuario"].HeaderText = "Usuario";
            dgvEmpleados.Columns["cargo"].HeaderText = "Cargo";
            dgvEmpleados.Columns["departamento"].HeaderText = "Departamento";
            dgvEmpleados.Columns["fechaIngreso"].HeaderText = "Fecha ingreso";
            dgvEmpleados.Columns["salarioMensual"].HeaderText = "Salario";
            dgvEmpleados.Columns["estado"].HeaderText = "Activo";

            dgvEmpleados.Columns["idEmpleado"].Width = 60;
            dgvEmpleados.Columns["codigoEmpleado"].Width = 105;
            dgvEmpleados.Columns["nombreCompleto"].Width = 180;
            dgvEmpleados.Columns["cedula"].Width = 150;
            dgvEmpleados.Columns["usuario"].Width = 120;
            dgvEmpleados.Columns["cargo"].Width = 180;
            dgvEmpleados.Columns["departamento"].Width = 185;
            dgvEmpleados.Columns["fechaIngreso"].Width = 130;
            dgvEmpleados.Columns["salarioMensual"].Width = 115;
            dgvEmpleados.Columns["estado"].Width = 75;
        }

        private async void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow fila = dgvEmpleados.Rows[e.RowIndex];
                int idEmpleado = Convert.ToInt32(fila.Cells["idEmpleado"].Value);

                string json = await cliente.GetStringAsync(ApiBase + "/" + idEmpleado);
                Empleado empleado = serializer.Deserialize<Empleado>(json);

                txtId.Text = empleado.idEmpleado.ToString();
                txtCodigo.Text = empleado.codigoEmpleado ?? "";
                txtNombres.Text = empleado.nombres ?? "";
                txtApellidos.Text = empleado.apellidos ?? "";
                txtCedula.Text = empleado.cedula ?? "";
                txtTelefono.Text = empleado.telefono ?? "";
                txtDireccion.Text = empleado.direccion ?? "";
                txtUsuario.Text = empleado.usuario ?? "";

                cboCargo.SelectedValue = empleado.idCargo;
                cboDepartamento.SelectedValue = empleado.idDepartamento;

                DateTime fecha;
                dtpFechaIngreso.Value = DateTime.TryParse(empleado.fechaIngreso, out fecha) ? fecha : DateTime.Now;

                txtSalario.Text = empleado.salarioMensual.ToString();
                chkEstado.Checked = empleado.estado;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener empleado completo: " + ex.Message);
            }
        }

        private async Task GuardarEmpleado()
        {
            try
            {
                if (!ValidarCampos()) return;
                if (ExisteDuplicadoVisible()) return;

                object empleado = ObtenerEmpleadoDesdeFormulario();
                string json = serializer.Serialize(empleado);

                HttpContent contenido = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage respuesta = await cliente.PostAsync(ApiBase, contenido);

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show("Empleado registrado correctamente.");
                    LimpiarCampos();
                    await CargarEmpleados();
                }
                else
                {
                    await MostrarErrorApi("registrar", respuesta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar empleado: " + ex.Message);
            }
        }

        private async Task EditarEmpleado()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    MessageBox.Show("Seleccione un empleado de la tabla.");
                    return;
                }

                if (!ValidarCampos()) return;
                if (ExisteDuplicadoVisible()) return;

                object empleado = ObtenerEmpleadoDesdeFormulario();
                string json = serializer.Serialize(empleado);

                HttpContent contenido = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage respuesta = await cliente.PutAsync(ApiBase + "/" + txtId.Text, contenido);

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show("Empleado actualizado correctamente.");
                    LimpiarCampos();
                    await CargarEmpleados();
                }
                else
                {
                    await MostrarErrorApi("editar", respuesta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar empleado: " + ex.Message);
            }
        }

        private async Task InactivarEmpleado()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    MessageBox.Show("Seleccione un empleado de la tabla.");
                    return;
                }

                DialogResult confirmacion = MessageBox.Show(
                    "Desea inactivar este empleado?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacion != DialogResult.Yes) return;

                HttpResponseMessage respuesta = await cliente.DeleteAsync(ApiBase + "/" + txtId.Text);

                if (respuesta.IsSuccessStatusCode)
                {
                    MessageBox.Show("Empleado inactivado correctamente.");
                    LimpiarCampos();
                    await CargarEmpleados();
                }
                else
                {
                    await MostrarErrorApi("inactivar", respuesta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inactivar empleado: " + ex.Message);
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("El codigo del empleado es obligatorio.");
                return false;
            }

            if (!Regex.IsMatch(txtCodigo.Text.Trim(), @"^[A-Za-z0-9]{3,10}$"))
            {
                MessageBox.Show("El codigo debe tener entre 3 y 10 caracteres, solo letras y numeros. Ejemplo: EMP010");
                return false;
            }

            if (!TextoValido(txtNombres.Text))
            {
                MessageBox.Show("Los nombres son obligatorios y no deben contener numeros.");
                return false;
            }

            if (!TextoValido(txtApellidos.Text))
            {
                MessageBox.Show("Los apellidos son obligatorios y no deben contener numeros.");
                return false;
            }

            if (!Regex.IsMatch(txtCedula.Text.Trim().ToUpper(), @"^\d{3}-\d{6}-\d{4}[A-Z]$"))
            {
                MessageBox.Show("La cedula debe tener el formato nicaraguense: 001-010190-1234A");
                return false;
            }

            string telefonoLimpio = LimpiarTelefono(txtTelefono.Text);
            if (!string.IsNullOrWhiteSpace(telefonoLimpio) && !Regex.IsMatch(telefonoLimpio, @"^\d{8}$"))
            {
                MessageBox.Show("El telefono debe tener exactamente 8 digitos. Ejemplo: 88881234 o 8888-1234");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("El usuario es obligatorio.");
                return false;
            }

            if (!Regex.IsMatch(txtUsuario.Text.Trim(), @"^[A-Za-z0-9_]{3,20}$"))
            {
                MessageBox.Show("El usuario debe tener entre 3 y 20 caracteres, sin espacios. Ejemplo: cmendez");
                return false;
            }

            if (cboCargo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cargo.");
                return false;
            }

            if (cboDepartamento.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un departamento.");
                return false;
            }

            decimal salario;
            if (!decimal.TryParse(txtSalario.Text.Trim(), out salario))
            {
                MessageBox.Show("El salario debe ser un numero.");
                return false;
            }

            if (salario <= 0)
            {
                MessageBox.Show("El salario debe ser mayor que 0.");
                return false;
            }

            if (dtpFechaIngreso.Value.Date > DateTime.Now.Date)
            {
                MessageBox.Show("La fecha de ingreso no puede ser futura.");
                return false;
            }

            return true;
        }

        private bool TextoValido(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return false;
            return Regex.IsMatch(texto.Trim(), @"^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$");
        }

        private string LimpiarTelefono(string telefono)
        {
            return telefono.Trim().Replace("-", "").Replace(" ", "");
        }

        private bool ExisteDuplicadoVisible()
        {
            if (dgvEmpleados.DataSource == null) return false;

            string idActual = txtId.Text.Trim();
            string codigo = txtCodigo.Text.Trim().ToUpper();
            string cedula = txtCedula.Text.Trim().ToUpper();
            string usuario = txtUsuario.Text.Trim().ToLower();

            foreach (DataGridViewRow fila in dgvEmpleados.Rows)
            {
                if (fila.IsNewRow) continue;

                string idFila = Convert.ToString(fila.Cells["idEmpleado"].Value);
                if (!string.IsNullOrWhiteSpace(idActual) && idFila == idActual) continue;

                string codigoFila = Convert.ToString(fila.Cells["codigoEmpleado"].Value).Trim().ToUpper();
                string cedulaFila = Convert.ToString(fila.Cells["cedula"].Value).Trim().ToUpper();
                string usuarioFila = Convert.ToString(fila.Cells["usuario"].Value).Trim().ToLower();

                if (codigoFila == codigo)
                {
                    MessageBox.Show("Ya existe un empleado con ese codigo.");
                    return true;
                }

                if (cedulaFila == cedula)
                {
                    MessageBox.Show("Ya existe un empleado con esa cedula.");
                    return true;
                }

                if (usuarioFila == usuario)
                {
                    MessageBox.Show("Ya existe un empleado con ese usuario.");
                    return true;
                }
            }

            return false;
        }

        private object ObtenerEmpleadoDesdeFormulario()
        {
            return new
            {
                idEmpleado = string.IsNullOrWhiteSpace(txtId.Text) ? 0 : int.Parse(txtId.Text),
                codigoEmpleado = txtCodigo.Text.Trim().ToUpper(),
                nombres = NormalizarTexto(txtNombres.Text),
                apellidos = NormalizarTexto(txtApellidos.Text),
                cedula = txtCedula.Text.Trim().ToUpper(),
                telefono = LimpiarTelefono(txtTelefono.Text),
                direccion = txtDireccion.Text.Trim(),
                usuario = txtUsuario.Text.Trim(),
                idCargo = Convert.ToInt32(cboCargo.SelectedValue),
                idDepartamento = Convert.ToInt32(cboDepartamento.SelectedValue),
                fechaIngreso = dtpFechaIngreso.Value.ToString("yyyy-MM-dd"),
                salarioMensual = decimal.Parse(txtSalario.Text.Trim()),
                estado = chkEstado.Checked
            };
        }

        private string NormalizarTexto(string texto)
        {
            return Regex.Replace(texto.Trim(), @"\s+", " ");
        }

        private async Task MostrarErrorApi(string accion, HttpResponseMessage respuesta)
        {
            string error = await respuesta.Content.ReadAsStringAsync();

            if (error.Contains("duplicate") || error.Contains("2627") || error.Contains("2601"))
            {
                MessageBox.Show("No se pudo " + accion + ". El codigo, cedula o usuario ya existe.");
                return;
            }

            if (error.Contains("FOREIGN KEY") || error.Contains("conflicted"))
            {
                MessageBox.Show("No se pudo " + accion + ". El cargo o departamento seleccionado no existe en la base de datos.");
                return;
            }

            MessageBox.Show("Error al " + accion + ": " + error);
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtCodigo.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            txtUsuario.Clear();
            txtSalario.Clear();

            if (cboCargo.Items.Count > 0) cboCargo.SelectedIndex = 0;
            if (cboDepartamento.Items.Count > 0) cboDepartamento.SelectedIndex = 0;

            dtpFechaIngreso.Value = DateTime.Now;
            chkEstado.Checked = true;
        }
    }

    public class OpcionCombo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
    }

    public class EmpleadoVista
    {
        public int idEmpleado { get; set; }
        public string codigoEmpleado { get; set; }
        public string nombreCompleto { get; set; }
        public string cedula { get; set; }
        public string usuario { get; set; }
        public string cargo { get; set; }
        public string departamento { get; set; }
        public string fechaIngreso { get; set; }
        public decimal salarioMensual { get; set; }
        public bool estado { get; set; }
    }

    public class Empleado
    {
        public int idEmpleado { get; set; }
        public string codigoEmpleado { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string cedula { get; set; }
        public string telefono { get; set; }
        public string direccion { get; set; }
        public string usuario { get; set; }
        public int idCargo { get; set; }
        public int idDepartamento { get; set; }
        public string fechaIngreso { get; set; }
        public decimal salarioMensual { get; set; }
        public bool estado { get; set; }
    }
}