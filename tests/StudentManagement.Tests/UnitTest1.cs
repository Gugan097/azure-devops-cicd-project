using StudentManagement.Services;

namespace StudentManagement.Tests;

public class StudentResultTests
{
    [Theory]
    [InlineData(80, true)]
    [InlineData(41, true)]
    [InlineData(40, true)]
    [InlineData(39, false)]
    [InlineData(20, false)]
    [InlineData(0, false)]
    public void IsPassed_ShouldReturnCorrectResult(
        int marks, bool expected)
    {
        // Arrange
        var service = new StudentResultService();

        // Act
        bool actual = service.IsPassed(marks);

        // Assert
        Assert.Equal(expected, actual);
    }
}