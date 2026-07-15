using nawab_sweets.Repositories;
using nawab_sweets.Services;
using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace nawab_sweets.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;

        // Code to allow dragging the borderless window
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService(new UserRepository());
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Dynamically load the generated fast food background image if present
            string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Resources\bg_fastfood.png");
            if (File.Exists(imagePath))
            {
                this.BackgroundImage = Image.FromFile(imagePath);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter both username and password.");
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Logging in...";

            try
            {
                var user = await _authService.LoginAsync(username, password);

                if (user == null)
                {
                    ShowError("Invalid username or password.");
                    return;
                }

                // Set active user on the log singleton
                ActivityLogService.Instance.CurrentUserId   = user.UserId;
                ActivityLogService.Instance.CurrentUsername = user.Username;
                await ActivityLogService.Instance.LogAsync("LOGIN", $"User '{user.Username}' logged in.", "User", user.UserId);

                Form dashboard;
                if (user.Role == nawab_sweets.Model_classes.Role.Admin)
                    dashboard = new OwnerDashboardForm(user);
                else
                    dashboard = new ManagerDashboardForm(user);

                dashboard.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ShowError("Unable to log in right now. Please try again.");
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Login";
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
