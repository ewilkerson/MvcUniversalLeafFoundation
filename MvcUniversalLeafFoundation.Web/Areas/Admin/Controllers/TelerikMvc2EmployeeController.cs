
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Mvc;
    using System.IO;
    using System.Web.UI.WebControls;
    using MvcUniversalLeafFoundation.Web.Areas.Admin.Models;
    using MvcUniversalLeafFoundation.BL;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;
    using MvcUniversalLeafFoundation.Repository;

    namespace MvcUniversalLeafFoundation.Web.Areas.Admin.Controllers
    {
    
    public class TelerikMvc2EmployeeController : AdminBaseObjectController
    {
    // GET: Employee
    private IEmployeeBL bl;

    public TelerikMvc2EmployeeController()
    {
    bl = new AdminEmployeeBL(new AdminEmployeeXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(employeeViewModels);
    }

    // GET: Employee/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Employee employee = bl.GetEmployeeById((int)id);
    if (employee == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    EmployeeViewModel employeeViewModel = new EmployeeViewModel()
    {
    EmployeeID = employee.EmployeeID,
EmployeeFullName = employee.EmployeeFullName,
EmployeeHomeAddress = employee.EmployeeHomeAddress,
EmployeeCityStateZip = employee.EmployeeCityStateZip,
EmployeeEmailAddress = employee.EmployeeEmailAddress,
EmployeeActiveYesNo = employee.EmployeeActiveYesNo
    };

    return View(employeeViewModel);

    }


    // GET: Employee/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Employee/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(EmployeeViewModel employeeViewModel)
    {
    try
    {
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
    if (employee.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Employee", new { id = employee.EmployeeID, area = "Admin" });
    }
    else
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
    return View(employeeViewModel);
    }

    // GET: Employee/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Employee employee = bl.GetEmployeeById((int)id);
    if (employee == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    EmployeeViewModel employeeViewModel = new EmployeeViewModel()
    {
    EmployeeID = employee.EmployeeID,
EmployeeFullName = employee.EmployeeFullName,
EmployeeHomeAddress = employee.EmployeeHomeAddress,
EmployeeCityStateZip = employee.EmployeeCityStateZip,
EmployeeEmailAddress = employee.EmployeeEmailAddress,
EmployeeActiveYesNo = employee.EmployeeActiveYesNo
    };

    return View(employeeViewModel);

    }

    // POST: Employee/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, EmployeeViewModel employeeViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (employee.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Employee", new { id = employee.EmployeeID, area = "Admin" });
    }
    else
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
    return View(employeeViewModel);
    }


    // POST: Employee/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Employee employee = bl.GetEmployeeById(id);
    if (employee != null)
    {

    if (bl.DeleteEmployee(id, employee))
    {
    if (employee.ErrID != 0)
    {
    msg = employee.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "EmployeeID cannot be zero.";
    }
    }
    else
    {
    msg = "Employee is null.";
    }

    }
    else
    {
    msg = "id cannot be zero.";
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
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
  