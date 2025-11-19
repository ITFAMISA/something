using Microsoft.Extensions.DependencyInjection;
using AttendanceSystem.Models;
using AttendanceSystem.Services.Background;

namespace AttendanceSystem.Forms
{
    public partial class FormMain : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly RealtimeListenerService _realtimeListener;

        private User? _loggedInUser;
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private ToolStripStatusLabel userLabel;
        private ToolStripStatusLabel timeLabel;
        private System.Windows.Forms.Timer clockTimer;

        public FormMain(IServiceProvider serviceProvider, RealtimeListenerService realtimeListener)
        {
            _serviceProvider = serviceProvider;
            _realtimeListener = realtimeListener;
            InitializeComponent();
        }

        public void SetLoggedInUser(User user)
        {
            _loggedInUser = user;
            userLabel.Text = $"Usuario: {user.FullName} ({user.Role})";
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Control de Asistencia";
            this.Size = new Size(1280, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.IsMdiContainer = true;

            // MenuStrip
            menuStrip = new MenuStrip();

            var menuInicio = new ToolStripMenuItem("Inicio");
            menuInicio.DropDownItems.Add("Dashboard", null, (s, e) => ShowDashboard());
            menuInicio.DropDownItems.Add(new ToolStripSeparator());
            menuInicio.DropDownItems.Add("Cerrar Sesión", null, (s, e) => Logout());
            menuInicio.DropDownItems.Add("Salir", null, (s, e) => Application.Exit());

            var menuEmpleados = new ToolStripMenuItem("Empleados");
            menuEmpleados.DropDownItems.Add("Gestión de Empleados", null, (s, e) => ShowEmployees());
            menuEmpleados.DropDownItems.Add("Horarios", null, (s, e) => ShowSchedules());

            var menuDispositivos = new ToolStripMenuItem("Dispositivos");
            menuDispositivos.DropDownItems.Add("Gestión de Dispositivos", null, (s, e) => ShowDevices());
            menuDispositivos.DropDownItems.Add("Impresoras", null, (s, e) => ShowPrinters());

            var menuAsistencia = new ToolStripMenuItem("Asistencia");
            menuAsistencia.DropDownItems.Add("Monitoreo en Tiempo Real", null, (s, e) => ShowRealtimeMonitor());
            menuAsistencia.DropDownItems.Add("Registros de Asistencia", null, (s, e) => ShowAttendance());
            menuAsistencia.DropDownItems.Add(new ToolStripSeparator());
            menuAsistencia.DropDownItems.Add("Iniciar Monitoreo", null, async (s, e) => await StartMonitoring());
            menuAsistencia.DropDownItems.Add("Detener Monitoreo", null, async (s, e) => await StopMonitoring());

            var menuReportes = new ToolStripMenuItem("Reportes");
            menuReportes.DropDownItems.Add("Generar Reportes", null, (s, e) => ShowReports());

            var menuConfiguracion = new ToolStripMenuItem("Configuración");
            menuConfiguracion.DropDownItems.Add("Configuración General", null, (s, e) => ShowSettings());
            menuConfiguracion.DropDownItems.Add("Usuarios del Sistema", null, (s, e) => ShowUsers());

            menuStrip.Items.Add(menuInicio);
            menuStrip.Items.Add(menuEmpleados);
            menuStrip.Items.Add(menuDispositivos);
            menuStrip.Items.Add(menuAsistencia);
            menuStrip.Items.Add(menuReportes);
            menuStrip.Items.Add(menuConfiguracion);

            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;

            // ToolStrip
            toolStrip = new ToolStrip();
            toolStrip.Items.Add("Dashboard", null, (s, e) => ShowDashboard());
            toolStrip.Items.Add("Empleados", null, (s, e) => ShowEmployees());
            toolStrip.Items.Add("Monitoreo en Tiempo Real", null, (s, e) => ShowRealtimeMonitor());
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add("Iniciar Monitoreo", null, async (s, e) => await StartMonitoring());

            this.Controls.Add(toolStrip);

            // StatusStrip
            statusStrip = new StatusStrip();

            statusLabel = new ToolStripStatusLabel
            {
                Text = "Listo",
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            userLabel = new ToolStripStatusLabel
            {
                Text = "Usuario: N/A"
            };

            timeLabel = new ToolStripStatusLabel
            {
                Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
            };

            statusStrip.Items.Add(statusLabel);
            statusStrip.Items.Add(userLabel);
            statusStrip.Items.Add(timeLabel);

            this.Controls.Add(statusStrip);

            // Timer para reloj
            clockTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            clockTimer.Tick += (s, e) => timeLabel.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            clockTimer.Start();

            // Eventos del servicio de monitoreo
            _realtimeListener.OnStatusChanged += (s, message) =>
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() => statusLabel.Text = message));
                }
                else
                {
                    statusLabel.Text = message;
                }
            };

            this.Load += FormMain_Load;
        }

        private async void FormMain_Load(object? sender, EventArgs e)
        {
            ShowDashboard();

            // Iniciar automáticamente el servicio de monitoreo
            await StartMonitoring();
        }

        private void ShowDashboard()
        {
            ShowForm<FormDashboard>();
        }

        private void ShowEmployees()
        {
            ShowForm<FormEmployees>();
        }

        private void ShowDevices()
        {
            ShowForm<FormDevices>();
        }

        private void ShowAttendance()
        {
            ShowForm<FormAttendance>();
        }

        private void ShowRealtimeMonitor()
        {
            ShowForm<FormRealtimeMonitor>();
        }

        private void ShowPrinters()
        {
            ShowForm<FormPrinters>();
        }

        private void ShowSchedules()
        {
            ShowForm<FormSchedules>();
        }

        private void ShowReports()
        {
            ShowForm<FormReports>();
        }

        private void ShowSettings()
        {
            ShowForm<FormSettings>();
        }

        private void ShowUsers()
        {
            ShowForm<FormUsers>();
        }

        private void ShowForm<T>() where T : Form
        {
            // Cerrar formulario existente del mismo tipo
            foreach (Form childForm in this.MdiChildren)
            {
                if (childForm is T)
                {
                    childForm.Activate();
                    return;
                }
            }

            // Crear nuevo formulario
            var form = _serviceProvider.GetRequiredService<T>();
            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        private async Task StartMonitoring()
        {
            try
            {
                if (_realtimeListener.IsRunning)
                {
                    MessageBox.Show("El monitoreo ya está en ejecución", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                statusLabel.Text = "Iniciando monitoreo...";
                await _realtimeListener.StartAsync();
                MessageBox.Show("Servicio de monitoreo en tiempo real iniciado", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar monitoreo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task StopMonitoring()
        {
            try
            {
                if (!_realtimeListener.IsRunning)
                {
                    MessageBox.Show("El monitoreo no está en ejecución", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await _realtimeListener.StopAsync();
                MessageBox.Show("Servicio de monitoreo detenido", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al detener monitoreo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Logout()
        {
            var result = MessageBox.Show("¿Está seguro que desea cerrar sesión?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Program.RestartApplication();
            }
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (_realtimeListener.IsRunning)
            {
                await _realtimeListener.StopAsync();
            }

            clockTimer.Stop();
        }
    }
}
