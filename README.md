# Mzansi Tech Contractors Payroll System

This project is a C# Windows Forms payroll application completed for the SDT621 PM-04 practical assessment.

## Project Overview

The application calculates contractor payroll details for Mzansi Tech Contractors.

The user enters:

- Contractor name
- Hours worked
- Number of dependents

The system calculates:

- Gross pay
- UIF deduction
- PAYE deduction
- Membership fee
- Total deductions
- Net pay

## Business Rules

- Hourly rate: R950.00
- Gross Pay = Hours Worked × Hourly Rate
- UIF = Gross Pay × 1%
- PAYE = (Gross Pay - (Gross Pay × 0.0575 × Number of Dependents)) × 25%
- Membership Fee = Gross Pay × 13%
- Total Deductions = UIF + PAYE + Membership Fee
- Net Pay = Gross Pay - Total Deductions

## Validation Rules

The system validates:

- Empty contractor name
- Non-numeric hours worked
- Non-numeric dependents
- Negative hours worked
- Negative dependents
- Dependents greater than 10

## Testing

The solution includes an MSTest project that tests:

- Gross pay calculation
- UIF deduction calculation
- PAYE deduction calculation
- Membership fee calculation
- Total deductions calculation
- Net pay calculation

## Technologies Used

- C#
- Windows Forms
- MSTest
- Visual Studio
- GitHub