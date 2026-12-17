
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
    
    public class TelerikMvcIRSCodeController : AdminBaseObjectController
    {
    private IIRSCodeBL bl;

    public TelerikMvcIRSCodeController()
    {
    bl = new AdminIRSCodeBL(new AdminIRSCodeXmlRepository());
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
    return Json(iRSCodeViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, IRSCodeViewModel iRSCodeViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (iRSCode.ErrID != 0)
    {
    DisplayAlert(iRSCode.ErrText);
    }
    else
    {
    iRSCodeViewModel.IRSCodeID = iRSCode.IRSCodeID;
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

    return Json(new[] { iRSCodeViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, IRSCodeViewModel iRSCodeViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (iRSCode.ErrID != 0)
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

    return Json(new[] { iRSCodeViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, IRSCodeViewModel iRSCodeViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (iRSCodeViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    IRSCode iRSCode = bl.GetIRSCodeById(iRSCodeViewModel.IRSCodeID);

    if (bl.DeleteIRSCode(iRSCode.IRSCodeID, iRSCode))
    {
    if (iRSCode.ErrID != 0)
    {
    DisplayAlert(iRSCode.ErrText);
    }
    }
    else
    {
    DisplayAlert("IRSCodeID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { iRSCodeViewModel }.ToDataSourceResult(request, ModelState));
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
  