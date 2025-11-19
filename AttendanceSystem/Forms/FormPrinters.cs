namespace AttendanceSystem.Forms
{
    public partial class FormPrinters : Form
    {
        private DataGridView dgvPrinters;

        public FormPrinters()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Impresoras";
            this.Size = new Size(800, 600);

            var lblTitle = new Label
            {
                Text = "Gestión de Impresoras Térmicas",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            dgvPrinters = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(750, 480),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            dgvPrinters.Columns.Add("Name", "Nombre");
            dgvPrinters.Columns.Add("PrinterName", "Impresora del Sistema");
            dgvPrinters.Columns.Add("IsActive", "Activo");

            this.Controls.Add(dgvPrinters);
        }
    }
}
