using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BE;
using BLL;

namespace CasaJacinto
{
    public class FormTemporadas : Form
    {
        private readonly BLLTemporada _bllTemporada = new();
        private readonly BLLReserva _bllReserva = new();

        private readonly ComboBox _cmbTemporadas = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
        private readonly PanelCalendarioDepto _panelDepto1;
        private readonly PanelCalendarioDepto _panelDepto2;

        public FormTemporadas()
        {
            Text = "Temporadas y Calendarios";
            BackColor = Color.FromArgb(245, 247, 250);

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.White,
                Padding = new Padding(12, 10, 12, 10)
            };

            var lblTemp = new Label
            {
                Text = "Temporada:",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(12, 16)
            };

            _cmbTemporadas.Location = new Point(110, 13);
            _cmbTemporadas.Font = new Font("Segoe UI", 10);
            _cmbTemporadas.SelectedIndexChanged += (_, _) => ActualizarCalendarios();

            var btnNueva = new Button
            {
                Text = "+ Nueva Temporada",
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Size = new Size(155, 32),
                Location = new Point(305, 11),
                Cursor = Cursors.Hand
            };
            btnNueva.FlatAppearance.BorderSize = 0;
            btnNueva.Click += (_, _) => NuevaTemporada();

            var btnEliminar = new Button
            {
                Text = "Eliminar Temporada",
                BackColor = Color.FromArgb(180, 55, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Size = new Size(155, 32),
                Location = new Point(470, 11),
                Cursor = Cursors.Hand
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += (_, _) => EliminarTemporada();

            var lblLeyenda = new Label
            {
                Text = "🟩 Libre   🟥 Alquilado",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(650, 16)
            };

            panelTop.Controls.AddRange(new Control[] { lblTemp, _cmbTemporadas, btnNueva, btnEliminar, lblLeyenda });

            var tablaSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(8)
            };
            tablaSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablaSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tablaSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _panelDepto1 = new PanelCalendarioDepto(1, _bllReserva, () => ActualizarCalendarios()) { Dock = DockStyle.Fill };
            _panelDepto2 = new PanelCalendarioDepto(2, _bllReserva, () => ActualizarCalendarios()) { Dock = DockStyle.Fill };

            tablaSplit.Controls.Add(_panelDepto1, 0, 0);
            tablaSplit.Controls.Add(_panelDepto2, 1, 0);

            Controls.Add(tablaSplit);
            Controls.Add(panelTop);

            CargarTemporadas();
        }

        private void CargarTemporadas()
        {
            var lista = _bllTemporada.Listar();
            _cmbTemporadas.DataSource = null;
            _cmbTemporadas.DataSource = lista;
            _cmbTemporadas.DisplayMember = "Nombre";
            _cmbTemporadas.ValueMember = "Id";
            ActualizarCalendarios();
        }

        private void ActualizarCalendarios()
        {
            var temp = _cmbTemporadas.SelectedItem as BETemporada;
            _panelDepto1.SetTemporada(temp);
            _panelDepto2.SetTemporada(temp);
        }

