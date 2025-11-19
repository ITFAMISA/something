namespace AttendanceSystem.Forms
{
    public partial class FormPrinterConfig : Form
    {
        public FormPrinterConfig()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Configuración de Impresora";
            this.Size = new Size(500, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            var lblTitle = new Label
            {
                Text = "Configurar Impresora Térmica",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);
        }
    }
}
