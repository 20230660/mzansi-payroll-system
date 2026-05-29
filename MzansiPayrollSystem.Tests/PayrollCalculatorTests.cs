using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiPayrollSystem;

namespace MzansiPayrollSystem.Tests
{
    [TestClass]
    public class PayrollCalculatorTests
    {
        private PayrollCalculator calculator = null!;

        public TestContext TestContext { get; set; } = null!;

        [TestInitialize]
        public void Setup()
        {
            calculator = new PayrollCalculator();
        }

        [TestMethod]
        [TestCategory("Payroll Calculation")]
        public void GrossPay_ShouldReturnHoursMultipliedByHourlyRate_WhenValidHoursProvided()
        {
            decimal hoursWorked = 8m;
            decimal expectedGrossPay = 7600.00m;

            decimal actualGrossPay = calculator.CalculateGrossPay(hoursWorked);

            TestContext.WriteLine("Gross Pay Test");
            TestContext.WriteLine($"Hours Worked: {hoursWorked}");
            TestContext.WriteLine($"Expected Gross Pay: R {expectedGrossPay:N2}");
            TestContext.WriteLine($"Actual Gross Pay: R {actualGrossPay:N2}");

            Assert.AreEqual(expectedGrossPay, actualGrossPay);
        }

        [TestMethod]
        [TestCategory("Deduction Calculation")]
        public void UifDeduction_ShouldReturnOnePercentOfGrossPay_WhenValidGrossPayProvided()
        {
            decimal grossPay = 7600.00m;
            decimal expectedUifDeduction = 76.00m;

            decimal actualUifDeduction = calculator.CalculateUifDeduction(grossPay);

            TestContext.WriteLine("UIF Deduction Test");
            TestContext.WriteLine($"Gross Pay: R {grossPay:N2}");
            TestContext.WriteLine($"Expected UIF Deduction: R {expectedUifDeduction:N2}");
            TestContext.WriteLine($"Actual UIF Deduction: R {actualUifDeduction:N2}");

            Assert.AreEqual(expectedUifDeduction, actualUifDeduction);
        }

        [TestMethod]
        [TestCategory("Deduction Calculation")]
        public void MembershipFee_ShouldReturnThirteenPercentOfGrossPay_WhenValidGrossPayProvided()
        {
            decimal grossPay = 7600.00m;
            decimal expectedMembershipFee = 988.00m;

            decimal actualMembershipFee = calculator.CalculateMembershipFee(grossPay);

            TestContext.WriteLine("Membership Fee Test");
            TestContext.WriteLine($"Gross Pay: R {grossPay:N2}");
            TestContext.WriteLine($"Expected Membership Fee: R {expectedMembershipFee:N2}");
            TestContext.WriteLine($"Actual Membership Fee: R {actualMembershipFee:N2}");

            Assert.AreEqual(expectedMembershipFee, actualMembershipFee);
        }

        [TestMethod]
        [TestCategory("Deduction Calculation")]
        public void PayeDeduction_ShouldApplyDependentRebateFormula_WhenDependentsProvided()
        {
            decimal grossPay = 7600.00m;
            int numberOfDependents = 2;
            decimal expectedPayeDeduction = 1681.50m;

            decimal actualPayeDeduction = calculator.CalculatePayeDeduction(grossPay, numberOfDependents);

            TestContext.WriteLine("PAYE Deduction Test");
            TestContext.WriteLine($"Gross Pay: R {grossPay:N2}");
            TestContext.WriteLine($"Number of Dependents: {numberOfDependents}");
            TestContext.WriteLine($"Expected PAYE Deduction: R {expectedPayeDeduction:N2}");
            TestContext.WriteLine($"Actual PAYE Deduction: R {actualPayeDeduction:N2}");

            Assert.AreEqual(expectedPayeDeduction, actualPayeDeduction);
        }

        [TestMethod]
        [TestCategory("Deduction Calculation")]
        public void TotalDeductions_ShouldReturnSumOfAllDeductions_WhenValidDeductionsProvided()
        {
            decimal uifDeduction = 76.00m;
            decimal payeDeduction = 1681.50m;
            decimal membershipFee = 988.00m;
            decimal expectedTotalDeductions = 2745.50m;

            decimal actualTotalDeductions = calculator.CalculateTotalDeductions(
                uifDeduction,
                payeDeduction,
                membershipFee
            );

            TestContext.WriteLine("Total Deductions Test");
            TestContext.WriteLine($"UIF Deduction: R {uifDeduction:N2}");
            TestContext.WriteLine($"PAYE Deduction: R {payeDeduction:N2}");
            TestContext.WriteLine($"Membership Fee: R {membershipFee:N2}");
            TestContext.WriteLine($"Expected Total Deductions: R {expectedTotalDeductions:N2}");
            TestContext.WriteLine($"Actual Total Deductions: R {actualTotalDeductions:N2}");

            Assert.AreEqual(expectedTotalDeductions, actualTotalDeductions);
        }

        [TestMethod]
        [TestCategory("Net Pay Calculation")]
        public void NetPay_ShouldReturnGrossPayMinusTotalDeductions_WhenValidValuesProvided()
        {
            decimal grossPay = 7600.00m;
            decimal totalDeductions = 2745.50m;
            decimal expectedNetPay = 4854.50m;

            decimal actualNetPay = calculator.CalculateNetPay(grossPay, totalDeductions);

            TestContext.WriteLine("Net Pay Test");
            TestContext.WriteLine($"Gross Pay: R {grossPay:N2}");
            TestContext.WriteLine($"Total Deductions: R {totalDeductions:N2}");
            TestContext.WriteLine($"Expected Net Pay: R {expectedNetPay:N2}");
            TestContext.WriteLine($"Actual Net Pay: R {actualNetPay:N2}");

            Assert.AreEqual(expectedNetPay, actualNetPay);
        }
    }
}