using System;
using System.Drawing;
using System.Windows.Forms;

namespace MzansiPayrollSystem
{
    public partial class Form1 : Form
    {
        private readonly PayrollCalculator payrollCalculator;

        private TextBox txtContractorName = null!;
        private TextBox txtHoursWorked = null!;
        private TextBox txtDependents = null!;

        private TextBox txtGrossPay = null!;
        private TextBox txtUifDeduction = null!;
        private TextBox txtPayeDeduction = null!;
        private TextBox txtMembershipFee = null!;
        private TextBox txtTotalDeductions = null!;
        private TextBox txtNetPay = null!;

        private Button btnCalculate = null!;
        private Button btnReset = null!;
        private Button btnExit = null!;

        public Form1()
        {
            InitializeComponent();
            payrollCalculator = new PayrollCalculator();
            BuildFormInterface();
        }

        private void BuildFormInterface()
        {
            SuspendLayout();
            Controls.Clear();

            Text = "Mzansi Tech Contractors Payroll System";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1000, 590);
            BackColor = Color.FromArgb(240, 244, 248);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            Color headerColor = Color.FromArgb(16, 64, 125);
            Color accentColor = Color.FromArgb(0, 120, 212);
            Color cardBackColor = Color.White;
            Color labelColor = Color.FromArgb(40, 40, 40);

            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 95,
                BackColor = headerColor
            };

            Label lblTitle = new Label
            {
                Text = "Mzansi Tech Contractors",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(290, 18)
            };

            Label lblSubtitle = new Label
            {
                Text = "Payroll System",
                ForeColor = Color.FromArgb(220, 230, 245),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(432, 58)
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);
            Controls.Add(headerPanel);

            Panel inputCard = CreateCardPanel("Contractor Details", 40, 125, 430, 385, accentColor, cardBackColor);
            Panel outputCard = CreateCardPanel("Payroll Results", 530, 125, 430, 385, accentColor, cardBackColor);

            BuildInputSection(inputCard, labelColor);
            BuildOutputSection(outputCard, labelColor);

            Controls.Add(inputCard);
            Controls.Add(outputCard);

