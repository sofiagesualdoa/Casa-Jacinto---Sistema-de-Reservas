using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BE;
using BLL;

namespace CasaJacinto
{
    public class FormReservas : Form
    {
        private readonly BLLReserva _bllReserva = new();
        private readonly BLLTemporada _bllTemporada = new();
        private readonly DataGridView _dgv = new();
        private readonly ComboBox _cmbFiltroTemporada = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };

        public FormReservas()
        {
            Text = "Reservas - Casa Jacinto";
            BackColor = Color.FromArgb(245, 247, 250);

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.White,
                Padding = new Padding(12, 10, 12, 10)
            };

            var lblTitulo = new Label
            {
                Text = "Reservas (Agrupadas por Temporada, Departamento y Fecha):",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 95),
                AutoSize = true,
                Location = new Point(12, 16)
            };

            _cmbFiltroTemporada.Location = new Point(475, 13);
            _cmbFiltroTemporada.SelectedIndexChanged += (_, _) => CargarGrilla();

            var btnEliminar = new Button
            {
                Text = "Eliminar Reserva",
                BackColor = Color.FromArgb(180, 55, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Size = new Size(145, 32),
                Location = new Point(670, 11),
                Cursor = Cursors.Hand
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += (_, _) => EliminarSeleccionada();

            panelTop.Controls.AddRange(new Control[] { lblTitulo, _cmbFiltroTemporada, btnEliminar });

            _dgv.Dock = DockStyle.Fill;
            _dgv.ReadOnly = true;
            _dgv.AllowUserToAddRows = false;
            _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgv.BackgroundColor = Color.White;

            Controls.Add(_dgv);
            Controls.Add(panelTop);

            CargarFiltro();
        }

        private void CargarFiltro()
        {
            var temporadas = _bllTemporada.Listar();
            var items = temporadas.Select(t => new { t.Id, t.Nombre }).ToList();
            items.Insert(0, new { Id = 0, Nombre = "Todas las temporadas" });

            _cmbFiltroTemporada.DataSource = items;
            _cmbFiltroTemporada.DisplayMember = "Nombre";
            _cmbFiltroTemporada.ValueMember = "Id";
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            var temporadas = _bllTemporada.Listar().ToDictionary(t => t.Id, t => t);
            var reservas = _bllReserva.Listar();

            if (_cmbFiltroTemporada.SelectedValue is int idFiltro && idFiltro > 0)
                reservas = reservas.Where(r => r.TemporadaId == idFiltro).ToList();

            var vista = reservas
                .OrderByDescending(r => temporadas.TryGetValue(r.TemporadaId, out var t) ? t.AnioFin : 0)
                .ThenBy(r => r.TemporadaId)
                .ThenBy(r => r.Departamento)
                .ThenBy(r => r.FechaEntrada)
                .Select(r => new
                {
                    r.Id,
                    Temporada = temporadas.TryGetValue(r.TemporadaId, out var t) ? t.Nombre : "-",
                    Departamento = $"Depto {r.Departamento}",
                    Entrada = r.FechaEntrada.ToString("dd/MM/yyyy"),
                    Salida = r.FechaSalida.ToString("dd/MM/yyyy"),
                    Dias = r.DiasTotales,
                    PrecioFinal = r.PrecioFinal.ToString("C2"),
                    Sena = r.Sena.ToString("C2"),
                    Resta = (r.PrecioFinal - r.Sena).ToString("C2"),
                    DNI = r.DniCliente,
                    Cliente = r.NombreCliente
                })
                .ToList();

            _dgv.DataSource = vista;
            if (_dgv.Columns["Id"] != null)
                _dgv.Columns["Id"]!.Visible = false;
        }

        private void EliminarSeleccionada()
        {
            if (_dgv.CurrentRow == null) return;
            if (_dgv.CurrentRow.Cells["Id"].Value is not int id) return;

            if (MessageBox.Show("¿Eliminar la reserva seleccionada?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _bllReserva.Eliminar(id);
                CargarGrilla();
            }
        }
    }
}
