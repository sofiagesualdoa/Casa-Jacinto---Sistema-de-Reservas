using System;
using System.Drawing;
using System.Windows.Forms;
using BE;
using BLL;

namespace CasaJacinto
{
    public class FormNuevaReserva : Form
    {
        private readonly BETemporada _temporada;
        private readonly int _departamento;
        private readonly BLLReserva _bllReserva = new();
        private readonly BLLCliente _bllCliente = new();

        private readonly DateTimePicker _dtpEntrada = new() { Format = DateTimePickerFormat.Short };
        private readonly DateTimePicker _dtpSalida = new() { Format = DateTimePickerFormat.Short };
        private readonly TextBox _txtDiasTotales = new() { ReadOnly = true, BackColor = Color.FromArgb(235, 238, 242) };
        private readonly NumericUpDown _numPrecioFinal = new() { Maximum = 100000000, DecimalPlaces = 2, ThousandsSeparator = true };
        private readonly NumericUpDown _numSena = new() { Maximum = 100000000, DecimalPlaces = 2, ThousandsSeparator = true };
        private readonly TextBox _txtDni = new();
        private readonly TextBox _txtNombreCliente = new() { ReadOnly = true, BackColor = Color.FromArgb(235, 238, 242) };

        public FormNuevaReserva(BETemporada temporada, int departamento, DateTime? fechaSugerida = null)
        {
            _temporada = temporada;
            _departamento = departamento;

            Text = $"Nuevo Alquiler - Temporada {temporada.Nombre} - Departamento {departamento}";
            Size = new Size(470, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            DateTime inicioDefault = fechaSugerida ?? new DateTime(temporada.AnioFin - 1, 12, 1);
            _dtpEntrada.Value = inicioDefault;
            _dtpSalida.Value = inicioDefault.AddDays(7);

            int y = 20;
            AgregarFila("Día de Entrada:", _dtpEntrada, ref y);
            AgregarFila("Día de Salida:", _dtpSalida, ref y);
            AgregarFila("Días Totales:", _txtDiasTotales, ref y);
            AgregarFila("Precio Final ($):", _numPrecioFinal, ref y);
            AgregarFila("Seña ($):", _numSena, ref y);

            var lblDni = new Label { Text = "DNI del Cliente:", Location = new Point(25, y + 3), AutoSize = true };
            _txtDni.Location = new Point(165, y);
            _txtDni.Width = 170;
            var btnBuscar = new Button
            {
                Text = "Buscar",
                Location = new Point(342, y - 1),
                Size = new Size(80, 26),
                BackColor = Color.FromArgb(45, 82, 128),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Click += (_, _) => BuscarORegistrarCliente();
            Controls.AddRange(new Control[] { lblDni, _txtDni, btnBuscar });
            y += 40;

            AgregarFila("Nombre Completo:", _txtNombreCliente, ref y);

            var btnGuardar = new Button
            {
                Text = "Guardar Alquiler",
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(180, 38),
                Location = new Point(65, y + 15),
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += (_, _) => Guardar();

            var btnCancelar = new Button
            {
                Text = "Cancelar",
                BackColor = Color.FromArgb(120, 130, 140),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 38),
                Location = new Point(260, y + 15),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (_, _) => Close();

            Controls.AddRange(new Control[] { btnGuardar, btnCancelar });

            _dtpEntrada.ValueChanged += (_, _) => CalcularDias();
            _dtpSalida.ValueChanged += (_, _) => CalcularDias();
            _txtDni.Leave += (_, _) => IntentarAutocompletar();

            CalcularDias();
        }

        private void AgregarFila(string etiqueta, Control control, ref int y)
        {
            var lbl = new Label { Text = etiqueta, Location = new Point(25, y + 3), AutoSize = true };
            control.Location = new Point(165, y);
            control.Width = 257;
            Controls.Add(lbl);
            Controls.Add(control);
            y += 40;
        }

        private void CalcularDias()
        {
            int dias = (_dtpSalida.Value.Date - _dtpEntrada.Value.Date).Days;
            _txtDiasTotales.Text = dias > 0 ? dias.ToString() : "0";
        }

        private void IntentarAutocompletar()
        {
            if (string.IsNullOrWhiteSpace(_txtDni.Text)) return;
            var cliente = _bllCliente.BuscarPorDni(_txtDni.Text);
            _txtNombreCliente.Text = cliente?.NombreCompleto ?? string.Empty;
        }

        private void BuscarORegistrarCliente()
        {
            string dni = _txtDni.Text.Trim();
            if (string.IsNullOrWhiteSpace(dni))
            {
                MessageBox.Show("Ingrese un DNI para buscar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cliente = _bllCliente.BuscarPorDni(dni);
            if (cliente != null)
            {
                _txtNombreCliente.Text = cliente.NombreCompleto;
                return;
            }

            var resp = MessageBox.Show(
                $"No existe un cliente con DNI {dni}. ¿Desea registrarlo ahora?",
                "Cliente no encontrado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resp == DialogResult.Yes)
            {
                using var formClientes = new FormClientes(dni);
                if (formClientes.ShowDialog(this) == DialogResult.OK && formClientes.ClienteRegistrado != null)
                {
                    _txtDni.Text = formClientes.ClienteRegistrado.DNI;
                    _txtNombreCliente.Text = formClientes.ClienteRegistrado.NombreCompleto;
                }
            }
        }

        private void Guardar()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_txtNombreCliente.Text))
                {
                    BuscarORegistrarCliente();
                    if (string.IsNullOrWhiteSpace(_txtNombreCliente.Text))
                        return;
                }

                var reserva = new BEReserva
                {
                    TemporadaId = _temporada.Id,
                    Departamento = _departamento,
                    FechaEntrada = _dtpEntrada.Value.Date,
                    FechaSalida = _dtpSalida.Value.Date,
                    PrecioFinal = _numPrecioFinal.Value,
                    Sena = _numSena.Value,
                    DniCliente = _txtDni.Text.Trim(),
                    NombreCliente = _txtNombreCliente.Text.Trim()
                };

                _bllReserva.Agregar(reserva);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
