using System;
using System.Collections.Generic;
using System.Text;

namespace MzansiPayrollSystem
{
    public class PayrollCalculator
    {
        public const decimal HourlyRate = 950.00m;
        public const decimal UifRate = 0.01m;
        public const decimal MembershipRate = 0.13m;
        public const decimal PayeRate = 0.25m;
        public const decimal DependentRebateRate = 0.0575m;

        public decimal CalculateGrossPay(decimal hoursWorked)
        {
            return hoursWorked * HourlyRate;
        }

        public decimal CalculateUifDeduction(decimal grossPay)
        {
            return grossPay * UifRate;
        }

        public decimal CalculateMembershipFee(decimal grossPay)
        {
            return grossPay * MembershipRate;
        }

        public decimal CalculatePayeDeduction(decimal grossPay, int numberOfDependents)
        {
            decimal dependentRebate = grossPay * DependentRebateRate * numberOfDependents;
            decimal taxableAmount = grossPay - dependentRebate;

            if (taxableAmount < 0)
            {
                taxableAmount = 0;
            }

            return taxableAmount * PayeRate;
        }

        public decimal CalculateTotalDeductions(decimal uifDeduction, decimal payeDeduction, decimal membershipFee)
        {
            return uifDeduction + payeDeduction + membershipFee;
        }

        public decimal CalculateNetPay(decimal grossPay, decimal totalDeductions)
        {
            return grossPay - totalDeductions;
        }
    }
}
