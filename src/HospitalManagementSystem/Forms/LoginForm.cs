
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms;

public class LoginForm : Form
{
    private TextBox usernameTextBox = null!;
    private TextBox passwordTextBox = null!;
    private CheckBox showPasswordCheckBox = null!;
    private Label messageLabel = null!;

    private const string DemoUsername = "admin";
    private const string DemoPassword = "admin123";

    public LoginForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Hospital Management System | Login";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1050, 700);
        MinimumSize = new Size(850, 600);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10);
        FormBorderStyle = FormBorderStyle.Sizable;

        var container = new Panel
        {
            Size = new Size(420, 490),
            BackColor = Color.White,
            Anchor = AnchorStyles.None,
            Padding = new Padding(35)
        };

        Controls.Add(container);

        container.Location = new Point(
            (ClientSize.Width - container.Width) / 2,
            (ClientSize.Height - container.Height) / 2
        );

        Resize += (_, _) =>
        {
            container.Location = new Point(
                (ClientSize.Width - container.Width) / 2,
                (ClientSize.Height - container.Height) / 2
            );
        };

        var titleLabel = new Label
        {
            Text = "HOSPITALPRO",
            Font = new Font("Segoe UI", 25, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 90),
            AutoSize = true,
            Location = new Point(40, 35)
        };

        var subtitleLabel = new Label
        {
            Text = "Hospital Management System",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new Point(43, 82)
        };

        var welcomeLabel = new Label
        {
            Text = "Welcome Back!",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 45, 65),
            AutoSize = true,
            Location = new Point(43, 145)
        };

        var descriptionLabel = new Label
        {
            Text = "Please sign in to access your account.",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new Point(43, 182)
        };

        var usernameLabel = CreateLabel("Username", 43, 230);

        usernameTextBox = new TextBox
        {
            Location = new Point(43, 255),
            Size = new Size(330, 38),
            Font = new Font("Segoe UI", 11),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Enter your username"
        };

        var passwordLabel = CreateLabel("Password", 43, 310);

        passwordTextBox = new TextBox
        {
            Location = new Point(43, 335),
            Size = new Size(330, 38),
            Font = new Font("Segoe UI", 11),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Enter your password",
            UseSystemPasswordChar = true
        };

        showPasswordCheckBox = new CheckBox
        {
            Text = "Show password",
            Location = new Point(43, 380),
            AutoSize = true,
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.Gray
        };

        showPasswordCheckBox.CheckedChanged += (_, _) =>
        {
            passwordTextBox.UseSystemPasswordChar =
                !showPasswordCheckBox.Checked;
        };

        messageLabel = new Label
        {
            Text = "",
            Location = new Point(43, 405),
            Size = new Size(330, 25),
            ForeColor = Color.Firebrick,
            Font = new Font("Segoe UI", 9)
        };

        var loginButton = new Button
        {
            Text = "SIGN IN",
            Location = new Point(43, 435),
            Size = new Size(330, 42),
            BackColor = Color.FromArgb(25, 75, 125),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        loginButton.FlatAppearance.BorderSize = 0;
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

        var footerLabel = new Label
        {
            Text = "HospitalPro | Educational Project",
            AutoSize = true,
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 9),
            Anchor = AnchorStyles.Bottom
        };

        Controls.Add(footerLabel);

        footerLabel.Location = new Point(
            (ClientSize.Width - footerLabel.Width) / 2,
            ClientSize.Height - 40
        );

        Resize += (_, _) =>
        {
            footerLabel.Location = new Point(
                (ClientSize.Width - footerLabel.Width) / 2,
                ClientSize.Height - 40
            );
        };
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
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(45, 55, 75)
        };
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        string username = usernameTextBox.Text.Trim();
        string password = passwordTextBox.Text;

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            messageLabel.Text = "Please enter your username and password.";
            return;
        }

        if (username == DemoUsername && password == DemoPassword)
        {
            Hide();

            using (var mainForm = new MainForm(username))
            {
                mainForm.ShowDialog();
            }

            Close();
            return;
        }

        messageLabel.Text = "Invalid username or password.";
        passwordTextBox.Clear();
        passwordTextBox.Focus();
    }
}
