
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
    
    public class TelerikMvcRecipientsOrganizationController : AdminBaseObjectController
    {
    private IRecipientsOrganizationBL bl;

    public TelerikMvcRecipientsOrganizationController()
    {
    bl = new AdminRecipientsOrganizationBL(new AdminRecipientsOrganizationXmlRepository());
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

    List<RecipientsOrganizationViewModel> recipientsOrganizationViewModels = new List<RecipientsOrganizationViewModel>();
    IEnumerable<RecipientsOrganization> recipientsOrganizations = bl.GetRecipientsOrganizations();
    foreach (var recipientsOrganization in recipientsOrganizations)
    {
    recipientsOrganizationViewModels.Add(new RecipientsOrganizationViewModel()
    {
    RecipientsOrganizationId = recipientsOrganization.RecipientsOrganizationId,
RecipientsCategoryId = recipientsOrganization.RecipientsCategoryId,
RecipientsEIN = recipientsOrganization.RecipientsEIN,
RecipientsOrganizationName = recipientsOrganization.RecipientsOrganizationName,
RecipientsAddress1 = recipientsOrganization.RecipientsAddress1,
RecipientsAddress2 = recipientsOrganization.RecipientsAddress2,
RecipientsCityStateZip = recipientsOrganization.RecipientsCityStateZip,
RecipientsTelephone = recipientsOrganization.RecipientsTelephone,
RecipientsEmailAddress = recipientsOrganization.RecipientsEmailAddress,
RecipientsWebsiteAddress = recipientsOrganization.RecipientsWebsiteAddress,
RecipientsOrganizationActiveYesNo = recipientsOrganization.RecipientsOrganizationActiveYesNo
    });
    }
    return Json(recipientsOrganizationViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, RecipientsOrganizationViewModel recipientsOrganizationViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (recipientsOrganizationViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    RecipientsOrganization recipientsOrganization = new RecipientsOrganization()
    {
    RecipientsOrganizationId = 1,
RecipientsCategoryId = recipientsOrganizationViewModel.RecipientsCategoryId,
RecipientsEIN = recipientsOrganizationViewModel.RecipientsEIN,
RecipientsOrganizationName = recipientsOrganizationViewModel.RecipientsOrganizationName,
RecipientsAddress1 = recipientsOrganizationViewModel.RecipientsAddress1,
RecipientsAddress2 = recipientsOrganizationViewModel.RecipientsAddress2,
RecipientsCityStateZip = recipientsOrganizationViewModel.RecipientsCityStateZip,
RecipientsTelephone = recipientsOrganizationViewModel.RecipientsTelephone,
RecipientsEmailAddress = recipientsOrganizationViewModel.RecipientsEmailAddress,
RecipientsWebsiteAddress = recipientsOrganizationViewModel.RecipientsWebsiteAddress,
RecipientsOrganizationActiveYesNo = recipientsOrganizationViewModel.RecipientsOrganizationActiveYesNo
    };

    if (bl.InsertRecipientsOrganization(recipientsOrganization))
    {
    if (recipientsOrganization.ErrID != 0)
    {
    DisplayAlert(recipientsOrganization.ErrText);
    }
    else
    {
    recipientsOrganizationViewModel.RecipientsOrganizationId = recipientsOrganization.RecipientsOrganizationId;
    }
    }
    else
    {
    DisplayAlert(MsgText(recipientsOrganization));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { recipientsOrganizationViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, RecipientsOrganizationViewModel recipientsOrganizationViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (recipientsOrganizationViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    RecipientsOrganization recipientsOrganization = new RecipientsOrganization()
    {
    RecipientsOrganizationId = recipientsOrganizationViewModel.RecipientsOrganizationId,
RecipientsCategoryId = recipientsOrganizationViewModel.RecipientsCategoryId,
RecipientsEIN = recipientsOrganizationViewModel.RecipientsEIN,
RecipientsOrganizationName = recipientsOrganizationViewModel.RecipientsOrganizationName,
RecipientsAddress1 = recipientsOrganizationViewModel.RecipientsAddress1,
RecipientsAddress2 = recipientsOrganizationViewModel.RecipientsAddress2,
RecipientsCityStateZip = recipientsOrganizationViewModel.RecipientsCityStateZip,
RecipientsTelephone = recipientsOrganizationViewModel.RecipientsTelephone,
RecipientsEmailAddress = recipientsOrganizationViewModel.RecipientsEmailAddress,
RecipientsWebsiteAddress = recipientsOrganizationViewModel.RecipientsWebsiteAddress,
RecipientsOrganizationActiveYesNo = recipientsOrganizationViewModel.RecipientsOrganizationActiveYesNo
    };

    if (bl.UpdateRecipientsOrganization(recipientsOrganization))
    {
    if (recipientsOrganization.ErrID != 0)
    {
    DisplayAlert(recipientsOrganization.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(recipientsOrganization));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { recipientsOrganizationViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, RecipientsOrganizationViewModel recipientsOrganizationViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (recipientsOrganizationViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    RecipientsOrganization recipientsOrganization = bl.GetRecipientsOrganizationById(recipientsOrganizationViewModel.RecipientsOrganizationId);

    if (bl.DeleteRecipientsOrganization(recipientsOrganization.RecipientsOrganizationId, recipientsOrganization))
    {
    if (recipientsOrganization.ErrID != 0)
    {
    DisplayAlert(recipientsOrganization.ErrText);
    }
    }
    else
    {
    DisplayAlert("RecipientsOrganizationId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { recipientsOrganizationViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(RecipientsOrganization recipientsOrganization)
    {
    string msg = string.Empty;

    if (recipientsOrganization != null)
    {

    Dictionary<string, string>
    isVal = bl.RecipientsOrganizationIsValid(recipientsOrganization);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "RecipientsOrganization cannot be null.";
    }

    return msg;
    }

    }
  
    }
  