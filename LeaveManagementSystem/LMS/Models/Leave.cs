namespace LMS.Leave;

public enum LeaveStatus{Pending , Approved, Rejected}
public enum LeaveTypeCode{Sick =1 , Casual = 2}
public class LeaveRequest{
    public int EmployeeId { get; set; }
    public LeaveTypeCode TypeCode { get; set; }
    public DateOnly from {get;set;}
    public DateOnly to {get;set;}
    public LeaveStatus Status { get; set; } 
}

public class LeaveBalance{
    public int EmployeeId { get; set;}
    public LeaveTypeCode TypeCode { get;set;}
    public decimal Available {get; set;}
}