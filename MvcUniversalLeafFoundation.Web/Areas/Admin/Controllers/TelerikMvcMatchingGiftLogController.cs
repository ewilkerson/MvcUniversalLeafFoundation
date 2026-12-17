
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
    
    public class TelerikMvcMatchingGiftLogController : AdminBaseObjectController
    {
    private IMatchingGiftLogBL bl;

    public TelerikMvcMatchingGiftLogController()
    {
    bl = new AdminMatchingGiftLogBL(new AdminMatchingGiftLogXmlRepository());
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

    List<MatchingGiftLogViewModel> matchingGiftLogViewModels = new List<MatchingGiftLogViewModel>();
    IEnumerable<MatchingGiftLog> matchingGiftLogs = bl.GetMatchingGiftLogs();
    foreach (var matchingGiftLog in matchingGiftLogs)
    {
    matchingGiftLogViewModels.Add(new MatchingGiftLogViewModel()
    {
    MatchingGiftLogID = matchingGiftLog.MatchingGiftLogID,
MatchingGiftID = matchingGiftLog.MatchingGiftID,
LogMessage = matchingGiftLog.LogMessage
    });
    }
    return Json(matchingGiftLogViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, MatchingGiftLogViewModel matchingGiftLogViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (matchingGiftLogViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    MatchingGiftLog matchingGiftLog = new MatchingGiftLog()
    {
    MatchingGiftLogID = 1,
MatchingGiftID = matchingGiftLogViewModel.MatchingGiftID,
LogMessage = matchingGiftLogViewModel.LogMessage
    };

    if (bl.InsertMatchingGiftLog(matchingGiftLog))
    {
    if (matchingGiftLog.ErrID != 0)
    {
    DisplayAlert(matchingGiftLog.ErrText);
    }
    else
    {
    matchingGiftLogViewModel.MatchingGiftLogID = matchingGiftLog.MatchingGiftLogID;
    }
    }
    else
    {
    DisplayAlert(MsgText(matchingGiftLog));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { matchingGiftLogViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, MatchingGiftLogViewModel matchingGiftLogViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (matchingGiftLogViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    MatchingGiftLog matchingGiftLog = new MatchingGiftLog()
    {
    MatchingGiftLogID = matchingGiftLogViewModel.MatchingGiftLogID,
MatchingGiftID = matchingGiftLogViewModel.MatchingGiftID,
LogMessage = matchingGiftLogViewModel.LogMessage
    };

    if (bl.UpdateMatchingGiftLog(matchingGiftLog))
    {
    if (matchingGiftLog.ErrID != 0)
    {
    DisplayAlert(matchingGiftLog.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(matchingGiftLog));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { matchingGiftLogViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, MatchingGiftLogViewModel matchingGiftLogViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (matchingGiftLogViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    MatchingGiftLog matchingGiftLog = bl.GetMatchingGiftLogById(matchingGiftLogViewModel.MatchingGiftLogID);

    if (bl.DeleteMatchingGiftLog(matchingGiftLog.MatchingGiftLogID, matchingGiftLog))
    {
    if (matchingGiftLog.ErrID != 0)
    {
    DisplayAlert(matchingGiftLog.ErrText);
    }
    }
    else
    {
    DisplayAlert("MatchingGiftLogID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { matchingGiftLogViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(MatchingGiftLog matchingGiftLog)
    {
    string msg = string.Empty;

    if (matchingGiftLog != null)
    {

    Dictionary<string, string>
    isVal = bl.MatchingGiftLogIsValid(matchingGiftLog);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "MatchingGiftLog cannot be null.";
    }

    return msg;
    }

    }
  
    }
  