using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PrestamosBiblioteca
{
    public class frmPrestamos : Form
    {
       
        private TextBox txtEstudiante = new();
        private TextBox txtCodigo = new();
        private TextBox txtTitulo = new();
        private DateTimePicker dtpPrestamo = new();
        private TextBox txtDias = new();
        private TextBox txtFechaLimite = new();
        private DateTimePicker dtpDevolucion = new();
        private TextBox txtRetraso = new();
        private TextBox txtMora = new();
        private TextBox txtMoraAcumulada = new();
        private Button btnPrestar = new();
        private Button btnDevolver = new();
        private Button btnSalir = new();
        private ErrorProvider errorProvider = new();

      
        private bool prestamoActivo = false;
        private DateTime fechaLimite;
        private decimal moraAcumulada = 0m;
        private const decimal TARIFA_MORA = 25m;

        public frmPrestamos()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Sistema de Préstamos de Biblioteca";
            Name = "frmPrestamos";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(900, 650);
            MinimumSize = new Size(916, 689);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            var encabezado = new Label
            {
                Text = "PRÉSTAMOS DE BIBLIOTECA",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 55, 80),
                AutoSize = true,
                Location = new Point(28, 20)
            };
            Controls.Add(encabezado);

            var subtitulo = new Label
            {
                Text = "Registro de libros, devoluciones y control de mora",
                ForeColor = Color.FromArgb(90, 100, 110),
                AutoSize = true,
                Location = new Point(31, 58)
            };
            Controls.Add(subtitulo);

            var grpPrestamo = new GroupBox
            {
                Text = "Datos del préstamo",
                Location = new Point(28, 100),
                Size = new Size(844, 245),
                ForeColor = Color.FromArgb(31, 55, 80),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            Controls.Add(grpPrestamo);

            AddLabel(grpPrestamo, "Nombre del estudiante:", 22, 35);
            txtEstudiante = AddTextBox(grpPrestamo, "txtEstudiante", 22, 60, 360);

            AddLabel(grpPrestamo, "Código del libro (4 dígitos):", 430, 35);
            txtCodigo = AddTextBox(grpPrestamo, "txtCodigo", 430, 60, 360);

            AddLabel(grpPrestamo, "Título del libro:", 22, 105);
            txtTitulo = AddTextBox(grpPrestamo, "txtTitulo", 22, 130, 360);

            AddLabel(grpPrestamo, "Fecha del préstamo:", 430, 105);
            dtpPrestamo = AddDatePicker(grpPrestamo, "dtpPrestamo", 430, 130, 200);

            AddLabel(grpPrestamo, "Cantidad de días (1 a 15):", 22, 175);
            txtDias = AddTextBox(grpPrestamo, "txtDias", 22, 200, 160);

            AddLabel(grpPrestamo, "Fecha límite:", 430, 175);
            txtFechaLimite = AddTextBox(grpPrestamo, "txtFechaLimite", 430, 200, 200);
            txtFechaLimite.ReadOnly = true;
            txtFechaLimite.BackColor = Color.FromArgb(235, 239, 243);

            var grpDevolucion = new GroupBox
            {
                Text = "Datos de la devolución",
                Location = new Point(28, 365),
                Size = new Size(844, 145),
                ForeColor = Color.FromArgb(31, 55, 80),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            Controls.Add(grpDevolucion);

            AddLabel(grpDevolucion, "Fecha de devolución:", 22, 35);
            dtpDevolucion = AddDatePicker(grpDevolucion, "dtpDevolucion", 22, 62, 220);

            AddLabel(grpDevolucion, "Días de retraso:", 285, 35);
            txtRetraso = AddTextBox(grpDevolucion, "txtRetraso", 285, 62, 150);
            txtRetraso.ReadOnly = true;
            txtRetraso.BackColor = Color.FromArgb(235, 239, 243);

            AddLabel(grpDevolucion, "Mora a pagar:", 485, 35);
            txtMora = AddTextBox(grpDevolucion, "txtMora", 485, 62, 150);
            txtMora.ReadOnly = true;
            txtMora.BackColor = Color.FromArgb(235, 239, 243);

            AddLabel(grpDevolucion, "Mora acumulada:", 22, 95);
            txtMoraAcumulada = AddTextBox(grpDevolucion, "txtMoraAcumulada", 155, 91, 200);
            txtMoraAcumulada.ReadOnly = true;
            txtMoraAcumulada.BackColor = Color.FromArgb(235, 239, 243);
            txtMoraAcumulada.Text = FormatearDinero(moraAcumulada);

            btnPrestar = CrearBoton("PRESTAR", "btnPrestar", 28, 540, Color.FromArgb(36, 112, 160));
            btnDevolver = CrearBoton("DEVOLVER", "btnDevolver", 235, 540, Color.FromArgb(39, 130, 94));
            btnSalir = CrearBoton("SALIR", "btnSalir", 690, 540, Color.FromArgb(170, 65, 65));
            btnDevolver.Enabled = false;
            Controls.AddRange(new Control[] { btnPrestar, btnDevolver, btnSalir });

            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            btnPrestar.Click += btnPrestar_Click;
            btnDevolver.Click += btnDevolver_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void AddLabel(Control parent, string texto, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(55, 65, 75)
            });
        }

        private TextBox AddTextBox(Control parent, string nombre, int x, int y, int ancho)
        {
            var control = new TextBox
            {
                Name = nombre,
                Location = new Point(x, y),
                Size = new Size(ancho, 29),
                Font = new Font("Segoe UI", 10F)
            };
            parent.Controls.Add(control);
            return control;
        }

        private DateTimePicker AddDatePicker(Control parent, string nombre, int x, int y, int ancho)
        {
            var control = new DateTimePicker
            {
                Name = nombre,
                Location = new Point(x, y),
                Size = new Size(ancho, 29),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 10F)
            };
            parent.Controls.Add(control);
            return control;
        }

        private Button CrearBoton(string texto, string nombre, int x, int y, Color color)
        {
            return new Button
            {
                Name = nombre,
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(175, 43),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private bool ValidarDatosPrestamo()
        {
            errorProvider.Clear();
            bool valido = true;

            string nombre = txtEstudiante.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre) ||
                !Regex.IsMatch(nombre, @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$"))
            {
                errorProvider.SetError(txtEstudiante,
                    "Escriba un nombre válido, sin números ni símbolos.");
                valido = false;
            }

            if (!Regex.IsMatch(txtCodigo.Text.Trim(), @"^\d{4}$"))
            {
                errorProvider.SetError(txtCodigo,
                    "El código debe contener exactamente cuatro dígitos.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                errorProvider.SetError(txtTitulo, "El título del libro es obligatorio.");
                valido = false;
            }

            if (!int.TryParse(txtDias.Text.Trim(), out int dias) || dias < 1 || dias > 15)
            {
                errorProvider.SetError(txtDias,
                    "Introduzca un número entero entre 1 y 15.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos inválidos. Revise los mensajes indicados en el formulario.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return valido;
        }

        private void btnPrestar_Click(object? sender, EventArgs e)
        {
            if (prestamoActivo)
                return;

            if (!ValidarDatosPrestamo())
                return;

            int diasPrestados = int.Parse(txtDias.Text.Trim());
            fechaLimite = dtpPrestamo.Value.Date.AddDays(diasPrestados);

            txtFechaLimite.Text = fechaLimite.ToString("dd/MM/yyyy");
            dtpDevolucion.MinDate = dtpPrestamo.Value.Date;
            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
                dtpDevolucion.Value = dtpPrestamo.Value.Date;

            prestamoActivo = true;
            CambiarEstadoCampos(false);
            btnPrestar.Enabled = false;
            btnDevolver.Enabled = true;

           
            txtRetraso.Clear();
            txtMora.Clear();

            MessageBox.Show(
                "Préstamo registrado correctamente.\nFecha límite: " +
                fechaLimite.ToString("dd/MM/yyyy"),
                "Préstamo registrado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnDevolver_Click(object? sender, EventArgs e)
        {
            if (!prestamoActivo)
            {
                MessageBox.Show(
                    "No existe un préstamo registrado para devolver.",
                    "Préstamo no encontrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
            {
                errorProvider.SetError(dtpDevolucion,
                    "La devolución no puede ser anterior al préstamo.");
                MessageBox.Show(
                    "La fecha de devolución no puede ser anterior a la fecha del préstamo.",
                    "Fecha inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            errorProvider.SetError(dtpDevolucion, "");

            int diasRetraso = Math.Max(0, (dtpDevolucion.Value.Date - fechaLimite.Date).Days);
            decimal mora = diasRetraso * TARIFA_MORA;

            if (diasRetraso > 0)
            {
                MessageBox.Show(
                    "El libro se está entregando con " + diasRetraso +
                    " día(s) de retraso. Se aplicará una mora.",
                    "Advertencia de retraso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Confirma la devolución del libro?",
                "Confirmar devolución",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            
            moraAcumulada += mora;

            txtRetraso.Text = diasRetraso.ToString();
            txtMora.Text = FormatearDinero(mora);
            txtMoraAcumulada.Text = FormatearDinero(moraAcumulada);

            MessageBox.Show(
                "Devolución registrada.\nDías de retraso: " + diasRetraso +
                "\nMora a pagar: " + FormatearDinero(mora) +
                "\nMora acumulada: " + FormatearDinero(moraAcumulada),
                "Resultado de la devolución",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            prestamoActivo = false;
            LimpiarPrestamoYDesbloquear();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir del programa?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
        }

        private void CambiarEstadoCampos(bool habilitados)
        {
            txtEstudiante.Enabled = habilitados;
            txtCodigo.Enabled = habilitados;
            txtTitulo.Enabled = habilitados;
            dtpPrestamo.Enabled = habilitados;
            txtDias.Enabled = habilitados;
            dtpDevolucion.Enabled = !habilitados;
        }

        private void LimpiarPrestamoYDesbloquear()
        {
            txtEstudiante.Clear();
            txtCodigo.Clear();
            txtTitulo.Clear();
            txtDias.Clear();
            txtFechaLimite.Clear();
            errorProvider.Clear();

            
            dtpDevolucion.MinDate = DateTimePicker.MinimumDateTime;
            dtpPrestamo.Value = DateTime.Today;
            dtpDevolucion.Value = DateTime.Today;

            CambiarEstadoCampos(true);
            btnPrestar.Enabled = true;
            btnDevolver.Enabled = false;

            
            txtEstudiante.Focus();
        }

        private string FormatearDinero(decimal cantidad)
        {
            return "RD$ " + cantidad.ToString("N2", CultureInfo.GetCultureInfo("es-DO"));
        }
    }
}
