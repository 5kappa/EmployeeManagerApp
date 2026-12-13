using System;
using EmployeeManagerApp.Models;
using NUnit.Framework;

namespace EmployeeManagerApp.Tests;

[TestFixture]
public class EmployeeTests
{
    [Test]
    public void CalculateAnnualBonus_ValidSalary_ReturnsTenPercent()
    {
        // Arrange: prepare the employee and expected result.
        var employee = new Employee { Salary = 60000m };
        decimal expectedBonus = 6000m;

        // Act: call the method being tested.
        decimal actualBonus = employee.CalculateAnnualBonus();

        // Assert: check the result.
        Assert.That(actualBonus, Is.EqualTo(expectedBonus));
    }

    [Test]
    public void CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException()
    {
        // Arrange
        var employee = new Employee { Salary = -5000m };

        // Act and Assert
        Assert.Throws<ArgumentException>(
            () => employee.CalculateAnnualBonus());
    }
}