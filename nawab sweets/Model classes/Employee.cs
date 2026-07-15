using System;

namespace nawab_sweets.Model_classes
{
    internal class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeePhone { get; set; }
        public string EmployeeAddress { get; set; }
        public string EmployeePosition { get; set; }
        public decimal EmployeeSalary { get; set; }
        public DateTime EmployeeHireDate { get; set; }
        public string EmployeeStatus { get; set; }
        public Employee() {}

        public Employee(int employeeId, string employeeName, string employeeEmail, string employeePhone, string employeeAddress, string employeePosition, decimal employeeSalary, DateTime employeeHireDate, string employeeStatus)
        {
            EmployeeId = employeeId;
            EmployeeName = employeeName;
            EmployeeEmail = employeeEmail;
            EmployeePhone = employeePhone;
            EmployeeAddress = employeeAddress;
            EmployeePosition = employeePosition;
            EmployeeSalary = employeeSalary;
            EmployeeHireDate = employeeHireDate;
            EmployeeStatus = employeeStatus;
        }
    }
}