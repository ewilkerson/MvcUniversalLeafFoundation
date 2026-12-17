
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
    
    public class TelerikMvc2MatchingGiftLogController : AdminBaseObjectController
    {
    // GET: MatchingGiftLog
    private IMatchingGiftLogBL bl;

    public TelerikMvc2MatchingGiftLogController()
    {
    bl = new AdminMatchingGiftLogBL(new AdminMatchingGiftLogXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(matchingGiftLogViewModels);
    }

    // GET: MatchingGiftLog/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    MatchingGiftLog matchingGiftLog = bl.GetMatchingGiftLogById((int)id);
    if (matchingGiftLog == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    MatchingGiftLogViewModel matchingGiftLogViewModel = new MatchingGiftLogViewModel()
    {
    MatchingGiftLogID = matchingGiftLog.MatchingGiftLogID,
MatchingGiftID = matchingGiftLog.MatchingGiftID,
LogMessage = matchingGiftLog.LogMessage
    };

    return View(matchingGiftLogViewModel);

    }


    // GET: MatchingGiftLog/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: MatchingGiftLog/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(MatchingGiftLogViewModel matchingGiftLogViewModel)
    {
    try
    {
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
    if (matchingGiftLog.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2MatchingGiftLog", new { id = matchingGiftLog.MatchingGiftLogID, area = "Admin" });
    }
    else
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
    return View(matchingGiftLogViewModel);
    }

    // GET: MatchingGiftLog/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    MatchingGiftLog matchingGiftLog = bl.GetMatchingGiftLogById((int)id);
    if (matchingGiftLog == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    MatchingGiftLogViewModel matchingGiftLogViewModel = new MatchingGiftLogViewModel()
    {
    MatchingGiftLogID = matchingGiftLog.MatchingGiftLogID,
MatchingGiftID = matchingGiftLog.MatchingGiftID,
LogMessage = matchingGiftLog.LogMessage
    };

    return View(matchingGiftLogViewModel);

    }

    // POST: MatchingGiftLog/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, MatchingGiftLogViewModel matchingGiftLogViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (matchingGiftLog.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2MatchingGiftLog", new { id = matchingGiftLog.MatchingGiftLogID, area = "Admin" });
    }
    else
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
    return View(matchingGiftLogViewModel);
    }


    // POST: MatchingGiftLog/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    MatchingGiftLog matchingGiftLog = bl.GetMatchingGiftLogById(id);
    if (matchingGiftLog != null)
    {

    if (bl.DeleteMatchingGiftLog(id, matchingGiftLog))
    {
    if (matchingGiftLog.ErrID != 0)
    {
    msg = matchingGiftLog.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "MatchingGiftLogID cannot be zero.";
    }
    }
    else
    {
    msg = "MatchingGiftLog is null.";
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
  