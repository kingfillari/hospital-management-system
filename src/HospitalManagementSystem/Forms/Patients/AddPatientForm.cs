
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Patients;

public class AddPatientForm : PatientForm
{
    private TextBox nameTextBox = null!;
    private ComboBox genderComboBox = null!;
    private DateTimePicker dateOfBirthPicker = null!;
    private TextBox phoneTextBox = null!;
    private TextBox emailTextBox = null!;
    private ComboBox bloodGroupComboBox = null!;
    private TextBox addressTextBox = null!;

    public AddPatientForm() : base("Register New Patient")
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        var header = new Label
        {
            Text = "Register New Patient",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 90),
            Location = new Point(30, 20),
            AutoSize = true
        };

        var description = new Label
        {
            Text = "Enter the patient's information below.",
            Location = new Point(33, 65),
            AutoSize = true,
            ForeColor = Color.Gray
        };

        Controls.Add(header);
        Controls.Add(description);

        nameTextBox = new TextBox();
        genderComboBox = new ComboBox();
        dateOfBirthPicker = new DateTimePicker();
        phoneTextBox = new TextBox();
        emailTextBox = new TextBox();
        bloodGroupComboBox = new ComboBox();
        addressTextBox = new TextBox();

        AddField("Full Name *", nameTextBox, 115, 250);

        genderComboBox.DropDownStyle =
            ComboBoxStyle.DropDownList;

        genderComboBox.Items.AddRange(
            new object[] { "Male", "Female", "Other" });

        AddField("Gender *", genderComboBox, 175, 250);

        dateOfBirthPicker.Format =
            DateTimePickerFormat.Short;

        dateOfBirthPicker.MaxDate = DateTime.Today;
        dateOfBirthPicker.Value = DateTime.Today.AddYears(-20);

        AddField("Date of Birth *", dateOfBirthPicker, 235, 250);

        AddField("Phone Number *", phoneTextBox, 295, 250);

        emailTextBox.PlaceholderText = "example@email.com";

        AddField("Email Address", emailTextBox, 355, 250);

        bloodGroupComboBox.DropDownStyle =
            ComboBoxStyle.DropDownList;

        bloodGroupComboBox.Items.AddRange(
            new object[]
            {
                "Unknown", "A+", "A-", "B+", "B-",
                "AB+", "AB-", "O+", "O-"
            });

        bloodGroupComboBox.SelectedIndex = 0;

        AddField("Blood Group", bloodGroupComboBox, 415, 250);

        addressTextBox.Multiline = true;
        addressTextBox.Height = 65;

        AddField("Address *", addressTextBox, 475, 250);

        var saveButton = new Button
        {
            Text = "SAVE PATIENT",
            Location = new Point(250, 565),
            Size = new Size(180, 42),
            BackColor = Color.FromArgb(30, 130, 95),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        var clearButton = new Button
        {
            Text = "CLEAR",
            Location = new Point(445, 565),
            Size = new Size(130, 42),
            BackColor = Color.FromArgb(95, 105, 125),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        var cancelButton = new Button
        {
            Text = "CANCEL",
            Location = new Point(590, 565),
            Size = new Size(130, 42),
            BackColor = Color.FromArgb(190, 55, 65),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        saveButton.FlatAppearance.BorderSize = 0;
        clearButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatAppearance.BorderSize = 0;

        saveButton.Click += SavePatient;
        clearButton.Click += (_, _) => ClearFields();
        cancelButton.Click += (_, _) => Close();

        Controls.AddRange(new Control[]
        {
            saveButton,
            clearButton,
            cancelButton
        });

        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    private void AddField(
        string labelText,
        Control input,
        int top,
        int width)
    {
        var label = new Label
        {
            Text = labelText,
            Location = new Point(35, top),
            AutoSize = true,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            ForeColor = Color.FromArgb(45, 55, 75)
        };

        input.Location = new Point(250, top - 5);
        input.Size = new Size(width, 30);
        input.Font = new Font("Segoe UI", 10);

        if (input is TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        if (input is ComboBox comboBox)
        {
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        Controls.Add(label);
        Controls.Add(input);
    }

    private void SavePatient(object? sender, EventArgs e)
    {
        string fullName = nameTextBox.Text.Trim();
        string phone = phoneTextBox.Text.Trim();
        string address = addressTextBox.Text.Trim();
        string email = emailTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(fullName) ||
            genderComboBox.SelectedIndex < 0 ||
            string.IsNullOrWhiteSpace(phone) ||
            string.IsNullOrWhiteSpace(address))
        {
            MessageBox.Show(
                "Please complete all required fields.",
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        if (fullName.Length < 2)
        {
            MessageBox.Show("Please enter a valid patient name.");
            return;
        }

        if (phone.Length < 7 ||
            phone.Any(c => !char.IsDigit(c) && c != '+' && c != '-' && c != ' '))
        {
            MessageBox.Show("Please enter a valid phone number.");
            return;
        }

        if (!string.IsNullOrWhiteSpace(email) &&
            !System.Net.Mail.MailAddress.TryCreate(email, out _))
        {
            MessageBox.Show("Please enter a valid email address.");
            return;
        }

var patient = new PatientForm.PatientRecord
        {
            PatientId = GeneratePatientId(),
            FullName = fullName,
            Gender = genderComboBox.Text,
            DateOfBirth = dateOfBirthPicker.Value.Date,
            Phone = phone,
            Email = email,
            BloodGroup = bloodGroupComboBox.Text,
            Address = address,
            RegistrationDate = DateTime.Now
        };

        Patients.Add(patient);

        MessageBox.Show(
            $"Patient registered successfully!\nPatient ID: {patient.PatientId}",
            "Registration Successful",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void ClearFields()
    {
        nameTextBox.Clear();
        genderComboBox.SelectedIndex = -1;
        dateOfBirthPicker.Value = DateTime.Today.AddYears(-20);
        phoneTextBox.Clear();
        emailTextBox.Clear();
        bloodGroupComboBox.SelectedIndex = 0;
        addressTextBox.Clear();
        nameTextBox.Focus();
    }
}
