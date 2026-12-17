
    using System;
    using System.Collections.Generic;
    using System.Data;
    using Dapper;
    using System.IO;
    using System.Web;
    using System.Xml.Serialization;
    using System.Linq;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.Repository
    {

    
    public partial class AdminEmployeeRepository : IEmployeeRepository
    {

    #region AdminEmployeeRepository

    public IEnumerable<Employee> GetEmployees()
    {
    List <Employee> employeeLists = new List<Employee>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetEmployees]"))
    {

    while (reader.Read())
    {
    Employee employee = new Employee();
    			if(reader["EmployeeID"] != DBNull.Value)
				employee.EmployeeID = int.Parse(reader["EmployeeID"].ToString());
			employee.EmployeeFullName = reader["EmployeeFullName"].ToString();
			employee.EmployeeHomeAddress = reader["EmployeeHomeAddress"].ToString();
			employee.EmployeeCityStateZip = reader["EmployeeCityStateZip"].ToString();
			employee.EmployeeEmailAddress = reader["EmployeeEmailAddress"].ToString();
			if(reader["EmployeeActiveYesNo"] != DBNull.Value)
				employee.EmployeeActiveYesNo = bool.Parse(reader["EmployeeActiveYesNo"].ToString());

    employeeLists.Add(employee);
    }
    }
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return employeeLists;

    }

    public Employee GetEmployeeById(int employeeID)
    {

    Employee employee = new Employee();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (employeeID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@EmployeeID", employeeID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetEmployeeById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["EmployeeID"] != DBNull.Value)
				employee.EmployeeID = int.Parse(reader["EmployeeID"].ToString());
			employee.EmployeeFullName = reader["EmployeeFullName"].ToString();
			employee.EmployeeHomeAddress = reader["EmployeeHomeAddress"].ToString();
			employee.EmployeeCityStateZip = reader["EmployeeCityStateZip"].ToString();
			employee.EmployeeEmailAddress = reader["EmployeeEmailAddress"].ToString();
			if(reader["EmployeeActiveYesNo"] != DBNull.Value)
				employee.EmployeeActiveYesNo = bool.Parse(reader["EmployeeActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    employee.ErrID = 1;
    employee.ErrText = "employeeID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(employee);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return employee;

    }

    public Employee InsertEmployee(Employee employee)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(employee != null)
    {
    if(employee.EmployeeID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@EmployeeID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@EmployeeFullName", employee.EmployeeFullName);
parameters.Add(name:"@EmployeeHomeAddress", employee.EmployeeHomeAddress);
parameters.Add(name:"@EmployeeCityStateZip", employee.EmployeeCityStateZip);
parameters.Add(name:"@EmployeeEmailAddress", employee.EmployeeEmailAddress);
parameters.Add(name:"@EmployeeActiveYesNo", employee.EmployeeActiveYesNo);

    parameters.Add(name: "@UpdateUserName", employee.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",employee.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertEmployeeById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    employee.ErrID = errID;
    employee.ErrText = errText;

    }
    else
    {
    			int employeeID = parameters.Get<int>("@EmployeeID");
employee.EmployeeID = employeeID;
    }

    }
    else
    {
    employee.ErrID = 1;
    employee.ErrText = "EmployeeID cannot be zero.";
    }

    }
    else
    {
    employee = new Employee(){
    ErrID = 1,
    ErrText = "Employee cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(employee);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return employee;
    }

    public Employee UpdateEmployee(Employee employee)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(employee != null)
    {

    if(employee.EmployeeID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@EmployeeID", employee.EmployeeID);
parameters.Add(name:"@EmployeeFullName", employee.EmployeeFullName);
parameters.Add(name:"@EmployeeHomeAddress", employee.EmployeeHomeAddress);
parameters.Add(name:"@EmployeeCityStateZip", employee.EmployeeCityStateZip);
parameters.Add(name:"@EmployeeEmailAddress", employee.EmployeeEmailAddress);
parameters.Add(name:"@EmployeeActiveYesNo", employee.EmployeeActiveYesNo);

    parameters.Add(name: "@UpdateUserName", employee.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",employee.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateEmployeeById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    employee.ErrID = errID;
    employee.ErrText = errText;

    }

    }
    else
    {
    employee.ErrID = 1;
    employee.ErrText = "EmployeeID cannot be zero.";
    }

    }
    else
    {
    employee = new Employee(){
    ErrID = 1,
    ErrText = "Employee cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(employee);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return employee;
    }

    public Employee DeleteEmployee(int employeeID,Employee employee)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(employee != null)
    {

    if(employeeID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@EmployeeID", employeeID);

    parameters.Add(name: "@UpdateUserName", employee.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",employee.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteEmployeeById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    employee.ErrID = errID;
    employee.ErrText = errText;
    }
    else
    {
    employee.DeleteTrueFalse = true;
    }

    }
    else
    {
    employee.ErrID = 1;
    employee.ErrText = "employeeID cannot be zero.";
    }
    }
    else
    {
    employee = new Employee(){
    ErrID = 1,
    ErrText = "Employee cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(employee);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return employee;
    }

    private void Errors(Employee employee)
    {
    employee.ErrID = 1;
    employee.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  