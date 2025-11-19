namespace AttendanceSystem.Forms
{
    public partial class FormSettings : Form
    {
        public FormSettings()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Configuración General";
            this.Size = new Size(700, 600);

            var lblTitle = new Label
            {
                Text = "Configuración General del Sistema",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);
        }
    }
}