            ResumeLayout(false);
        }

        private Panel CreateCardPanel(string title, int x, int y, int width, int height, Color accentColor, Color backColor)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = backColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel topAccent = new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = accentColor
            };

            Label lblSectionTitle = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(20, 45, 75),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(22, 20)
            };

            card.Controls.Add(topAccent);
            card.Controls.Add(lblSectionTitle);

            return card;
        }

        private void BuildInputSection(Panel inputCard, Color labelColor)
        {
            TableLayoutPanel inputTable = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 3,
                Location = new Point(25, 70),
                Size = new Size(375, 160),
                BackColor = Color.Transparent
            };

            inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            inputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            inputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            inputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

            Label lblContractorName = CreateFieldLabel("Contractor Name", labelColor);
            txtContractorName = CreateInputTextBox();

            Label lblHoursWorked = CreateFieldLabel("Hours Worked", labelColor);
            txtHoursWorked = CreateInputTextBox();

            Label lblDependents = CreateFieldLabel("Number of Dependents", labelColor);
            txtDependents = CreateInputTextBox();

            inputTable.Controls.Add(lblContractorName, 0, 0);
            inputTable.Controls.Add(txtContractorName, 1, 0);

            inputTable.Controls.Add(lblHoursWorked, 0, 1);
            inputTable.Controls.Add(txtHoursWorked, 1, 1);

            inputTable.Controls.Add(lblDependents, 0, 2);
            inputTable.Controls.Add(txtDependents, 1, 2);

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Location = new Point(25, 265),
                Size = new Size(375, 45),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            btnCalculate = CreateButton("Calculate Net Pay", 160, Color.FromArgb(0, 120, 212), Color.White);
            btnCalculate.Click += btnCalculate_Click;

            btnReset = CreateButton("Reset", 90, Color.FromArgb(108, 117, 125), Color.White);
            btnReset.Click += btnReset_Click;

            btnExit = CreateButton("Exit", 90, Color.FromArgb(220, 53, 69), Color.White);
            btnExit.Click += btnExit_Click;

            buttonPanel.Controls.Add(btnCalculate);
            buttonPanel.Controls.Add(btnReset);
            buttonPanel.Controls.Add(btnExit);

            Label lblInfo = new Label
            {
                Text = $"Hourly Rate: {FormatCurrency(PayrollCalculator.HourlyRate)} per hour",
                ForeColor = Color.FromArgb(90, 90, 90),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                AutoSize = true,
                Location = new Point(27, 330)
            };

            inputCard.Controls.Add(inputTable);
            inputCard.Controls.Add(buttonPanel);
            inputCard.Controls.Add(lblInfo);
        }

        private void BuildOutputSection(Panel outputCard, Color labelColor)
        {
            TableLayoutPanel outputTable = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 6,
                Location = new Point(25, 70),
                Size = new Size(375, 245),
                BackColor = Color.Transparent
            };

            outputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            outputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));

            for (int i = 0; i < 6; i++)
            {
                outputTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            }

            Label lblGrossPay = CreateFieldLabel("Gross Pay", labelColor);
            txtGrossPay = CreateOutputTextBox();

            Label lblUifDeduction = CreateFieldLabel("UIF Deduction", labelColor);
            txtUifDeduction = CreateOutputTextBox();

            Label lblPayeDeduction = CreateFieldLabel("PAYE Deduction", labelColor);
            txtPayeDeduction = CreateOutputTextBox();

            Label lblMembershipFee = CreateFieldLabel("Membership Fee", labelColor);
            txtMembershipFee = CreateOutputTextBox();

            Label lblTotalDeductions = CreateFieldLabel("Total Deductions", labelColor);
            txtTotalDeductions = CreateOutputTextBox();

            Label lblNetPay = CreateFieldLabel("Net Pay", labelColor);
            txtNetPay = CreateOutputTextBox();
            txtNetPay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtNetPay.BackColor = Color.FromArgb(232, 245, 233);

            outputTable.Controls.Add(lblGrossPay, 0, 0);
            outputTable.Controls.Add(txtGrossPay, 1, 0);

            outputTable.Controls.Add(lblUifDeduction, 0, 1);
            outputTable.Controls.Add(txtUifDeduction, 1, 1);

            outputTable.Controls.Add(lblPayeDeduction, 0, 2);
            outputTable.Controls.Add(txtPayeDeduction, 1, 2);

            outputTable.Controls.Add(lblMembershipFee, 0, 3);
            outputTable.Controls.Add(txtMembershipFee, 1, 3);

            outputTable.Controls.Add(lblTotalDeductions, 0, 4);
            outputTable.Controls.Add(txtTotalDeductions, 1, 4);

            outputTable.Controls.Add(lblNetPay, 0, 5);
            outputTable.Controls.Add(txtNetPay, 1, 5);

            Label lblSummary = new Label
            {
                Text = "All values are calculated automatically based on the entered details.",
                ForeColor = Color.FromArgb(90, 90, 90),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                AutoSize = false,
                Size = new Size(375, 40),
                Location = new Point(25, 325)
            };

            outputCard.Controls.Add(outputTable);
            outputCard.Controls.Add(lblSummary);
        }

        private Label CreateFieldLabel(string text, Color labelColor)
        {
            return new Label
            {
                Text = text,
                ForeColor = labelColor,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill,
                AutoSize = false
            };
        }

        private TextBox CreateInputTextBox()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(3, 10, 3, 10)
            };
        }

        private TextBox CreateOutputTextBox()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(248, 250, 252),
                TextAlign = HorizontalAlignment.Right,
                Margin = new Padding(3, 8, 3, 8)
            };
        }

        private Button CreateButton(string text, int width, Color backColor, Color foreColor)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(width, 40),
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Margin = new Padding(0, 0, 12, 0),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void btnCalculate_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal hoursWorked, out int numberOfDependents))
            {
                return;
            }

            decimal grossPay = payrollCalculator.CalculateGrossPay(hoursWorked);
            decimal uifDeduction = payrollCalculator.CalculateUifDeduction(grossPay);
            decimal payeDeduction = payrollCalculator.CalculatePayeDeduction(grossPay, numberOfDependents);
            decimal membershipFee = payrollCalculator.CalculateMembershipFee(grossPay);
            decimal totalDeductions = payrollCalculator.CalculateTotalDeductions(
                uifDeduction,
                payeDeduction,
                membershipFee
            );
            decimal netPay = payrollCalculator.CalculateNetPay(grossPay, totalDeductions);

            txtGrossPay.Text = FormatCurrency(grossPay);
            txtUifDeduction.Text = FormatCurrency(uifDeduction);
            txtPayeDeduction.Text = FormatCurrency(payeDeduction);
            txtMembershipFee.Text = FormatCurrency(membershipFee);
            txtTotalDeductions.Text = FormatCurrency(totalDeductions);
            txtNetPay.Text = FormatCurrency(netPay);
        }

        private bool ValidateInputs(out decimal hoursWorked, out int numberOfDependents)
        {
            hoursWorked = 0;
            numberOfDependents = 0;

            string contractorName = txtContractorName.Text.Trim();

            if (string.IsNullOrWhiteSpace(contractorName))
            {
                ShowValidationError("Contractor name is required.");
                txtContractorName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtHoursWorked.Text.Trim(), out hoursWorked))
            {
                ShowValidationError("Hours worked must be a numeric value.");
                txtHoursWorked.Focus();
                return false;
            }

            if (hoursWorked < 0)
            {
                ShowValidationError("Hours worked cannot be negative.");
                txtHoursWorked.Focus();
                return false;
            }

            if (!int.TryParse(txtDependents.Text.Trim(), out numberOfDependents))
            {
                ShowValidationError("Number of dependents must be a whole numeric value.");
                txtDependents.Focus();
                return false;
            }

            if (numberOfDependents < 0)
            {
                ShowValidationError("Number of dependents cannot be negative.");
                txtDependents.Focus();
                return false;
            }

            if (numberOfDependents > 10)
            {
                ShowValidationError("Number of dependents cannot be greater than 10.");
                txtDependents.Focus();
                return false;
            }

            return true;
        }

        private void ShowValidationError(string message)
        {
            MessageBox.Show(
                message,
                "Input Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        private string FormatCurrency(decimal amount)
        {
            return $"R {amount:N2}";
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            txtContractorName.Clear();
            txtHoursWorked.Clear();
            txtDependents.Clear();

            txtGrossPay.Clear();
            txtUifDeduction.Clear();
            txtPayeDeduction.Clear();
            txtMembershipFee.Clear();
            txtTotalDeductions.Clear();
            txtNetPay.Clear();

            txtContractorName.Focus();
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Application",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}