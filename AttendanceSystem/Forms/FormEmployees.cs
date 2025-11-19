using Microsoft.Extensions.DependencyInjection;
using AttendanceSystem.Models;
using AttendanceSystem.Repositories.Interfaces;

namespace AttendanceSystem.Forms
{
    public partial class FormEmployees : Form
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IServiceProvider _serviceProvider;

        private DataGridView dgvEmployees;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;

        public FormEmployees(IEmployeeRepository employeeRepository, IServiceProvider serviceProvider)
        {
            _employeeRepository = employeeRepository;
            _serviceProvider = serviceProvider;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Empleados";
            this.Size = new Size(1000, 600);

            var lblTitle = new Label
            {
                Text = "Gestión de Empleados",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // Búsqueda
            var lblSearch = new Label
            {
                Text = "Buscar:",
                Location = new Point(20, 70),
                AutoSize = true
            };
            this.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(80, 67),
                Size = new Size(300, 25)
            };
            txtSearch.TextChanged += (s, e) => FilterEmployees();
            this.Controls.Add(txtSearch);

            // Botones
            btnAdd = new Button
            {
                Text = "Agregar",
                Location = new Point(400, 65),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            btnEdit = new Button
            {
                Text = "Editar",
                Location = new Point(510, 65),
                Size = new Size(100, 30)
            };
            btnEdit.Click += BtnEdit_Click;
            this.Controls.Add(btnEdit);

            btnDelete = new Button
            {
                Text = "Eliminar",
                Location = new Point(620, 65),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(239, 68, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            btnRefresh = new Button
            {
                Text = "Actualizar",
                Location = new Point(730, 65),
                Size = new Size(100, 30)
            };
            btnRefresh.Click += async (s, e) => await LoadEmployeesAsync();
            this.Controls.Add(btnRefresh);

            // DataGridView
            dgvEmployees = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(950, 440),
                BackgroundColor = Color.White,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            dgvEmployees.Columns.Add("Id", "ID");
            dgvEmployees.Columns.Add("EmployeeId", "ID Empleado");
            dgvEmployees.Columns.Add("FullName", "Nombre Completo");
            dgvEmployees.Columns.Add("Department", "Departamento");
            dgvEmployees.Columns.Add("Position", "Puesto");
            dgvEmployees.Columns.Add("Email", "Email");
            dgvEmployees.Columns.Add("Status", "Estado");

            dgvEmployees.Columns["Id"].Visible = false;

            this.Controls.Add(dgvEmployees);

            this.Load += async (s, e) => await LoadEmployeesAsync();
        }

        private async Task LoadEmployeesAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetAllAsync();

                dgvEmployees.Rows.Clear();

                foreach (var emp in employees)
                {
                    dgvEmployees.Rows.Add(
                        emp.Id,
                        emp.EmployeeId,
                        emp.FullName,
                        emp.Department?.Name ?? "N/A",
                        emp.Position ?? "N/A",
                        emp.Email ?? "N/A",
                        emp.Status.ToString()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empleados: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterEmployees()
        {
            var searchText = txtSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvEmployees.Rows)
            {
                var visible = string.IsNullOrEmpty(searchText) ||
                    row.Cells["EmployeeId"].Value?.ToString()?.ToLower().Contains(searchText) == true ||
                    row.Cells["FullName"].Value?.ToString()?.ToLower().Contains(searchText) == true;

                row.Visible = visible;
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<FormEmployeeDetail>();
            if (form.ShowDialog() == DialogResult.OK)
            {
                _ = LoadEmployeesAsync();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un empleado para editar", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var employeeId = (int)dgvEmployees.SelectedRows[0].Cells["Id"].Value;
            var form = _serviceProvider.GetRequiredService<FormEmployeeDetail>();
            form.LoadEmployee(employeeId);

            if (form.ShowDialog() == DialogResult.OK)
            {
                _ = LoadEmployeesAsync();
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un empleado para eliminar", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("¿Está seguro de eliminar este empleado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var employeeId = (int)dgvEmployees.SelectedRows[0].Cells["Id"].Value;
                    var employee = await _employeeRepository.GetByIdAsync(employeeId);

                    if (employee != null)
                    {
                        await _employeeRepository.DeleteAsync(employee);
                        MessageBox.Show("Empleado eliminado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadEmployeesAsync();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
