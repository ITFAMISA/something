using AttendanceSystem.Repositories.Interfaces;

namespace AttendanceSystem.Forms
{
    public partial class FormDevices : Form
    {
        private readonly IRepository<Models.Device> _deviceRepository;
        private DataGridView dgvDevices;

        public FormDevices(IRepository<Models.Device> deviceRepository)
        {
            _deviceRepository = deviceRepository;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Dispositivos";
            this.Size = new Size(900, 600);

            var lblTitle = new Label
            {
                Text = "Gestión de Dispositivos ZKTeco",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            dgvDevices = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(850, 480),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvDevices.Columns.Add("Id", "ID");
            dgvDevices.Columns.Add("Name", "Nombre");
            dgvDevices.Columns.Add("IpAddress", "Dirección IP");
            dgvDevices.Columns.Add("Port", "Puerto");
            dgvDevices.Columns.Add("Location", "Ubicación");
            dgvDevices.Columns.Add("IsActive", "Activo");

            dgvDevices.Columns["Id"].Visible = false;

            this.Controls.Add(dgvDevices);

            this.Load += async (s, e) => await LoadDevicesAsync();
        }

        private async Task LoadDevicesAsync()
        {
            try
            {
                var devices = await _deviceRepository.GetAllAsync();
                dgvDevices.Rows.Clear();

                foreach (var device in devices)
                {
                    dgvDevices.Rows.Add(
                        device.Id,
                        device.Name,
                        device.IpAddress,
                        device.Port,
                        device.Location ?? "N/A",
                        device.IsActive ? "Sí" : "No"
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
