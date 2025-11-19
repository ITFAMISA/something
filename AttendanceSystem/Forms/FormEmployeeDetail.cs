using AttendanceSystem.Models;
using AttendanceSystem.Models.Enums;
using AttendanceSystem.Repositories.Interfaces;

namespace AttendanceSystem.Forms
{
    public partial class FormEmployeeDetail : Form
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IRepository<Department> _departmentRepository;

        private int? _employeeId;
        private TextBox txtEmployeeId;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cmbDepartment;
        private TextBox txtPosition;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private DateTimePicker dtpHireDate;
        private ComboBox cmbStatus;
        private Button btnSave;
        private Button btnCancel;

        public FormEmployeeDetail(IEmployeeRepository employeeRepository, IRepository<Department> departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Detalle de Empleado";
            this.Size = new Size(500, 550);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int y = 20;

            AddField("ID Empleado (Dispositivo):", ref txtEmployeeId, ref y);
            AddField("Nombre:", ref txtFirstName, ref y);
            AddField("Apellido:", ref txtLastName, ref y);
            AddField("Puesto:", ref txtPosition, ref y);
            AddField("Email:", ref txtEmail, ref y);
            AddField("Teléfono:", ref txtPhone, ref y);

            // Departamento
            var lblDept = new Label { Text = "Departamento:", Location = new Point(20, y), AutoSize = true };
            this.Controls.Add(lblDept);

            cmbDepartment = new ComboBox
            {
                Location = new Point(20, y + 20),
                Size = new Size(440, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(cmbDepartment);
            y += 60;

            // Fecha de contratación
            var lblHire = new Label { Text = "Fecha de Contratación:", Location = new Point(20, y), AutoSize = true };
            this.Controls.Add(lblHire);

            dtpHireDate = new DateTimePicker
            {
                Location = new Point(20, y + 20),
                Size = new Size(200, 25)
            };
            this.Controls.Add(dtpHireDate);
            y += 60;

            // Estado
            var lblStatus = new Label { Text = "Estado:", Location = new Point(20, y), AutoSize = true };
            this.Controls.Add(lblStatus);

            cmbStatus = new ComboBox
            {
                Location = new Point(20, y + 20),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(Enum.GetNames(typeof(EmployeeStatus)));
            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(cmbStatus);
            y += 60;

            // Botones
            btnSave = new Button
            {
                Text = "Guardar",
                Location = new Point(260, y),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "Cancelar",
                Location = new Point(370, y),
                Size = new Size(100, 35)
            };
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);

            this.Load += FormEmployeeDetail_Load;
        }

        private void AddField(string label, ref TextBox textBox, ref int y)
        {
            var lbl = new Label { Text = label, Location = new Point(20, y), AutoSize = true };
            this.Controls.Add(lbl);

            textBox = new TextBox { Location = new Point(20, y + 20), Size = new Size(440, 25) };
            this.Controls.Add(textBox);

            y += 60;
        }

        private async void FormEmployeeDetail_Load(object? sender, EventArgs e)
        {
            await LoadDepartmentsAsync();

            if (_employeeId.HasValue)
            {
                await LoadEmployeeDataAsync(_employeeId.Value);
            }
        }

        private async Task LoadDepartmentsAsync()
        {
            var departments = await _departmentRepository.GetAllAsync();

            cmbDepartment.Items.Clear();
            cmbDepartment.DisplayMember = "Name";
            cmbDepartment.ValueMember = "Id";

            foreach (var dept in departments)
            {
                cmbDepartment.Items.Add(dept);
            }

            if (cmbDepartment.Items.Count > 0)
                cmbDepartment.SelectedIndex = 0;
        }

        public async void LoadEmployee(int employeeId)
        {
            _employeeId = employeeId;
        }

        private async Task LoadEmployeeDataAsync(int employeeId)
        {
            try
            {
                var employee = await _employeeRepository.GetByIdAsync(employeeId);

                if (employee != null)
                {
                    txtEmployeeId.Text = employee.EmployeeId;
                    txtFirstName.Text = employee.FirstName;
                    txtLastName.Text = employee.LastName;
                    txtPosition.Text = employee.Position;
                    txtEmail.Text = employee.Email;
                    txtPhone.Text = employee.Phone;
                    dtpHireDate.Value = employee.HireDate ?? DateTime.Now;
                    cmbStatus.SelectedItem = employee.Status.ToString();

                    if (employee.DepartmentId.HasValue)
                    {
                        for (int i = 0; i < cmbDepartment.Items.Count; i++)
                        {
                            var dept = (Department)cmbDepartment.Items[i];
                            if (dept.Id == employee.DepartmentId.Value)
                            {
                                cmbDepartment.SelectedIndex = i;
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar empleado: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEmployeeId.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("Por favor complete los campos obligatorios", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Employee employee;

                if (_employeeId.HasValue)
                {
                    employee = await _employeeRepository.GetByIdAsync(_employeeId.Value) ?? new Employee();
                }
                else
                {
                    employee = new Employee();
                }

                employee.EmployeeId = txtEmployeeId.Text.Trim();
                employee.FirstName = txtFirstName.Text.Trim();
                employee.LastName = txtLastName.Text.Trim();
                employee.Position = txtPosition.Text.Trim();
                employee.Email = txtEmail.Text.Trim();
                employee.Phone = txtPhone.Text.Trim();
                employee.HireDate = dtpHireDate.Value;
                employee.Status = Enum.Parse<EmployeeStatus>(cmbStatus.SelectedItem?.ToString() ?? "Active");

                if (cmbDepartment.SelectedItem is Department dept)
                {
                    employee.DepartmentId = dept.Id;
                }

                if (_employeeId.HasValue)
                {
                    employee.UpdatedAt = DateTime.Now;
                    await _employeeRepository.UpdateAsync(employee);
                }
                else
                {
                    await _employeeRepository.AddAsync(employee);
                }

                MessageBox.Show("Empleado guardado correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
