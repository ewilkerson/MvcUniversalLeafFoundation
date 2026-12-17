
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
    
    public class TelerikMvc2MatchingGiftApproveController : AdminBaseObjectController
    {
    // GET: MatchingGiftApprove
    private IMatchingGiftApproveBL bl;

    public TelerikMvc2MatchingGiftApproveController()
    {
    bl = new AdminMatchingGiftApproveBL(new AdminMatchingGiftApproveXmlRepository());
    }

    public ActionResult Index()
    {
    List<MatchingGiftApproveViewModel> matchingGiftApproveViewModels = new List<MatchingGiftApproveViewModel>();
    IEnumerable<MatchingGiftApprove> matchingGiftApproves = bl.GetMatchingGiftApproves();
    foreach (var matchingGiftApprove in matchingGiftApproves)
    {
    matchingGiftApproveViewModels.Add(new MatchingGiftApproveViewModel()
    {
    MatchingGiftApproveID = matchingGiftApprove.MatchingGiftApproveID,
MatchingGiftID = matchingGiftApprove.MatchingGiftID,
UserInfoID = matchingGiftApprove.UserInfoID,
UserInfoJobTitle = matchingGiftApprove.UserInfoJobTitle
    });
    }


    return View(matchingGiftApproveViewModels);
    }

    // GET: MatchingGiftApprove/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    MatchingGiftApprove matchingGiftApprove = bl.GetMatchingGiftApproveById((int)id);
    if (matchingGiftApprove == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    MatchingGiftApproveViewModel matchingGiftApproveViewModel = new MatchingGiftApproveViewModel()
    {
    MatchingGiftApproveID = matchingGiftApprove.MatchingGiftApproveID,
MatchingGiftID = matchingGiftApprove.MatchingGiftID,
UserInfoID = matchingGiftApprove.UserInfoID,
UserInfoJobTitle = matchingGiftApprove.UserInfoJobTitle
    };

    return View(matchingGiftApproveViewModel);

    }


    // GET: MatchingGiftApprove/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: MatchingGiftApprove/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(MatchingGiftApproveViewModel matchingGiftApproveViewModel)
    {
    try
    {
    if (matchingGiftApproveViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    MatchingGiftApprove matchingGiftApprove = new MatchingGiftApprove()
    {
    MatchingGiftApproveID = 1,
MatchingGiftID = matchingGiftApproveViewModel.MatchingGiftID,
UserInfoID = matchingGiftApproveViewModel.UserInfoID,
UserInfoJobTitle = matchingGiftApproveViewModel.UserInfoJobTitle
    };

    if (bl.InsertMatchingGiftApprove(matchingGiftApprove))
    {
    if (matchingGiftApprove.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2MatchingGiftApprove", new { id = matchingGiftApprove.MatchingGiftApproveID, area = "Admin" });
    }
    else
    {
    DisplayAlert(matchingGiftApprove.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(matchingGiftApprove));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(matchingGiftApproveViewModel);
    }

    // GET: MatchingGiftApprove/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    MatchingGiftApprove matchingGiftApprove = bl.GetMatchingGiftApproveById((int)id);
    if (matchingGiftApprove == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    MatchingGiftApproveViewModel matchingGiftApproveViewModel = new MatchingGiftApproveViewModel()
    {
    MatchingGiftApproveID = matchingGiftApprove.MatchingGiftApproveID,
MatchingGiftID = matchingGiftApprove.MatchingGiftID,
UserInfoID = matchingGiftApprove.UserInfoID,
UserInfoJobTitle = matchingGiftApprove.UserInfoJobTitle
    };

    return View(matchingGiftApproveViewModel);

    }

    // POST: MatchingGiftApprove/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, MatchingGiftApproveViewModel matchingGiftApproveViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (matchingGiftApproveViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    MatchingGiftApprove matchingGiftApprove = new MatchingGiftApprove()
    {
    MatchingGiftApproveID = matchingGiftApproveViewModel.MatchingGiftApproveID,
MatchingGiftID = matchingGiftApproveViewModel.MatchingGiftID,
UserInfoID = matchingGiftApproveViewModel.UserInfoID,
UserInfoJobTitle = matchingGiftApproveViewModel.UserInfoJobTitle
    };

    if (bl.UpdateMatchingGiftApprove(matchingGiftApprove))
    {
    if (matchingGiftApprove.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2MatchingGiftApprove", new { id = matchingGiftApprove.MatchingGiftApproveID, area = "Admin" });
    }
    else
    {
    DisplayAlert(matchingGiftApprove.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(matchingGiftApprove));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(matchingGiftApproveViewModel);
    }


    // POST: MatchingGiftApprove/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    MatchingGiftApprove matchingGiftApprove = bl.GetMatchingGiftApproveById(id);
    if (matchingGiftApprove != null)
    {

    if (bl.DeleteMatchingGiftApprove(id, matchingGiftApprove))
    {
    if (matchingGiftApprove.ErrID != 0)
    {
    msg = matchingGiftApprove.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "MatchingGiftApproveID cannot be zero.";
    }
    }
    else
    {
    msg = "MatchingGiftApprove is null.";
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

    protected string MsgText(MatchingGiftApprove matchingGiftApprove)
    {
    string msg = string.Empty;

    if (matchingGiftApprove != null)
    {

    Dictionary<string, string>
    isVal = bl.MatchingGiftApproveIsValid(matchingGiftApprove);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "MatchingGiftApprove cannot be null.";
    }

    return msg;
    }

    }

  
    }
  