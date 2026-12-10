using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WindowsFormsApp8
{
    public partial class Form1 : Form
    {
        // Contador de reservas y acumulador de ingresos (nivel de clase)
        int contador = 0;
        decimal acumulado = 0m;

        // Tarifas por noche (RD$)
        const decimal TARIFA_SENCILLA = 2000m;
        const decimal TARIFA_DOBLE = 3200m;
        const decimal TARIFA_SUITE = 5500m;

        const decimal DESCUENTO = 0.10m;  // 10 % desde 5 noches
        const decimal ITBIS = 0.18m;      // 18 % del importe

        public Form1()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------
        // EVENTO: Form1 -> Load
        // ---------------------------------------------------------
        private void Form1_Load(object sender, EventArgs e)
        {
            cboTipo.SelectedIndex = -1;
            LimpiarImporte();
            ActualizarResumen();
        }

        // ---------------------------------------------------------
        // EVENTO: btnRegistrar -> Click
        // ---------------------------------------------------------
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // 1. Validar con ErrorProvider
            if (!ValidarCampos())
            {
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int habitacion = int.Parse(txtHabitacion.Text.Trim());
            int noches = int.Parse(txtNoches.Text.Trim());

            // 2. Warning si la estadía supera 15 noches
            if (noches > 15)
            {
                DialogResult confirmar = MessageBox.Show(
                    "Estadía de más de 15 noches, que requiere confirmación de gerencia.\n¿Gerencia confirma la reserva?",
                    "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirmar == DialogResult.No)
                    return;
            }

            // 3. Calcular importe, ITBIS y total
            decimal tarifa = ObtenerTarifa(cboTipo.Text);
            decimal importe = tarifa * noches;

            if (noches >= 5)
                importe -= importe * DESCUENTO;

            decimal itbis = importe * ITBIS;
            decimal total = importe + itbis;

            // 4. Mostrar importe, ITBIS y total
            lblImporte.Text = "Importe: RD$ " + Formato(importe) +
                              "   ITBIS: RD$ " + Formato(itbis) +
                              "   Total: RD$ " + Formato(total);

            // 5. Actualizar contador y acumulador
            contador++;
            acumulado += total;
            ActualizarResumen();

            // 6. Desactivar el botón Registrar
            btnRegistrar.Enabled = false;

            // 7. Information: reserva registrada
            MessageBox.Show(
                "Reserva registrada.\nHabitación: " + habitacion +
                "\nTotal: RD$ " + Formato(total),
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------------------------------------------------------
        // EVENTO: btnNueva -> Click
        // ---------------------------------------------------------
        private void btnNueva_Click(object sender, EventArgs e)
        {
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();
            cboTipo.SelectedIndex = -1;

            errorProvider1.Clear();
            LimpiarImporte();

            // No se borran contador ni acumulado
            btnRegistrar.Enabled = true;
            txtHuesped.Focus();
        }

        // ---------------------------------------------------------
        // EVENTO: btnSalir -> Click
        // ---------------------------------------------------------
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea confirmar las reservas y salir?",
                "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                this.Close();
        }

        // ---------------------------------------------------------
        // MÉTODOS AUXILIARES (no son eventos)
        // ---------------------------------------------------------
        private bool ValidarCampos()
        {
            bool valido = true;
            errorProvider1.Clear();

            // txtHuesped: no vacío, solo letras y espacios
            string huesped = txtHuesped.Text.Trim();
            if (huesped == "" || !Regex.IsMatch(huesped, @"^[\p{L}]+(\s[\p{L}]+)*$"))
            {
                errorProvider1.SetError(txtHuesped, "Ingrese un nombre válido (solo letras).");
                valido = false;
            }

            // txtTelefono: 10 dígitos (se permiten guiones)
            string telefono = txtTelefono.Text.Trim();
            if (!Regex.IsMatch(telefono, @"^[0-9-]+$") || telefono.Replace("-", "").Length != 10)
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe tener 10 dígitos.");
                valido = false;
            }

            // txtHabitacion: entre 101 y 120
            int habitacion;
            if (!int.TryParse(txtHabitacion.Text.Trim(), out habitacion) ||
                habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(txtHabitacion, "La habitación debe estar entre 101 y 120.");
                valido = false;
            }

            // cboTipo: debe haber una opción seleccionada
            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Seleccione un tipo de habitación.");
                valido = false;
            }

            // txtNoches: entero entre 1 y 30
            int noches;
            if (!int.TryParse(txtNoches.Text.Trim(), out noches) ||
                noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Las noches deben ser un entero entre 1 y 30.");
                valido = false;
            }

            return valido;
        }

        private decimal ObtenerTarifa(string tipo)
        {
            switch (tipo)
            {
                case "Sencilla": return TARIFA_SENCILLA;
                case "Doble": return TARIFA_DOBLE;
                case "Suite": return TARIFA_SUITE;
                default: return 0m;
            }
        }

        private void ActualizarResumen()
        {
            lblResumen.Text = "Reservas: " + contador + "   Ingresos: RD$ " + Formato(acumulado);
        }

        private void LimpiarImporte()
        {
            lblImporte.Text = "Importe: RD$ 0.00   ITBIS: RD$ 0.00   Total: RD$ 0.00";
        }

        private string Formato(decimal valor)
        {
            return valor.ToString("N2", CultureInfo.InvariantCulture);
        }

        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}