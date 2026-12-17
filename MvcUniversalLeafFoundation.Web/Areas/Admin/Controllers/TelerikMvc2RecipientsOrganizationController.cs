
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
    
    public class TelerikMvc2RecipientsOrganizationController : AdminBaseObjectController
    {
    // GET: RecipientsOrganization
    private IRecipientsOrganizationBL bl;

    public TelerikMvc2RecipientsOrganizationController()
    {
    bl = new AdminRecipientsOrganizationBL(new AdminRecipientsOrganizationXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(recipientsOrganizationViewModels);
    }

    // GET: RecipientsOrganization/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    RecipientsOrganization recipientsOrganization = bl.GetRecipientsOrganizationById((int)id);
    if (recipientsOrganization == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RecipientsOrganizationViewModel recipientsOrganizationViewModel = new RecipientsOrganizationViewModel()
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
    };

    return View(recipientsOrganizationViewModel);

    }


    // GET: RecipientsOrganization/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: RecipientsOrganization/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(RecipientsOrganizationViewModel recipientsOrganizationViewModel)
    {
    try
    {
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
    if (recipientsOrganization.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2RecipientsOrganization", new { id = recipientsOrganization.RecipientsOrganizationId, area = "Admin" });
    }
    else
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
    return View(recipientsOrganizationViewModel);
    }

    // GET: RecipientsOrganization/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    RecipientsOrganization recipientsOrganization = bl.GetRecipientsOrganizationById((int)id);
    if (recipientsOrganization == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RecipientsOrganizationViewModel recipientsOrganizationViewModel = new RecipientsOrganizationViewModel()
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
    };

    return View(recipientsOrganizationViewModel);

    }

    // POST: RecipientsOrganization/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, RecipientsOrganizationViewModel recipientsOrganizationViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (recipientsOrganization.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2RecipientsOrganization", new { id = recipientsOrganization.RecipientsOrganizationId, area = "Admin" });
    }
    else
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
    return View(recipientsOrganizationViewModel);
    }


    // POST: RecipientsOrganization/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    RecipientsOrganization recipientsOrganization = bl.GetRecipientsOrganizationById(id);
    if (recipientsOrganization != null)
    {

    if (bl.DeleteRecipientsOrganization(id, recipientsOrganization))
    {
    if (recipientsOrganization.ErrID != 0)
    {
    msg = recipientsOrganization.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "RecipientsOrganizationId cannot be zero.";
    }
    }
    else
    {
    msg = "RecipientsOrganization is null.";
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
  