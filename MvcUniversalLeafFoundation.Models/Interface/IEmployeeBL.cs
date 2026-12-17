
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IEmployeeBL
    {

    #region IEmployeeBL

    IEnumerable<Employee>GetEmployees();

    Employee GetEmployeeById(int employeeID);

    bool InsertEmployee(Employee employee);

    bool UpdateEmployee(Employee employee);

    bool DeleteEmployee(int employeeID,Employee employee);

    Dictionary<string,string> EmployeeIsValid(Employee employee);

    #endregion
    }
  

    }
  