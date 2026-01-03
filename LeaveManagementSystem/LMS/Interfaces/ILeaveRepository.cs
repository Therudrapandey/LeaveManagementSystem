using LMS.Employee;
using LMS.Leave;

public interface ILeaveRepository{

    decimal GetBalance(int empId, int Type);
    void UpdateBalance(LeaveBalance leave);
    void SaveBalance(LeaveRequest req);
    LeaveRequest GetRequest(int id);
    IEnumerable<LeaveRequest>GetApprovedLeaves(int empID);
}