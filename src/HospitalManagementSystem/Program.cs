
namespace HospitalManagementSystem;

internal static class Program
{
    /// <summary>
    /// Main application entry point.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.Run(CreateStartupForm());
    }

    /// <summary>
    /// Creates the initial Hospital Management System window.
    /// </summary>
    private static Form CreateStartupForm()
    {
        var form = new Form
        {
            Text = "Hospital Management System",
            StartPosition = FormStartPosition.CenterScreen,
            Size = new Size(1100, 700),
            MinimumSize = new Size(850, 550),
            BackColor = Color.FromArgb(245, 247, 250),
            Font = new Font("Segoe UI", 10),
            FormBorderStyle = FormBorderStyle.Sizable
        };

        var titleLabel = new Label
        {
            Text = "HOSPITAL MANAGEMENT SYSTEM",
            AutoSize = true,
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 90),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var subtitleLabel = new Label
        {
            Text = "Hospital Information and Management Application",
            AutoSize = true,
            Font = new Font("Segoe UI", 12),
            ForeColor = Color.FromArgb(90, 100, 115)
        };

        var statusLabel = new Label
        {
            Text = "Application initialized successfully.",
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
            ForeColor = Color.FromArgb(35, 130, 85)
        };

        var contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 247, 250)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(30),
            BackColor = Color.FromArgb(245, 247, 250)
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 45));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 25));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 30));

        var headerPanel = new Panel
        {
            Dock = DockStyle.Fill
        };

        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);

        headerPanel.Resize += (_, _) =>
        {
            titleLabel.Left =
                (headerPanel.ClientSize.Width - titleLabel.Width) / 2;

            titleLabel.Top = 65;

            subtitleLabel.Left =
                (headerPanel.ClientSize.Width - subtitleLabel.Width) / 2;

            subtitleLabel.Top = titleLabel.Bottom + 20;
        };

        var statusPanel = new Panel
        {
            Dock = DockStyle.Fill
        };

        statusPanel.Controls.Add(statusLabel);

        statusPanel.Resize += (_, _) =>
        {
            statusLabel.Left = 10;
            statusLabel.Top = 25;
        };

        layout.Controls.Add(headerPanel, 0, 0);
        layout.Controls.Add(contentPanel, 0, 1);
        layout.Controls.Add(statusPanel, 0, 2);

        form.Controls.Add(layout);

        return form;
    }
}
