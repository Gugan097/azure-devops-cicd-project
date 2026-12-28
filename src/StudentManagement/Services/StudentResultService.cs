namespace StudentManagement.Services;

public class StudentResultService
{
    public bool IsPassed(int marks)
    {
        return marks >= 40;
    }
}