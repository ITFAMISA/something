namespace AttendanceSystem.Forms
{
    public partial class FormUsers : Form
    {
        private DataGridView dgvUsers;

        public FormUsers()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Usuarios";
            this.Size = new Size(800, 600);

            var lblTitle = new Label
            {
                Text = "Gestión de Usuarios del Sistema",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            dgvUsers = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(750, 480),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            dgvUsers.Columns.Add("Username", "Usuario");
            dgvUsers.Columns.Add("FullName", "Nombre Completo");
            dgvUsers.Columns.Add("Role", "Rol");
            dgvUsers.Columns.Add("IsActive", "Activo");

            this.Controls.Add(dgvUsers);
        }
    }
}
