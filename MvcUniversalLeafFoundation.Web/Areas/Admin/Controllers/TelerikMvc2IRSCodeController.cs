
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
    
    public class TelerikMvc2IRSCodeController : AdminBaseObjectController
    {
    // GET: IRSCode
    private IIRSCodeBL bl;

    public TelerikMvc2IRSCodeController()
    {
    bl = new AdminIRSCodeBL(new AdminIRSCodeXmlRepository());
    }

    public ActionResult Index()
    {
    List<IRSCodeViewModel> iRSCodeViewModels = new List<IRSCodeViewModel>();
    IEnumerable<IRSCode> iRSCodes = bl.GetIRSCodes();
    foreach (var iRSCode in iRSCodes)
    {
    iRSCodeViewModels.Add(new IRSCodeViewModel()
    {
    IRSCodeID = iRSCode.IRSCodeID,
IRSCodeName = iRSCode.IRSCodeName,
IRSCodeActiveYesNo = iRSCode.IRSCodeActiveYesNo
    });
    }


    return View(iRSCodeViewModels);
    }

    // GET: IRSCode/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    IRSCode iRSCode = bl.GetIRSCodeById((int)id);
    if (iRSCode == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    IRSCodeViewModel iRSCodeViewModel = new IRSCodeViewModel()
    {
    IRSCodeID = iRSCode.IRSCodeID,
IRSCodeName = iRSCode.IRSCodeName,
IRSCodeActiveYesNo = iRSCode.IRSCodeActiveYesNo
    };

    return View(iRSCodeViewModel);

    }


    // GET: IRSCode/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: IRSCode/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(IRSCodeViewModel iRSCodeViewModel)
    {
    try
    {
    if (iRSCodeViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    IRSCode iRSCode = new IRSCode()
    {
    IRSCodeID = 1,
IRSCodeName = iRSCodeViewModel.IRSCodeName,
IRSCodeActiveYesNo = iRSCodeViewModel.IRSCodeActiveYesNo
    };

    if (bl.InsertIRSCode(iRSCode))
    {
    if (iRSCode.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2IRSCode", new { id = iRSCode.IRSCodeID, area = "Admin" });
    }
    else
    {
    DisplayAlert(iRSCode.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(iRSCode));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(iRSCodeViewModel);
    }

    // GET: IRSCode/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    IRSCode iRSCode = bl.GetIRSCodeById((int)id);
    if (iRSCode == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    IRSCodeViewModel iRSCodeViewModel = new IRSCodeViewModel()
    {
    IRSCodeID = iRSCode.IRSCodeID,
IRSCodeName = iRSCode.IRSCodeName,
IRSCodeActiveYesNo = iRSCode.IRSCodeActiveYesNo
    };

    return View(iRSCodeViewModel);

    }

    // POST: IRSCode/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, IRSCodeViewModel iRSCodeViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (iRSCodeViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    IRSCode iRSCode = new IRSCode()
    {
    IRSCodeID = iRSCodeViewModel.IRSCodeID,
IRSCodeName = iRSCodeViewModel.IRSCodeName,
IRSCodeActiveYesNo = iRSCodeViewModel.IRSCodeActiveYesNo
    };

    if (bl.UpdateIRSCode(iRSCode))
    {
    if (iRSCode.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2IRSCode", new { id = iRSCode.IRSCodeID, area = "Admin" });
    }
    else
    {
    DisplayAlert(iRSCode.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(iRSCode));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(iRSCodeViewModel);
    }


    // POST: IRSCode/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    IRSCode iRSCode = bl.GetIRSCodeById(id);
    if (iRSCode != null)
    {

    if (bl.DeleteIRSCode(id, iRSCode))
    {
    if (iRSCode.ErrID != 0)
    {
    msg = iRSCode.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "IRSCodeID cannot be zero.";
    }
    }
    else
    {
    msg = "IRSCode is null.";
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

    protected string MsgText(IRSCode iRSCode)
    {
    string msg = string.Empty;

    if (iRSCode != null)
    {

    Dictionary<string, string>
    isVal = bl.IRSCodeIsValid(iRSCode);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "IRSCode cannot be null.";
    }

    return msg;
    }

    }

  
    }
  