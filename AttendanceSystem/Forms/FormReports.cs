namespace AttendanceSystem.Forms
{
    public partial class FormReports : Form
    {
        public FormReports()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Generación de Reportes";
            this.Size = new Size(900, 600);

            var lblTitle = new Label
            {
                Text = "Generación de Reportes",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            var lblInfo = new Label
            {
                Text = "Seleccione el tipo de reporte que desea generar:",
                Location = new Point(20, 80),
                AutoSize = true
            };
            this.Controls.Add(lblInfo);
        }
    }
}