        private void NuevaTemporada()
        {
            using var dlg = new Form
            {
                Text = "Nueva Temporada",
                Size = new Size(340, 160),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lbl = new Label { Text = "Nombre de la temporada (ej: 2027):", Location = new Point(15, 18), AutoSize = true };
            var txt = new TextBox { Location = new Point(15, 45), Width = 290, Text = (DateTime.Now.Year + 1).ToString() };
            var btnOk = new Button
            {
                Text = "Crear",
                DialogResult = DialogResult.OK,
                Location = new Point(135, 82),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            var btnCancel = new Button
            {
                Text = "Cancelar",
                DialogResult = DialogResult.Cancel,
                Location = new Point(225, 82),
                Size = new Size(80, 30)
            };

            dlg.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnCancel;

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    var creada = _bllTemporada.Agregar(txt.Text);
                    CargarTemporadas();
                    _cmbTemporadas.SelectedValue = creada.Id;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void EliminarTemporada()
        {
            if (_cmbTemporadas.SelectedItem is not BETemporada temp) return;
            if (MessageBox.Show($"¿Eliminar la temporada '{temp.Nombre}' y todas sus reservas?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _bllTemporada.Eliminar(temp.Id);
                CargarTemporadas();
            }
        }

        private sealed class PanelCalendarioDepto : Panel
        {
            private readonly int _departamento;
            private readonly BLLReserva _bllReserva;
            private readonly Action _onCambio;
            private BETemporada? _temporada;
            private List<(int Anio, int Mes, string NombreMes)> _meses = new();
            private int _indiceMes;

            private readonly Label _lblMes = new();
            private readonly TableLayoutPanel _gridDias = new();
            private readonly Button _btnAgregar = new();

            public PanelCalendarioDepto(int departamento, BLLReserva bllReserva, Action onCambio)
            {
                _departamento = departamento;
                _bllReserva = bllReserva;
                _onCambio = onCambio;

                BackColor = Color.White;
                Padding = new Padding(12);
                Margin = new Padding(6);
                BorderStyle = BorderStyle.FixedSingle;

                var lblTitulo = new Label
                {
                    Text = $"Departamento {_departamento} (2 Ambientes)",
                    Font = new Font("Segoe UI", 13, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 58, 95),
                    Dock = DockStyle.Top,
                    Height = 34,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var panelNav = new Panel { Dock = DockStyle.Top, Height = 42 };
                var btnPrev = new Button { Text = "◀", Size = new Size(40, 30), Location = new Point(10, 6) };
                var btnNext = new Button { Text = "▶", Size = new Size(40, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right };
                btnNext.Location = new Point(panelNav.Width - 50, 6);

                _lblMes.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                _lblMes.TextAlign = ContentAlignment.MiddleCenter;
                _lblMes.Dock = DockStyle.Fill;

                btnPrev.Click += (_, _) =>
                {
                    if (_meses.Count == 0) return;
                    _indiceMes = (_indiceMes - 1 + _meses.Count) % _meses.Count;
                    DibujarCalendario();
                };
                btnNext.Click += (_, _) =>
                {
                    if (_meses.Count == 0) return;
                    _indiceMes = (_indiceMes + 1) % _meses.Count;
                    DibujarCalendario();
                };

                panelNav.Controls.Add(btnPrev);
                panelNav.Controls.Add(btnNext);
                panelNav.Controls.Add(_lblMes);
                btnPrev.BringToFront();
                btnNext.BringToFront();

                _gridDias.Dock = DockStyle.Fill;
                _gridDias.ColumnCount = 7;
                _gridDias.RowCount = 7;
                for (int c = 0; c < 7; c++)
                    _gridDias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7f));
                _gridDias.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
                for (int r = 1; r < 7; r++)
                    _gridDias.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 6f));

                var panelBottom = new Panel { Dock = DockStyle.Bottom, Height = 48 };
                _btnAgregar.Text = $"+ Agregar Alquiler (Depto {_departamento})";
                _btnAgregar.Dock = DockStyle.Fill;
                _btnAgregar.BackColor = Color.FromArgb(30, 58, 95);
                _btnAgregar.ForeColor = Color.White;
                _btnAgregar.FlatStyle = FlatStyle.Flat;
                _btnAgregar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                _btnAgregar.Cursor = Cursors.Hand;
                _btnAgregar.FlatAppearance.BorderSize = 0;
                _btnAgregar.Click += (_, _) => AbrirNuevaReserva();
                panelBottom.Controls.Add(_btnAgregar);

                Controls.Add(_gridDias);
                Controls.Add(panelNav);
                Controls.Add(lblTitulo);
                Controls.Add(panelBottom);
            }

            public void SetTemporada(BETemporada? temporada)
            {
                _temporada = temporada;
                _btnAgregar.Enabled = temporada != null;
                if (temporada == null)
                {
                    _meses.Clear();
                    _lblMes.Text = "Sin temporada seleccionada";
                    _gridDias.Controls.Clear();
                    return;
                }

                _meses = BLLTemporada.ObtenerMesesTemporada(temporada);
                if (_indiceMes >= _meses.Count) _indiceMes = 0;
                DibujarCalendario();
            }

            private void DibujarCalendario()
            {
                _gridDias.Controls.Clear();
                if (_temporada == null || _meses.Count == 0) return;

                var (anio, mes, nombreMes) = _meses[_indiceMes];
                _lblMes.Text = nombreMes;

                string[] diasSemana = { "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb", "Dom" };
                for (int c = 0; c < 7; c++)
                {
                    _gridDias.Controls.Add(new Label
                    {
                        Text = diasSemana[c],
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        BackColor = Color.FromArgb(230, 235, 240)
                    }, c, 0);
                }

                var ocupados = _bllReserva.ObtenerDiasOcupados(_temporada.Id, _departamento, anio, mes);
                var primerDia = new DateTime(anio, mes, 1);
                int offset = ((int)primerDia.DayOfWeek + 6) % 7; // Lunes = 0
                int diasEnMes = DateTime.DaysInMonth(anio, mes);

                for (int dia = 1; dia <= diasEnMes; dia++)
                {
                    int pos = offset + (dia - 1);
                    int col = pos % 7;
                    int row = (pos / 7) + 1;
                    var fecha = new DateTime(anio, mes, dia);
                    bool estaOcupado = ocupados.Contains(fecha);

                    var lblDia = new Label
                    {
                        Text = dia.ToString(),
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                        Margin = new Padding(2),
                        BackColor = estaOcupado ? Color.FromArgb(220, 80, 80) : Color.FromArgb(198, 239, 206),
                        ForeColor = estaOcupado ? Color.White : Color.FromArgb(0, 97, 0),
                        Cursor = Cursors.Hand
                    };

                    if (!estaOcupado)
                    {
                        lblDia.Click += (_, _) => AbrirNuevaReserva(fecha);
                    }

                    _gridDias.Controls.Add(lblDia, col, row);
                }
            }

            private void AbrirNuevaReserva(DateTime? fechaSugerida = null)
            {
                if (_temporada == null) return;
                var (anio, mes, _) = _meses[_indiceMes];
                DateTime fecha = fechaSugerida ?? new DateTime(anio, mes, 1);
                using var form = new FormNuevaReserva(_temporada, _departamento, fecha);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _onCambio();
                }
            }
        }
    }
}
