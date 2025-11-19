using Microsoft.Extensions.DependencyInjection;
using AttendanceSystem.Repositories.Interfaces;
using AttendanceSystem.Models;

namespace AttendanceSystem.Forms
{
    public partial class FormLogin : Form
    {
        private readonly IUserRepository _userRepository;
        private readonly IServiceProvider _serviceProvider;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;

        public User? LoggedInUser { get; private set; }

        public FormLogin(IUserRepository userRepository, IServiceProvider serviceProvider)
        {
            _userRepository = userRepository;
            _serviceProvider = serviceProvider;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Asistencia - Iniciar Sesión";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Título
            lblTitle = new Label
            {
                Text = "SISTEMA DE ASISTENCIA",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(50, 20),
                Size = new Size(300, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            // Label Username
            lblUsername = new Label
            {
                Text = "Usuario:",
                Location = new Point(50, 80),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblUsername);

            // TextBox Username
            txtUsername = new TextBox
            {
                Location = new Point(50, 105),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtUsername);

            // Label Password
            lblPassword = new Label
            {
                Text = "Contraseña:",
                Location = new Point(50, 140),
                Size = new Size(100, 20)
            };
            this.Controls.Add(lblPassword);

            // TextBox Password
            txtPassword = new TextBox
            {
                Location = new Point(50, 165),
                Size = new Size(300, 25),
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 10)
            };
            txtPassword.KeyPress += TxtPassword_KeyPress;
            this.Controls.Add(txtPassword);

            // Button Login
            btnLogin = new Button
            {
                Text = "Iniciar Sesión",
                Location = new Point(120, 210),
                Size = new Size(160, 35),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);
        }

        private void TxtPassword_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }

        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                var username = txtUsername.Text.Trim();
                var password = txtPassword.Text;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Por favor ingrese usuario y contraseña", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnLogin.Enabled = false;
                btnLogin.Text = "Validando...";

                // Validar credenciales
                bool isValid = await _userRepository.ValidateCredentialsAsync(username, password);

                if (isValid)
                {
                    LoggedInUser = await _userRepository.GetByUsernameAsync(username);

                    if (LoggedInUser != null)
                    {
                        // Actualizar último login
                        LoggedInUser.LastLogin = DateTime.Now;
                        await _userRepository.UpdateAsync(LoggedInUser);

                        // Abrir formulario principal
                        this.Hide();
                        var mainForm = _serviceProvider.GetRequiredService<FormMain>();
                        mainForm.SetLoggedInUser(LoggedInUser);
                        mainForm.FormClosed += (s, args) => this.Close();
                        mainForm.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos", "Error de Autenticación",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar sesión: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Iniciar Sesión";
            }
        }
    }
}
