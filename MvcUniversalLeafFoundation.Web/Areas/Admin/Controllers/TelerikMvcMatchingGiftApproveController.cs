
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
    
    public class TelerikMvcMatchingGiftApproveController : AdminBaseObjectController
    {
    private IMatchingGiftApproveBL bl;

    public TelerikMvcMatchingGiftApproveController()
    {
    bl = new AdminMatchingGiftApproveBL(new AdminMatchingGiftApproveXmlRepository());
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
    return Json(matchingGiftApproveViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, MatchingGiftApproveViewModel matchingGiftApproveViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (matchingGiftApprove.ErrID != 0)
    {
    DisplayAlert(matchingGiftApprove.ErrText);
    }
    else
    {
    matchingGiftApproveViewModel.MatchingGiftApproveID = matchingGiftApprove.MatchingGiftApproveID;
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

    return Json(new[] { matchingGiftApproveViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, MatchingGiftApproveViewModel matchingGiftApproveViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (matchingGiftApprove.ErrID != 0)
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

    return Json(new[] { matchingGiftApproveViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, MatchingGiftApproveViewModel matchingGiftApproveViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (matchingGiftApproveViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    MatchingGiftApprove matchingGiftApprove = bl.GetMatchingGiftApproveById(matchingGiftApproveViewModel.MatchingGiftApproveID);

    if (bl.DeleteMatchingGiftApprove(matchingGiftApprove.MatchingGiftApproveID, matchingGiftApprove))
    {
    if (matchingGiftApprove.ErrID != 0)
    {
    DisplayAlert(matchingGiftApprove.ErrText);
    }
    }
    else
    {
    DisplayAlert("MatchingGiftApproveID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { matchingGiftApproveViewModel }.ToDataSourceResult(request, ModelState));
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
  