namespace AttendanceSystem.Forms
{
    public partial class FormSchedules : Form
    {
        public FormSchedules()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Horarios";
            this.Size = new Size(900, 600);

            var lblTitle = new Label
            {
                Text = "Gestión de Horarios de Empleados",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);
        }
    }
}
