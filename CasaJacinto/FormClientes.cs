using System;
using System.Drawing;
using System.Windows.Forms;
using BE;
using BLL;

namespace CasaJacinto
{
    public class FormClientes : Form
    {
        private readonly BLLCliente _bll = new();
        private readonly DataGridView _dgv = new();
        private readonly TextBox _txtDni = new();
        private readonly TextBox _txtNombre = new();
        private readonly TextBox _txtTelefono = new();
        private readonly TextBox _txtComentario = new();
        private int? _idSeleccionado;
        private readonly bool _modoRapido;

        public BECliente? ClienteRegistrado { get; private set; }

        public FormClientes(string? dniInicial = null)
        {
            _modoRapido = !string.IsNullOrWhiteSpace(dniInicial);
            Text = _modoRapido ? "Registrar Nuevo Cliente" : "Gestión de Clientes - Casa Jacinto";
            BackColor = Color.FromArgb(245, 247, 250);
            if (_modoRapido)
            {
                Size = new Size(820, 520);
                StartPosition = FormStartPosition.CenterParent;
            }

            var lblTitulo = new Label
            {
                Text = "Clientes",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 95),
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(6, 6, 0, 0)
            };

            var panelForm = new Panel
            {
                Dock = DockStyle.Top,
                Height = 165,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            var lblDni = new Label { Text = "DNI:", Location = new Point(15, 18), AutoSize = true };
            _txtDni.Location = new Point(120, 15);
            _txtDni.Width = 180;

            var lblNombre = new Label { Text = "Nombre Completo:", Location = new Point(320, 18), AutoSize = true };
            _txtNombre.Location = new Point(445, 15);
            _txtNombre.Width = 280;

            var lblTel = new Label { Text = "Teléfono:", Location = new Point(15, 55), AutoSize = true };
            _txtTelefono.Location = new Point(120, 52);
            _txtTelefono.Width = 180;

            var lblCom = new Label { Text = "Comentario:", Location = new Point(320, 55), AutoSize = true };
            _txtComentario.Location = new Point(445, 52);
            _txtComentario.Width = 280;
            _txtComentario.Height = 45;
            _txtComentario.Multiline = true;

            var btnAgregar = CrearBoton("Agregar", Color.FromArgb(34, 139, 34), new Point(120, 112));
            var btnModificar = CrearBoton("Modificar", Color.FromArgb(30, 58, 95), new Point(235, 112));
            var btnEliminar = CrearBoton("Eliminar", Color.FromArgb(180, 55, 55), new Point(350, 112));
            var btnLimpiar = CrearBoton("Limpiar", Color.FromArgb(110, 120, 130), new Point(465, 112));

            btnAgregar.Click += (_, _) => Agregar();
            btnModificar.Click += (_, _) => Modificar();
            btnEliminar.Click += (_, _) => Eliminar();
            btnLimpiar.Click += (_, _) => Limpiar();

            panelForm.Controls.AddRange(new Control[]
            {
                lblDni, _txtDni, lblNombre, _txtNombre,
                lblTel, _txtTelefono, lblCom, _txtComentario,
                btnAgregar, btnModificar, btnEliminar, btnLimpiar
            });

            _dgv.Dock = DockStyle.Fill;
            _dgv.ReadOnly = true;
            _dgv.AllowUserToAddRows = false;
            _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgv.BackgroundColor = Color.White;
            _dgv.CellClick += Dgv_CellClick;

            Controls.Add(_dgv);
            Controls.Add(panelForm);
            Controls.Add(lblTitulo);

            CargarGrilla();

            if (!string.IsNullOrWhiteSpace(dniInicial))
            {
                _txtDni.Text = dniInicial.Trim();
                _txtNombre.Focus();
            }
        }

        private static Button CrearBoton(string texto, Color color, Point loc)
        {
            var btn = new Button
            {
                Text = texto,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(105, 34),
                Location = loc,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void CargarGrilla()
        {
            _dgv.DataSource = null;
            _dgv.DataSource = _bll.Listar();
            if (_dgv.Columns["Id"] != null)
                _dgv.Columns["Id"]!.Visible = false;
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _dgv.Rows[e.RowIndex].DataBoundItem is not BECliente c) return;
            _idSeleccionado = c.Id;
            _txtDni.Text = c.DNI;
            _txtNombre.Text = c.NombreCompleto;
            _txtTelefono.Text = c.Telefono;
            _txtComentario.Text = c.Comentario;
        }

        private void Agregar()
        {
            try
            {
                var cliente = new BECliente
                {
                    DNI = _txtDni.Text.Trim(),
                    NombreCompleto = _txtNombre.Text.Trim(),
                    Telefono = _txtTelefono.Text.Trim(),
                    Comentario = _txtComentario.Text.Trim()
                };
                _bll.Agregar(cliente);
                CargarGrilla();

                if (_modoRapido)
                {
                    ClienteRegistrado = cliente;
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                Limpiar();
                MessageBox.Show("Cliente agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Modificar()
        {
            if (!_idSeleccionado.HasValue)
            {
                MessageBox.Show("Seleccione un cliente de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _bll.Modificar(new BECliente
                {
                    Id = _idSeleccionado.Value,
                    DNI = _txtDni.Text.Trim(),
                    NombreCompleto = _txtNombre.Text.Trim(),
                    Telefono = _txtTelefono.Text.Trim(),
                    Comentario = _txtComentario.Text.Trim()
                });
                CargarGrilla();
                Limpiar();
                MessageBox.Show("Cliente modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Eliminar()
        {
            if (!_idSeleccionado.HasValue)
            {
                MessageBox.Show("Seleccione un cliente de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Eliminar el cliente seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _bll.Eliminar(_idSeleccionado.Value);
                CargarGrilla();
                Limpiar();
            }
        }

        private void Limpiar()
        {
            _idSeleccionado = null;
            _txtDni.Clear();
            _txtNombre.Clear();
            _txtTelefono.Clear();
            _txtComentario.Clear();
        }
    }
}
