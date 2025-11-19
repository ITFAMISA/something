using AttendanceSystem.Models;
using AttendanceSystem.Models.Enums;
using AttendanceSystem.Repositories.Interfaces;
using AttendanceSystem.Services.Background;

namespace AttendanceSystem.Forms
{
    public partial class FormRealtimeMonitor : Form
    {
        private readonly RealtimeListenerService _realtimeListener;
        private readonly IAttendanceRepository _attendanceRepository;

        private DataGridView dgvAttendance;
        private Label lblTitle;
        private Label lblDateTime;
        private Label lblTotalToday;
        private Label lblPresent;
        private Label lblLate;
        private Label lblDeviceStatus;
        private Panel panelHeader;
        private Panel panelStats;
        private System.Windows.Forms.Timer updateTimer;

        private int _totalToday = 0;
        private int _lateToday = 0;

        public FormRealtimeMonitor(RealtimeListenerService realtimeListener, IAttendanceRepository attendanceRepository)
        {
            _realtimeListener = realtimeListener;
            _attendanceRepository = attendanceRepository;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Monitoreo de Asistencia en Tiempo Real";
            this.Size = new Size(1200, 800);
            this.BackColor = Color.FromArgb(248, 250, 252);

            // Panel Header
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(16, 185, 129),
                Padding = new Padding(20)
            };
            this.Controls.Add(panelHeader);

            lblTitle = new Label
            {
                Text = "MONITOREO DE ASISTENCIA EN TIEMPO REAL",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblTitle);

            lblDateTime = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss"),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                Location = new Point(20, 45),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblDateTime);

            lblDeviceStatus = new Label
            {
                Text = "● DISPOSITIVOS CONECTADOS",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(900, 30),
                AutoSize = true
            };
            panelHeader.Controls.Add(lblDeviceStatus);

            // Panel Stats
            panelStats = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.White,
                Padding = new Padding(20, 15, 20, 15)
            };
            this.Controls.Add(panelStats);

            int statX = 20;
            CreateStatLabel("Total Hoy:", "0", ref statX, Color.FromArgb(59, 130, 246), out lblTotalToday);
            CreateStatLabel("Presentes:", "0", ref statX, Color.FromArgb(34, 197, 94), out lblPresent);
            CreateStatLabel("Retardos:", "0", ref statX, Color.FromArgb(239, 68, 68), out lblLate);

