
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private TextBox usernameTextBox = null!;
        private TextBox passwordTextBox = null!;
        private CheckBox showPasswordCheckBox = null!;
        private Label messageLabel = null!;
        private Button loginButton = null!;

        private const string DemoUsername = "admin";
        private const string DemoPassword = "admin123";

        private readonly Color primaryColor =
            Color.FromArgb(25, 55, 90);

        private readonly Color accentColor =
            Color.FromArgb(25, 75, 125);

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "HospitalPro | Hospital Management System Login";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1050, 700);
            MinimumSize = new Size(850, 650);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            AutoScaleMode = AutoScaleMode.Dpi;

            Panel container = new Panel
            {
                Size = new Size(420, 530),
                BackColor = Color.White,
                Anchor = AnchorStyles.None
            };

            Controls.Add(container);
            CenterContainer(container);

            Resize += (sender, e) =>
            {
                CenterContainer(container);
            };

            // Application title
            Label titleLabel = new Label
            {
                Text = "HospitalPro",
                Font = new Font("Segoe UI", 25F, FontStyle.Bold),
                ForeColor = primaryColor,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, 24),
                Size = new Size(360, 58),
                UseCompatibleTextRendering = true
            };

            // Application subtitle
            Label subtitleLabel = new Label
            {
                Text = "Hospital Management System",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(43, 83),
                Size = new Size(334, 36),
                UseCompatibleTextRendering = true
            };

            // Welcome heading
            Label welcomeLabel = new Label
            {
                Text = "Welcome Back!",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 65),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(43, 137),
                Size = new Size(334, 50),
                UseCompatibleTextRendering = true
            };

            // Welcome description
            Label descriptionLabel = new Label
            {
                Text = "Please sign in to access your account.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(43, 187),
                Size = new Size(334, 36),
                UseCompatibleTextRendering = true
            };

            Label usernameLabel = CreateLabel(
                "Username", 43, 238);

            usernameTextBox = new TextBox
            {
                Location = new Point(43, 263),
                Size = new Size(330, 36),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Enter your username",
                MaxLength = 50,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Label passwordLabel = CreateLabel(
                "Password", 43, 313);

            passwordTextBox = new TextBox
            {
                Location = new Point(43, 338),
                Size = new Size(330, 36),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Enter your password",
                UseSystemPasswordChar = true,
                MaxLength = 128,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            showPasswordCheckBox = new CheckBox
            {
                Text = "Show password",
                Location = new Point(43, 383),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                Cursor = Cursors.Hand
            };

            showPasswordCheckBox.CheckedChanged +=
                ShowPasswordCheckBox_CheckedChanged;

            messageLabel = new Label
            {
                Text = "",
                Location = new Point(43, 411),
                Size = new Size(330, 32),
                ForeColor = Color.Firebrick,
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleLeft
            };

            loginButton = new Button
            {
                Text = "SIGN IN",
                Location = new Point(43, 453),
                Size = new Size(330, 44),
                BackColor = accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(35, 100, 155);

            loginButton.Click += LoginButton_Click;

            AcceptButton = loginButton;

            container.Controls.AddRange(new Control[]
            {
                titleLabel,
                subtitleLabel,
                welcomeLabel,
                descriptionLabel,
                usernameLabel,
                usernameTextBox,
                passwordLabel,
                passwordTextBox,
                showPasswordCheckBox,
                messageLabel,
                loginButton
            });

            Label footerLabel = new Label
            {
                Text = "HospitalPro | Educational Project",
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9F),
                Anchor = AnchorStyles.Bottom
            };

            Controls.Add(footerLabel);
            PositionFooter(footerLabel);

            Resize += (sender, e) =>
            {
                PositionFooter(footerLabel);
            };

            Shown += (sender, e) =>
            {
                usernameTextBox.Focus();
            };
        }

        private void CenterContainer(Panel container)
        {
            container.Location = new Point(
                Math.Max(0, (ClientSize.Width -
                    container.Width) / 2),
                Math.Max(0, (ClientSize.Height -
                    container.Height) / 2)
            );
        }

        private void PositionFooter(Label footerLabel)
        {
            footerLabel.Location = new Point(
                Math.Max(0, (ClientSize.Width -
                    footerLabel.Width) / 2),
                Math.Max(0, ClientSize.Height - 35)
            );
        }

        private static Label CreateLabel(
            string text,
            int x,
            int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 55, 75)
            };
        }

        private void ShowPasswordCheckBox_CheckedChanged(
            object? sender,
            EventArgs e)
        {
            passwordTextBox.UseSystemPasswordChar =
                !showPasswordCheckBox.Checked;
        }

        private void LoginButton_Click(
            object? sender,
            EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            messageLabel.Text = "";

            if (string.IsNullOrWhiteSpace(username))
            {
                messageLabel.Text = "Please enter your username.";
                usernameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                messageLabel.Text = "Please enter your password.";
                passwordTextBox.Focus();
                return;
            }

            if (!AuthenticateUser(username, password))
            {
                messageLabel.Text =
                    "Invalid username or password.";

                passwordTextBox.Clear();
                passwordTextBox.Focus();
                return;
            }

            OpenMainApplication(username);
        }

        private bool AuthenticateUser(
            string username,
            string password)
        {
            // Development demonstration authentication.
            // Replace with AuthenticationService and database
            // authentication before production deployment.

            return string.Equals(
                       username,
                       DemoUsername,
                       StringComparison.OrdinalIgnoreCase)
                   && password == DemoPassword;
        }

        private void OpenMainApplication(string username)
        {
            loginButton.Enabled = false;
            Hide();

            try
            {
                using MainForm mainForm = new MainForm(username);
                mainForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The hospital application could not be opened.\n\n" +
                    ex.Message,
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Close();
            }
        }
    }
}
