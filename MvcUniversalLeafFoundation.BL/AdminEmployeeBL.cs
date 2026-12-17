
    using System;
    using System.Collections.Generic;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.BL
    {

    
    public partial class AdminEmployeeBL:IEmployeeBL
    {

    #region AdminEmployeeBL

    private readonly IEmployeeRepository _context;

    public AdminEmployeeBL(IEmployeeRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Employee>
    GetEmployees()
    {
    return this._context.GetEmployees();
    }

    public Employee GetEmployeeById(int employeeID)
    {
    return this._context.GetEmployeeById(employeeID);
    }

    public bool InsertEmployee(Employee employee)
    {

    Dictionary<string, string> isVal = EmployeeIsValid(employee);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertEmployee(employee);
    }
    return val;
    }

    public bool UpdateEmployee(Employee employee)
    {
    Dictionary<string, string> isVal = EmployeeIsValid(employee);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateEmployee(employee);
    }
    return val;
    }

    public bool DeleteEmployee(int employeeID, Employee employee)
    {

    bool val = employeeID != 0;

    if(val)
    {
    this._context.DeleteEmployee(employeeID, employee);
    }
    return val;
    }

    public Dictionary<string,string>EmployeeIsValid(Employee employee)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (employee != null){
    
    if (employee.EmployeeID == 0)
    {
    isVal.Add("EmployeeID", "Employee ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(employee.EmployeeFullName))
    {
    isVal.Add("EmployeeFullName", "Employee Full Name cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(employee.EmployeeHomeAddress))
    {
    isVal.Add("EmployeeHomeAddress", "Employee Home Address cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(employee.EmployeeCityStateZip))
    {
    isVal.Add("EmployeeCityStateZip", "Employee City State Zip cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(employee.EmployeeEmailAddress))
    {
    isVal.Add("EmployeeEmailAddress", "Employee Email Address cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("employee", "employee cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  