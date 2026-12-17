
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

    
    public partial class AdminEmployeeXmlRepository : SerializeDeserializeXmlRepository, IEmployeeRepository
    {

    #region AdminEmployeeXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlEmployee;

    public AdminEmployeeXmlRepository()
    {

    string xmlFolder = urlMapPath + "\\Xml";
    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    xmlEmployee = xmlFolder + "\\EmployeeXml.xml";
    if (!File.Exists(xmlEmployee))
    {
    File.WriteAllText(xmlEmployee, "<?xml version=\"1.0\" encoding=\"utf-8\"?><EmployeeXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><EmployeeLists></EmployeeLists></EmployeeXml>");
    }


    }

    public IEnumerable<Employee> GetEmployees()
    {
    List<Employee> employeeLists = new List<Employee>();

    try
    {
    EmployeeXml employeeXml = XmlDeserialize<EmployeeXml>(xmlEmployee);
    employeeLists = employeeXml.EmployeeLists;
    employeeLists.Sort((u1, u2) => u1.EmployeeID.CompareTo(u2.EmployeeID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return employeeLists;
    }

    public Employee GetEmployeeById(int employeeID)
    {
    Employee employee = new Employee();

    try
    {

    if(employeeID != 0)
    {

    List<Employee> employeeLists = new List<Employee>();

    EmployeeXml employeeXml = XmlDeserialize<EmployeeXml>(xmlEmployee);
    employeeLists = employeeXml.EmployeeLists.Where(a => a.EmployeeID == employeeID).ToList();
    employeeLists.Sort((u1, u2) => u1.EmployeeID.CompareTo(u2.EmployeeID));
    employee = employeeLists.FirstOrDefault();

    }
    else
    {
    employee.ErrID = 1;
    employee.ErrText = "employeeID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(employee);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return employee;
    }

    public Employee InsertEmployee(Employee employee)
    {

    try
    {
    if(employee != null)
    {
    if(employee.EmployeeID != 0)
    {

    EmployeeXml employeeXml = XmlDeserialize<EmployeeXml>(xmlEmployee);

    if (employeeXml.EmployeeLists == null)
    {
    employeeXml.EmployeeLists = new List<Employee>();
    }

    employeeXml.EmployeeLists.Sort((u1, u2) => u1.EmployeeID.CompareTo(u2.EmployeeID));
    employee.EmployeeID = employeeXml.EmployeeLists.Count == 0 ? 1 : employeeXml.EmployeeLists.Max(x => x.EmployeeID) + 1;
    employeeXml.EmployeeLists.Add(employee);
    XmlSerialize(employeeXml, xmlEmployee);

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
    XmlErrors(employee);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return employee;
    }

    public Employee UpdateEmployee(Employee employee)
    {

    try
    {
    if(employee != null)
    {
    if(employee.EmployeeID != 0)
    {

    EmployeeXml employeeXml = XmlDeserialize<EmployeeXml>(xmlEmployee);

    if (employeeXml.EmployeeLists == null)
    {
    employeeXml.EmployeeLists = new List<Employee>();
    }

    foreach (Employee _employee in employeeXml.EmployeeLists)
    {
    if (_employee.EmployeeID == employee.EmployeeID)
    {
    _employee.EmployeeFullName = employee.EmployeeFullName;
_employee.EmployeeHomeAddress = employee.EmployeeHomeAddress;
_employee.EmployeeCityStateZip = employee.EmployeeCityStateZip;
_employee.EmployeeEmailAddress = employee.EmployeeEmailAddress;
_employee.EmployeeActiveYesNo = employee.EmployeeActiveYesNo;

    _employee.UpdateUserName = employee.UpdateUserName;
    _employee.UpdateFullName = employee.UpdateFullName;
    _employee.UpdateDate = employee.UpdateDate;
    XmlSerialize(employeeXml, xmlEmployee);
    break;
    }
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
    XmlErrors(employee);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return employee;
    }

    public Employee DeleteEmployee(int employeeID, Employee employee)
    {

    try
    {

    if(employee != null)
    {
    if(employeeID != 0)
    {

    EmployeeXml employeeXml = XmlDeserialize<EmployeeXml>(xmlEmployee);

    if (employeeXml.EmployeeLists == null)
    {
    employeeXml.EmployeeLists = new List<Employee>();
    }

    employeeXml.EmployeeLists.RemoveAll(x => x.EmployeeID == employeeID);
    XmlSerialize(employeeXml, xmlEmployee);

    employee.DeleteTrueFalse = true;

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
    XmlErrors(employee);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return employee;
    }

    private void XmlErrors(Employee employee)
    {
    employee.ErrID = 1;
    employee.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  