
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
    
    public class TelerikMvcRecipientsCategoryController : AdminBaseObjectController
    {
    private IRecipientsCategoryBL bl;

    public TelerikMvcRecipientsCategoryController()
    {
    bl = new AdminRecipientsCategoryBL(new AdminRecipientsCategoryXmlRepository());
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

    List<RecipientsCategoryViewModel> recipientsCategoryViewModels = new List<RecipientsCategoryViewModel>();
    IEnumerable<RecipientsCategory> recipientsCategorys = bl.GetRecipientsCategorys();
    foreach (var recipientsCategory in recipientsCategorys)
    {
    recipientsCategoryViewModels.Add(new RecipientsCategoryViewModel()
    {
    RecipientsCategoryId = recipientsCategory.RecipientsCategoryId,
RecipientsCategoryNumber = recipientsCategory.RecipientsCategoryNumber,
RecipientsCategoryName = recipientsCategory.RecipientsCategoryName,
RecipientsCategoryActiveYesNo = recipientsCategory.RecipientsCategoryActiveYesNo
    });
    }
    return Json(recipientsCategoryViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, RecipientsCategoryViewModel recipientsCategoryViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (recipientsCategoryViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    RecipientsCategory recipientsCategory = new RecipientsCategory()
    {
    RecipientsCategoryId = 1,
RecipientsCategoryNumber = recipientsCategoryViewModel.RecipientsCategoryNumber,
RecipientsCategoryName = recipientsCategoryViewModel.RecipientsCategoryName,
RecipientsCategoryActiveYesNo = recipientsCategoryViewModel.RecipientsCategoryActiveYesNo
    };

    if (bl.InsertRecipientsCategory(recipientsCategory))
    {
    if (recipientsCategory.ErrID != 0)
    {
    DisplayAlert(recipientsCategory.ErrText);
    }
    else
    {
    recipientsCategoryViewModel.RecipientsCategoryId = recipientsCategory.RecipientsCategoryId;
    }
    }
    else
    {
    DisplayAlert(MsgText(recipientsCategory));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { recipientsCategoryViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, RecipientsCategoryViewModel recipientsCategoryViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (recipientsCategoryViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    RecipientsCategory recipientsCategory = new RecipientsCategory()
    {
    RecipientsCategoryId = recipientsCategoryViewModel.RecipientsCategoryId,
RecipientsCategoryNumber = recipientsCategoryViewModel.RecipientsCategoryNumber,
RecipientsCategoryName = recipientsCategoryViewModel.RecipientsCategoryName,
RecipientsCategoryActiveYesNo = recipientsCategoryViewModel.RecipientsCategoryActiveYesNo
    };

    if (bl.UpdateRecipientsCategory(recipientsCategory))
    {
    if (recipientsCategory.ErrID != 0)
    {
    DisplayAlert(recipientsCategory.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(recipientsCategory));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { recipientsCategoryViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, RecipientsCategoryViewModel recipientsCategoryViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (recipientsCategoryViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    RecipientsCategory recipientsCategory = bl.GetRecipientsCategoryById(recipientsCategoryViewModel.RecipientsCategoryId);

    if (bl.DeleteRecipientsCategory(recipientsCategory.RecipientsCategoryId, recipientsCategory))
    {
    if (recipientsCategory.ErrID != 0)
    {
    DisplayAlert(recipientsCategory.ErrText);
    }
    }
    else
    {
    DisplayAlert("RecipientsCategoryId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { recipientsCategoryViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(RecipientsCategory recipientsCategory)
    {
    string msg = string.Empty;

    if (recipientsCategory != null)
    {

    Dictionary<string, string>
    isVal = bl.RecipientsCategoryIsValid(recipientsCategory);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "RecipientsCategory cannot be null.";
    }

    return msg;
    }

    }
  
    }
  