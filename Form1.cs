
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ReservasHotel
{
    public partial class frmReservas : Form
    {
        // Variables acumuladoras
        int contadorReservas = 0;
        decimal acumuladorIngresos = 0;

        public frmReservas()
        {
            InitializeComponent();

            // Eventos
            this.Load += frmReservas_Load;
            btnRegistrar.Click += btnRegistrar_Click;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void frmReservas_Load(object sender, EventArgs e)
        {
            // Tipos de habitaciones
            cboTipo.Items.Clear();
            cboTipo.Items.Add("Sencilla");
            cboTipo.Items.Add("Doble");
            cboTipo.Items.Add("Suite");

            cboTipo.SelectedIndex = -1;

            btnRegistrar.Enabled = true;

            lblImporte.Text = "RD$ 0.00";
            lblItbis.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";
            lblResumen.Text = "Reservas: 0 | Ingresos: RD$ 0.00";
        }

        // Validar los campos
        private bool ValidarCampos()
        {
            bool valido = true;

            errorProvider1.Clear();

            // Validar huésped
            if (string.IsNullOrWhiteSpace(txtHuesped.Text) ||
                !Regex.IsMatch(txtHuesped.Text.Trim(), @"^[\p{L}\s]+$"))
            {
                errorProvider1.SetError(txtHuesped,
                    "Está vacío o contiene números o símbolos.");
                valido = false;
            }

            // Validar teléfono
            string telefono = Regex.Replace(txtTelefono.Text, @"\D", "");

            if (telefono.Length != 10 ||
                Regex.Replace(txtTelefono.Text, @"[\d-]", "").Length > 0)
            {
                errorProvider1.SetError(txtTelefono,
                    "El teléfono debe tener 10 dígitos.");
                valido = false;
            }

            // Validar habitación
            int habitacion;

            if (!int.TryParse(txtHabitacion.Text, out habitacion) ||
                habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(txtHabitacion,
                    "La habitación debe estar entre 101 y 120.");
                valido = false;
            }

            // Validar tipo
            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo,
                    "Seleccione un tipo de habitación.");
                valido = false;
            }

            // Validar noches
            int noches;

            if (!int.TryParse(txtNoches.Text, out noches) ||
                noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches,
                    "Las noches deben ser un entero entre 1 y 30.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos inválidos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return valido;
        }

        // Botón Registrar
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                return;
            }

            int noches = int.Parse(txtNoches.Text);

            // Confirmación de gerencia para más de 15 noches
            if (noches > 15)
            {
                DialogResult advertencia = MessageBox.Show(
                    "La estadía es de más de 15 noches. " +
                    "¿Tiene confirmación de gerencia?",
                    "Advertencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (advertencia != DialogResult.Yes)
                {
                    return;
                }
            }

            // Confirmar reserva
            DialogResult confirmar = MessageBox.Show(
                "¿Desea confirmar esta reserva?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
            {
                return;
            }

            // Obtener tarifa según tipo
            decimal tarifa = 0;

            switch (cboTipo.SelectedItem.ToString())
            {
                case "Sencilla":
                    tarifa = 2000;
                    break;

                case "Doble":
                    tarifa = 3200;
                    break;

                case "Suite":
                    tarifa = 5500;
                    break;
            }

            // Calcular importe
            decimal importe = tarifa * noches;

            // Descuento del 10% desde 5 noches
            if (noches >= 5)
            {
                importe = importe - (importe * 0.10m);
            }

            // Calcular ITBIS
            decimal itbis = importe * 0.18m;

            // Calcular total
            decimal total = importe + itbis;

            // Mostrar resultados
            lblImporte.Text = "RD$ " + importe.ToString("N2");
            lblItbis.Text = "RD$ " + itbis.ToString("N2");
            lblTotal.Text = "RD$ " + total.ToString("N2");

            // Actualizar acumuladores
            contadorReservas++;
            acumuladorIngresos += total;

            lblResumen.Text = "Reservas: " + contadorReservas +
                " | Ingresos: RD$ " +
                acumuladorIngresos.ToString("N2");

            // Desactivar botón Registrar
            btnRegistrar.Enabled = false;

            // Mensaje de información
            MessageBox.Show(
                "Reserva registrada correctamente.\n" +
                "Habitación: " + txtHabitacion.Text +
                "\nTotal: RD$ " + total.ToString("N2"),
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Botón Nueva reserva
        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();

            cboTipo.SelectedIndex = -1;

            errorProvider1.Clear();

            lblImporte.Text = "RD$ 0.00";
            lblItbis.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            // Activar nuevamente Registrar
            btnRegistrar.Enabled = true;

            txtHuesped.Focus();
        }

        // Botón Salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (salir == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void lblImporte_Click(object sender, EventArgs e)
        {

        }
    }
}