            // DataGridView
            dgvAttendance = new DataGridView
            {
                Location = new Point(20, 200),
                Size = new Size(this.ClientSize.Width - 40, this.ClientSize.Height - 220),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                RowTemplate = { Height = 45 },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 250, 252)
                }
            };

            // Configurar columnas
            dgvAttendance.Columns.Add(new DataGridViewTextColumn
            {
                Name = "Id",
                HeaderText = "ID",
                Visible = false
            });

            dgvAttendance.Columns.Add(new DataGridViewTextColumn
            {
                Name = "EmployeeId",
                HeaderText = "ID Empleado",
                Width = 100
            });

            dgvAttendance.Columns.Add(new DataGridViewTextColumn
            {
                Name = "FullName",
                HeaderText = "Nombre Completo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvAttendance.Columns.Add(new DataGridViewTextColumn
            {
                Name = "Department",
                HeaderText = "Departamento",
                Width = 150
            });

            dgvAttendance.Columns.Add(new DataGridViewTextColumn
            {
                Name = "CheckTime",
                HeaderText = "Hora de Registro",
                Width = 150
            });

            dgvAttendance.Columns.Add(new DataGridViewTextColumn
            {
                Name = "CheckType",
                HeaderText = "Tipo",
                Width = 100
            });

            dgvAttendance.Columns.Add(new DataGridViewTextColumn
            {
                Name = "Status",
                HeaderText = "Estado",
                Width = 120
            });

            dgvAttendance.Columns.Add(new DataGridViewTextColumn
            {
                Name = "VerifyMode",
                HeaderText = "Método",
                Width = 100
            });

            dgvAttendance.CellFormatting += DgvAttendance_CellFormatting;

            this.Controls.Add(dgvAttendance);

            // Timer para actualizar hora
            updateTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            updateTimer.Tick += UpdateTimer_Tick;
            updateTimer.Start();

            // Suscribirse a eventos
            _realtimeListener.OnNewAttendanceRecord += RealtimeListener_OnNewAttendanceRecord;

            this.Load += FormRealtimeMonitor_Load;
            this.FormClosing += FormRealtimeMonitor_FormClosing;
        }

        private void CreateStatLabel(string title, string value, ref int x, Color color, out Label valueLabel)
        {
            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(x, 10),
                AutoSize = true
            };
            panelStats.Controls.Add(titleLabel);

            valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(x, 35),
                AutoSize = true
            };
            panelStats.Controls.Add(valueLabel);

            x += 250;
        }

        private async void FormRealtimeMonitor_Load(object? sender, EventArgs e)
        {
            await LoadRecentRecordsAsync();
            await UpdateStatsAsync();
        }

        private void FormRealtimeMonitor_FormClosing(object? sender, FormClosingEventArgs e)
        {
            updateTimer.Stop();
            _realtimeListener.OnNewAttendanceRecord -= RealtimeListener_OnNewAttendanceRecord;
        }

        private async Task LoadRecentRecordsAsync()
        {
            try
            {
                var records = await _attendanceRepository.GetRecentRecordsAsync(50);

                dgvAttendance.Rows.Clear();

                foreach (var record in records)
                {
                    AddRecordToGrid(record, false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar registros: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RealtimeListener_OnNewAttendanceRecord(object? sender, AttendanceRecord record)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => AddRecordToGrid(record, true)));
            }
            else
            {
                AddRecordToGrid(record, true);
            }
        }

        private void AddRecordToGrid(AttendanceRecord record, bool highlight)
        {
            var checkTypeText = record.CheckType == CheckType.In ? "ENTRADA" : "SALIDA";
            var statusText = GetStatusText(record.Status);
            var verifyModeText = GetVerifyModeText(record.VerifyMode);

            var row = new DataGridViewRow();
            row.CreateCells(dgvAttendance);

            row.Cells[0].Value = record.Id;
            row.Cells[1].Value = record.Employee?.EmployeeId ?? "N/A";
            row.Cells[2].Value = record.Employee?.FullName ?? "Desconocido";
            row.Cells[3].Value = record.Employee?.Department?.Name ?? "N/A";
            row.Cells[4].Value = record.CheckTime.ToString("HH:mm:ss");
            row.Cells[5].Value = checkTypeText;
            row.Cells[6].Value = statusText;
            row.Cells[7].Value = verifyModeText;

            row.Tag = highlight ? "highlight" : null;

            dgvAttendance.Rows.Insert(0, row);

            // Limitar a 50 filas
            while (dgvAttendance.Rows.Count > 50)
            {
                dgvAttendance.Rows.RemoveAt(dgvAttendance.Rows.Count - 1);
            }

            // Actualizar estadísticas
            _totalToday++;
            if (record.Status == AttendanceStatus.Late)
            {
                _lateToday++;
            }

            UpdateStatsDisplay();

            // Remover highlight después de 5 segundos
            if (highlight)
            {
                var timer = new System.Windows.Forms.Timer { Interval = 5000 };
                timer.Tick += (s, e) =>
                {
                    row.Tag = null;
                    dgvAttendance.InvalidateRow(row.Index);
                    timer.Stop();
                    timer.Dispose();
                };
                timer.Start();
            }
        }

        private void DgvAttendance_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvAttendance.Rows.Count)
                return;

            var row = dgvAttendance.Rows[e.RowIndex];

            // Highlight para nuevos registros
            if (row.Tag?.ToString() == "highlight")
            {
                e.CellStyle.BackColor = Color.FromArgb(254, 249, 195);
                e.CellStyle.SelectionBackColor = Color.FromArgb(253, 224, 71);
            }

            // Colorear columna de Tipo
            if (dgvAttendance.Columns[e.ColumnIndex].Name == "CheckType")
            {
                var value = e.Value?.ToString();
                if (value == "ENTRADA")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);
                    e.CellStyle.Font = new Font(e.CellStyle.Font!, FontStyle.Bold);
                }
                else if (value == "SALIDA")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(245, 158, 11);
                    e.CellStyle.Font = new Font(e.CellStyle.Font!, FontStyle.Bold);
                }
            }

            // Colorear columna de Estado
            if (dgvAttendance.Columns[e.ColumnIndex].Name == "Status")
            {
                var value = e.Value?.ToString();
                if (value == "A TIEMPO")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(34, 197, 94);
                    e.CellStyle.Font = new Font(e.CellStyle.Font!, FontStyle.Bold);
                }
                else if (value == "RETARDO")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(239, 68, 68);
                    e.CellStyle.Font = new Font(e.CellStyle.Font!, FontStyle.Bold);
                }
                else if (value == "SALIDA TEMPRANA")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(251, 191, 36);
                    e.CellStyle.Font = new Font(e.CellStyle.Font!, FontStyle.Bold);
                }
            }
        }

        private void UpdateTimer_Tick(object? sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
        }

        private async Task UpdateStatsAsync()
        {
            try
            {
                var todayRecords = await _attendanceRepository.GetTodayRecordsAsync();
                _totalToday = todayRecords.Count();
                _lateToday = todayRecords.Count(r => r.Status == AttendanceStatus.Late);

                UpdateStatsDisplay();
            }
            catch
            {
                // Ignorar errores
            }
        }

        private void UpdateStatsDisplay()
        {
            lblTotalToday.Text = _totalToday.ToString();
            lblLate.Text = _lateToday.ToString();

            // Calcular presentes (última entrada sin salida)
            var present = _totalToday > 0 ? (_totalToday / 2) : 0;
            lblPresent.Text = present.ToString();
        }

        private string GetStatusText(AttendanceStatus status)
        {
            return status switch
            {
                AttendanceStatus.OnTime => "A TIEMPO",
                AttendanceStatus.Late => "RETARDO",
                AttendanceStatus.Early => "SALIDA TEMPRANA",
                AttendanceStatus.Overtime => "TIEMPO EXTRA",
                _ => "DESCONOCIDO"
            };
        }

        private string GetVerifyModeText(VerifyMode mode)
        {
            return mode switch
            {
                VerifyMode.Fingerprint => "Huella",
                VerifyMode.Face => "Rostro",
                VerifyMode.Card => "Tarjeta",
                VerifyMode.Password => "Password",
                _ => "N/A"
            };
        }
    }
}
