using AttendanceSystem.Repositories.Interfaces;

namespace AttendanceSystem.Forms
{
    public partial class FormDashboard : Form
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IRepository<Models.Device> _deviceRepository;

        private Label lblTotalEmployees;
        private Label lblPresentToday;
        private Label lblLateToday;
        private Label lblActiveDevices;
        private DataGridView dgvRecentAttendance;
        private System.Windows.Forms.Timer refreshTimer;

        public FormDashboard(
            IEmployeeRepository employeeRepository,
            IAttendanceRepository attendanceRepository,
            IRepository<Models.Device> deviceRepository)
        {
            _employeeRepository = employeeRepository;
            _attendanceRepository = attendanceRepository;
            _deviceRepository = deviceRepository;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Dashboard";
            this.Size = new Size(1000, 700);
            this.BackColor = Color.FromArgb(248, 250, 252);

            // Título
            var lblTitle = new Label
            {
                Text = "DASHBOARD - RESUMEN DEL DÍA",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Location = new Point(30, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // Tarjetas de estadísticas
            int cardY = 80;
            CreateStatCard("Total Empleados", "0", 30, cardY, Color.FromArgb(59, 130, 246), out lblTotalEmployees);
            CreateStatCard("Presentes Hoy", "0", 280, cardY, Color.FromArgb(34, 197, 94), out lblPresentToday);
            CreateStatCard("Retardos Hoy", "0", 530, cardY, Color.FromArgb(239, 68, 68), out lblLateToday);
            CreateStatCard("Dispositivos Activos", "0", 780, cardY, Color.FromArgb(168, 85, 247), out lblActiveDevices);

            // DataGridView para registros recientes
            var lblRecent = new Label
            {
                Text = "Últimas 10 Asistencias",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(30, 220),
                AutoSize = true
            };
            this.Controls.Add(lblRecent);

            dgvRecentAttendance = new DataGridView
            {
                Location = new Point(30, 260),
                Size = new Size(940, 350),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10)
            };

            dgvRecentAttendance.Columns.Add("EmployeeId", "ID Empleado");
            dgvRecentAttendance.Columns.Add("FullName", "Nombre");
            dgvRecentAttendance.Columns.Add("CheckTime", "Hora");
            dgvRecentAttendance.Columns.Add("CheckType", "Tipo");
            dgvRecentAttendance.Columns.Add("Status", "Estado");

            this.Controls.Add(dgvRecentAttendance);

            // Timer para actualizar
            refreshTimer = new System.Windows.Forms.Timer { Interval = 30000 }; // 30 segundos
            refreshTimer.Tick += async (s, e) => await LoadDataAsync();
            refreshTimer.Start();

            this.Load += async (s, e) => await LoadDataAsync();
        }

        private void CreateStatCard(string title, string value, int x, int y, Color color, out Label valueLabel)
        {
            var panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(230, 120),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(15, 15),
                Size = new Size(200, 20)
            };
            panel.Controls.Add(lblTitle);

            valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(15, 45),
                AutoSize = true
            };
            panel.Controls.Add(valueLabel);

            this.Controls.Add(panel);
        }

        private async Task LoadDataAsync()
        {
            try
            {
                // Total empleados activos
                var employees = await _employeeRepository.GetActiveEmployeesAsync();
                lblTotalEmployees.Text = employees.Count().ToString();

                // Registros de hoy
                var todayRecords = await _attendanceRepository.GetTodayRecordsAsync();
                var todayList = todayRecords.ToList();

                // Presentes hoy (contar IDs únicos con entrada)
                var presentCount = todayList
                    .Where(r => r.CheckType == Models.Enums.CheckType.In)
                    .Select(r => r.EmployeeId)
                    .Distinct()
                    .Count();
                lblPresentToday.Text = presentCount.ToString();

                // Retardos
                var lateCount = todayList.Count(r => r.Status == Models.Enums.AttendanceStatus.Late);
                lblLateToday.Text = lateCount.ToString();

                // Dispositivos activos
                var devices = await _deviceRepository.FindAsync(d => d.IsActive);
                lblActiveDevices.Text = devices.Count().ToString();

                // Últimos 10 registros
                dgvRecentAttendance.Rows.Clear();
                var recentRecords = await _attendanceRepository.GetRecentRecordsAsync(10);

                foreach (var record in recentRecords)
                {
                    dgvRecentAttendance.Rows.Add(
                        record.Employee?.EmployeeId ?? "N/A",
                        record.Employee?.FullName ?? "Desconocido",
                        record.CheckTime.ToString("HH:mm:ss"),
                        record.CheckType == Models.Enums.CheckType.In ? "ENTRADA" : "SALIDA",
                        record.Status.ToString()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            refreshTimer?.Stop();
        }
    }
}
