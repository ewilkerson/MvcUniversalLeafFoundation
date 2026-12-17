
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IEmployeeRepository
    {

    #region IEmployeeRepository

    IEnumerable<Employee>GetEmployees();

    Employee GetEmployeeById(int employeeID);

    Employee InsertEmployee(Employee employee);

    Employee UpdateEmployee(Employee employee);

    Employee DeleteEmployee(int employeeID,Employee employee);

    #endregion
    }
  

    }
  