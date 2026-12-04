
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Patients;

public class EditPatientForm : PatientForm
{
    private readonly PatientRecord _patient;

    private TextBox nameTextBox = null!;
    private ComboBox genderComboBox = null!;
    private DateTimePicker dateOfBirthPicker = null!;
    private TextBox phoneTextBox = null!;
    private TextBox emailTextBox = null!;
    private ComboBox bloodGroupComboBox = null!;
    private TextBox addressTextBox = null!;

public EditPatientForm(PatientForm.PatientRecord patient)        : base("Edit Patient Information")
    {
        _patient = patient;
        InitializeComponent();
        LoadPatientInformation();
    }

    private void InitializeComponent()
    {
        Size = new Size(850, 650);

        var title = new Label
        {
            Text = "Edit Patient Information",
            Location = new Point(30, 20),
            AutoSize = true,
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 90)
        };

        var patientIdLabel = new Label
        {
            Text = $"Patient ID: {_patient.PatientId}",
            Location = new Point(35, 70),
            AutoSize = true,
            ForeColor = Color.FromArgb(30, 110, 190),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        Controls.Add(title);
        Controls.Add(patientIdLabel);

        nameTextBox = new TextBox();
        genderComboBox = new ComboBox();
        dateOfBirthPicker = new DateTimePicker();
        phoneTextBox = new TextBox();
        emailTextBox = new TextBox();
        bloodGroupComboBox = new ComboBox();
        addressTextBox = new TextBox();

        AddField("Full Name *", nameTextBox, 120);

        genderComboBox.Items.AddRange(
            new object[] { "Male", "Female", "Other" });

        AddField("Gender *", genderComboBox, 180);

        dateOfBirthPicker.Format = DateTimePickerFormat.Short;
        dateOfBirthPicker.MaxDate = DateTime.Today;

        AddField("Date of Birth *", dateOfBirthPicker, 240);

        AddField("Phone Number *", phoneTextBox, 300);

        AddField("Email Address", emailTextBox, 360);

        bloodGroupComboBox.Items.AddRange(
            new object[]
            {
                "Unknown", "A+", "A-", "B+", "B-",
                "AB+", "AB-", "O+", "O-"
            });

        AddField("Blood Group", bloodGroupComboBox, 420);

        addressTextBox.Multiline = true;
        addressTextBox.Height = 55;

        AddField("Address *", addressTextBox, 480);

        var updateButton = new Button
        {
            Text = "UPDATE PATIENT",
            Location = new Point(250, 555),
            Size = new Size(180, 42),
            BackColor = Color.FromArgb(30, 110, 190),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        var cancelButton = new Button
        {
            Text = "CANCEL",
            Location = new Point(450, 555),
            Size = new Size(130, 42),
            BackColor = Color.FromArgb(190, 55, 65),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        updateButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatAppearance.BorderSize = 0;

        updateButton.Click += UpdatePatient;
        cancelButton.Click += (_, _) => Close();

        Controls.Add(updateButton);
        Controls.Add(cancelButton);

        AcceptButton = updateButton;
        CancelButton = cancelButton;
    }

    private void AddField(string labelText, Control input, int top)
    {
        var label = new Label
        {
            Text = labelText,
            Location = new Point(35, top),
            AutoSize = true,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        input.Location = new Point(250, top - 5);
        input.Size = new Size(400, 30);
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

    private void LoadPatientInformation()
    {
        nameTextBox.Text = _patient.FullName;
        genderComboBox.SelectedItem = _patient.Gender;
        dateOfBirthPicker.Value = _patient.DateOfBirth;
        phoneTextBox.Text = _patient.Phone;
        emailTextBox.Text = _patient.Email;
        bloodGroupComboBox.SelectedItem = _patient.BloodGroup;
        addressTextBox.Text = _patient.Address;
    }

    private void UpdatePatient(object? sender, EventArgs e)
    {
        string name = nameTextBox.Text.Trim();
        string phone = phoneTextBox.Text.Trim();
        string email = emailTextBox.Text.Trim();
        string address = addressTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(name) ||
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

        if (name.Length < 2)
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

        _patient.FullName = name;
        _patient.Gender = genderComboBox.Text;
        _patient.DateOfBirth = dateOfBirthPicker.Value.Date;
        _patient.Phone = phone;
        _patient.Email = email;
        _patient.BloodGroup = bloodGroupComboBox.Text;
        _patient.Address = address;

        MessageBox.Show(
            "Patient information updated successfully.",
            "Update Successful",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }
}
