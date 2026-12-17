
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Mvc;
    using System.IO;
    using System.Web.UI.WebControls;
    using Kendo.Mvc.Extensions;
    using Kendo.Mvc.UI;
    using MvcUniversalLeafFoundation.Web.Areas.Admin.Models;
    using MvcUniversalLeafFoundation.BL;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;
    using MvcUniversalLeafFoundation.Repository;

    namespace MvcUniversalLeafFoundation.Web.Areas.Admin.Controllers
    {
    
    public class TelerikMvcEmployeeController : AdminBaseObjectController
    {
    private IEmployeeBL bl;

    public TelerikMvcEmployeeController()
    {
    bl = new AdminEmployeeBL(new AdminEmployeeXmlRepository());
    }

    // GET: TelerikMvcGrid
    public ActionResult Index()
    {
    return View();
    }

    public ActionResult EditingPopup_Read([DataSourceRequest] DataSourceRequest request)
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    List<EmployeeViewModel> employeeViewModels = new List<EmployeeViewModel>();
    IEnumerable<Employee> employees = bl.GetEmployees();
    foreach (var employee in employees)
    {
    employeeViewModels.Add(new EmployeeViewModel()
    {
    EmployeeID = employee.EmployeeID,
EmployeeFullName = employee.EmployeeFullName,
EmployeeHomeAddress = employee.EmployeeHomeAddress,
EmployeeCityStateZip = employee.EmployeeCityStateZip,
EmployeeEmailAddress = employee.EmployeeEmailAddress,
EmployeeActiveYesNo = employee.EmployeeActiveYesNo
    });
    }
    return Json(employeeViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, EmployeeViewModel employeeViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (employeeViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Employee employee = new Employee()
    {
    EmployeeID = 1,
EmployeeFullName = employeeViewModel.EmployeeFullName,
EmployeeHomeAddress = employeeViewModel.EmployeeHomeAddress,
EmployeeCityStateZip = employeeViewModel.EmployeeCityStateZip,
EmployeeEmailAddress = employeeViewModel.EmployeeEmailAddress,
EmployeeActiveYesNo = employeeViewModel.EmployeeActiveYesNo
    };

    if (bl.InsertEmployee(employee))
    {
    if (employee.ErrID != 0)
    {
    DisplayAlert(employee.ErrText);
    }
    else
    {
    employeeViewModel.EmployeeID = employee.EmployeeID;
    }
    }
    else
    {
    DisplayAlert(MsgText(employee));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { employeeViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, EmployeeViewModel employeeViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (employeeViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Employee employee = new Employee()
    {
    EmployeeID = employeeViewModel.EmployeeID,
EmployeeFullName = employeeViewModel.EmployeeFullName,
EmployeeHomeAddress = employeeViewModel.EmployeeHomeAddress,
EmployeeCityStateZip = employeeViewModel.EmployeeCityStateZip,
EmployeeEmailAddress = employeeViewModel.EmployeeEmailAddress,
EmployeeActiveYesNo = employeeViewModel.EmployeeActiveYesNo
    };

    if (bl.UpdateEmployee(employee))
    {
    if (employee.ErrID != 0)
    {
    DisplayAlert(employee.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(employee));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { employeeViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, EmployeeViewModel employeeViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (employeeViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Employee employee = bl.GetEmployeeById(employeeViewModel.EmployeeID);

    if (bl.DeleteEmployee(employee.EmployeeID, employee))
    {
    if (employee.ErrID != 0)
    {
    DisplayAlert(employee.ErrText);
    }
    }
    else
    {
    DisplayAlert("EmployeeID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { employeeViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(Employee employee)
    {
    string msg = string.Empty;

    if (employee != null)
    {

    Dictionary<string, string>
    isVal = bl.EmployeeIsValid(employee);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Employee cannot be null.";
    }

    return msg;
    }

    }
  
    }
  