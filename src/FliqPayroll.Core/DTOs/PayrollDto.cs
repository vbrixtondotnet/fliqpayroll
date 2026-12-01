using FliqPayroll.Core.Enums;

namespace FliqPayroll.Core.DTOs;

public class PayrollDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string? Position { get; set; }
    /// <summary>Employee's current shift name (display only, not persisted).</summary>
    public string? ShiftName { get; set; }
    /// <summary>Employee's current department (display/export only, not persisted with the payroll).</summary>
    public string? Department { get; set; }
    /// <summary>Employee email address; populated when enriching payroll summary for payslip actions.</summary>
    public string? Email { get; set; }
    /// <summary>True when a payslip email has already been sent for this employee and period.</summary>
    public bool PayslipEmailSent { get; set; }
    /// <summary>UTC timestamp when the payslip email was sent, if any.</summary>
    public DateTime? PayslipEmailSentAt { get; set; }
    public SalaryType SalaryType { get; set; }
    public decimal BasicSalary { get; set; }
    public decimal MonthlySalary { get; set; }
    public decimal BiMonthlySalary { get; set; }
    public decimal DailyRate { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal WorkingDays { get; set; }
    public decimal AbsentDays { get; set; }
    public IReadOnlyList<string> AbsentDates { get; set; } = [];
    public decimal AbsentAmount { get; set; }
    public decimal BasicPayAmount { get; set; }
    public decimal GrossSalary { get; set; }
    public decimal RegularOtRate { get; set; }
    public decimal RegularOtHours { get; set; }
    public decimal SpecialOtRate { get; set; }
    public decimal SpecialOtHours { get; set; }
    public decimal SpecialOtPay { get; set; }
    public decimal HolidayOtRate { get; set; }
    public decimal HolidayDays { get; set; }
    public decimal HolidayOtPay { get; set; }
    public int RegularHolidayAbsentCount { get; set; }
    public decimal NightDiffOtRate { get; set; }
    public decimal NightDiffHours { get; set; }
    public decimal NightDiffOtPay { get; set; }
    public decimal LeaveDays { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal HolidayPay { get; set; }
    public decimal RegularHolidayPay { get; set; }
    public decimal SpecialNonWorkingPay { get; set; }
    public decimal LeaveWithPay { get; set; }
    public decimal Incentives { get; set; }
    public decimal Allowances { get; set; }
    public decimal Bonuses { get; set; }
    public decimal AdjustmentsEarnings { get; set; }
    public decimal GrossPay { get; set; }
    public decimal AbsenceDeduction { get; set; }
    public decimal LateDeduction { get; set; }
    public decimal LateUndertimeHours { get; set; }
    public decimal LateUndertimeAmount { get; set; }
    public decimal UndertimeDeduction { get; set; }
    public decimal CashAdvance { get; set; }
    public decimal SssDeduction { get; set; }
    public decimal PhilHealthDeduction { get; set; }
    public decimal PagIbigDeduction { get; set; }
    public decimal SssLoanDeduction { get; set; }
    public decimal SssCalamityDeduction { get; set; }
    public decimal PagIbigLoanDeduction { get; set; }
    public decimal WithholdingTax { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal ToAdd { get; set; }
    public decimal ToDeduct { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPay { get; set; }
    public string? PaymentMethod { get; set; }
    public PayrollStatus Status { get; set; }
    /// <summary>True when a manual edit to this row is waiting for Finance Officer approval.</summary>
    public bool HasPendingApproval { get; set; }
    public int? PendingChangeRequestId { get; set; }
}

public class PayrollPeriodDto
{
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int CutoffDay { get; set; }
    public PayrollPeriodStatus Status { get; set; }
}

public class PayrollByDateRangeDto
{
    /// <summary>Id of the saved payroll period; null when the period has not been saved yet.</summary>
    public int? PayrollPeriodId { get; set; }
    /// <summary>Number of rows with edits awaiting approval.</summary>
    public int PendingApprovalCount { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string PeriodName { get; set; } = string.Empty;
    public IReadOnlyList<PayrollDto> Records { get; set; } = [];
}

public class SavePayrollPeriodRequestDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string PeriodName { get; set; } = string.Empty;
    public IReadOnlyList<PayrollDto> Records { get; set; } = [];
    /// <summary>Name of the user submitting the save; stamped by the API layer, used for the audit trail.</summary>
    public string? RequestedBy { get; set; }
}

public class SavePayrollPeriodResultDto
{
    public int PayrollPeriodId { get; set; }
    public string PeriodName { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int RecordCount { get; set; }
    /// <summary>Rows in this period that currently have edits awaiting approval.</summary>
    public int PendingApprovalCount { get; set; }
    /// <summary>Rows whose edits were submitted for approval by this save.</summary>
    public int SubmittedForApprovalCount { get; set; }
    /// <summary>True when this save is the first pending change since the period was last fully reviewed, so Finance Officers must be emailed.</summary>
    public bool NotifyApprovers { get; set; }
}

/// <summary>Outcome of re-running the payroll calculation for a saved period.</summary>
public class PayrollRecalculationResultDto
{
    public int PayrollPeriodId { get; set; }
    /// <summary>Saved rows whose values changed and were updated.</summary>
    public int UpdatedCount { get; set; }
    public int UnchangedCount { get; set; }
}
