using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace CasaJacinto
{
    public class FormMetricas : Form
    {
        private readonly BLLMetricas _bll = new();

        public FormMetricas()
        {
            Text = "Métricas de Recaudación - Casa Jacinto";
            BackColor = Color.FromArgb(245, 247, 250);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 1,
                Padding = new Padding(12)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            var lblTemp = new Label
            {
                Text = "Recaudación por Temporada y Departamento",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 95),
                Dock = DockStyle.Fill
            };

            var dgvTemp = CrearGrilla();
            dgvTemp.DataSource = _bll.ObtenerMetricasPorTemporada();

            var lblMes = new Label
            {
                Text = "Recaudación por Mes",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 95),
                Dock = DockStyle.Fill
            };

            var dgvMes = CrearGrilla();
            dgvMes.DataSource = _bll.ObtenerMetricasPorMes();

            layout.Controls.Add(lblTemp, 0, 0);
            layout.Controls.Add(dgvTemp, 0, 1);
            layout.Controls.Add(lblMes, 0, 2);
            layout.Controls.Add(dgvMes, 0, 3);

            Controls.Add(layout);
        }

        private static DataGridView CrearGrilla()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
        }
    }
}
