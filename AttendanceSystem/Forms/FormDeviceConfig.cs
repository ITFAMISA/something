namespace AttendanceSystem.Forms
{
    public partial class FormDeviceConfig : Form
    {
        public FormDeviceConfig()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Configuración de Dispositivo";
            this.Size = new Size(500, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            var lblTitle = new Label
            {
                Text = "Configurar Dispositivo ZKTeco",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);
        }
    }
}
