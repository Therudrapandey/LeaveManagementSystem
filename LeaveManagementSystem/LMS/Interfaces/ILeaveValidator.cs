using LMS.Leave;

public interface ILeaveValidator{
    (bool Ok, String[] errors)Validate(LeaveRequest req);
}