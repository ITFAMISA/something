using AttendanceSystem.Repositories.Interfaces;

namespace AttendanceSystem.Forms
{
    public partial class FormAttendance : Form
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private DataGridView dgvAttendance;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Button btnSearch;

        public FormAttendance(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Registros de Asistencia";
            this.Size = new Size(1000, 600);

            var lblTitle = new Label
            {
                Text = "Registros de Asistencia",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            var lblStart = new Label { Text = "Fecha Inicio:", Location = new Point(20, 70), AutoSize = true };
            this.Controls.Add(lblStart);

            dtpStart = new DateTimePicker { Location = new Point(120, 67), Size = new Size(200, 25) };
            this.Controls.Add(dtpStart);

            var lblEnd = new Label { Text = "Fecha Fin:", Location = new Point(340, 70), AutoSize = true };
            this.Controls.Add(lblEnd);

            dtpEnd = new DateTimePicker { Location = new Point(420, 67), Size = new Size(200, 25) };
            this.Controls.Add(dtpEnd);

            btnSearch = new Button
            {
                Text = "Buscar",
                Location = new Point(640, 65),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White
            };
            btnSearch.Click += async (s, e) => await SearchRecordsAsync();
            this.Controls.Add(btnSearch);

            dgvAttendance = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(950, 440),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvAttendance.Columns.Add("EmployeeId", "ID Empleado");
            dgvAttendance.Columns.Add("Name", "Nombre");
            dgvAttendance.Columns.Add("CheckTime", "Fecha/Hora");
            dgvAttendance.Columns.Add("CheckType", "Tipo");
            dgvAttendance.Columns.Add("Status", "Estado");

            this.Controls.Add(dgvAttendance);

            this.Load += async (s, e) => await SearchRecordsAsync();
        }

        private async Task SearchRecordsAsync()
        {
            try
            {
                var records = await _attendanceRepository.GetByDateRangeAsync(
                    dtpStart.Value.Date,
                    dtpEnd.Value.Date.AddDays(1).AddSeconds(-1)
                );

                dgvAttendance.Rows.Clear();

                foreach (var record in records)
                {
                    dgvAttendance.Rows.Add(
                        record.Employee?.EmployeeId ?? "N/A",
                        record.Employee?.FullName ?? "Desconocido",
                        record.CheckTime.ToString("dd/MM/yyyy HH:mm:ss"),
                        record.CheckType.ToString(),
                        record.Status.ToString()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
