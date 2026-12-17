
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
    
    public class TelerikMvc2MatchingGiftController : AdminBaseObjectController
    {
    // GET: MatchingGift
    private IMatchingGiftBL bl;

    public TelerikMvc2MatchingGiftController()
    {
    bl = new AdminMatchingGiftBL(new AdminMatchingGiftXmlRepository());
    }

    public ActionResult Index()
    {
    List<MatchingGiftViewModel> matchingGiftViewModels = new List<MatchingGiftViewModel>();
    IEnumerable<MatchingGift> matchingGifts = bl.GetMatchingGifts();
    foreach (var matchingGift in matchingGifts)
    {
    matchingGiftViewModels.Add(new MatchingGiftViewModel()
    {
    MatchingGiftID = matchingGift.MatchingGiftID,
MatchingGiftUserInfoStatusID = matchingGift.MatchingGiftUserInfoStatusID,
MatchingGiftUserInfoCompanyID = matchingGift.MatchingGiftUserInfoCompanyID,
DonorEmployeeID = matchingGift.DonorEmployeeID,
DonorDateGift = matchingGift.DonorDateGift,
DonorAmountGift = matchingGift.DonorAmountGift,
DonorAmountMatched = matchingGift.DonorAmountMatched,
DonorTypeGiftID = matchingGift.DonorTypeGiftID,
DonorOrganizationID = matchingGift.DonorOrganizationID,
DonorRestrictionPurpose = matchingGift.DonorRestrictionPurpose,
DonorStock = matchingGift.DonorStock,
DonorFamilyRelationshipYesNo = matchingGift.DonorFamilyRelationshipYesNo,
DonorFamilyRelationship = matchingGift.DonorFamilyRelationship,
RecipientsOrganizationID = matchingGift.RecipientsOrganizationID,
RecipientsIRSCodeID = matchingGift.RecipientsIRSCodeID,
RecipientsDateGift = matchingGift.RecipientsDateGift,
RecipientsAmountGift = matchingGift.RecipientsAmountGift,
RecipientsAmountTaxDeductible = matchingGift.RecipientsAmountTaxDeductible,
RecipientsCopyDonorReceiptYesNo = matchingGift.RecipientsCopyDonorReceiptYesNo,
RecipientsFamilyRelationshipYesNo = matchingGift.RecipientsFamilyRelationshipYesNo,
MatchingGiftActiveYesNo = matchingGift.MatchingGiftActiveYesNo
    });
    }


    return View(matchingGiftViewModels);
    }

    // GET: MatchingGift/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    MatchingGift matchingGift = bl.GetMatchingGiftById((int)id);
    if (matchingGift == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    MatchingGiftViewModel matchingGiftViewModel = new MatchingGiftViewModel()
    {
    MatchingGiftID = matchingGift.MatchingGiftID,
MatchingGiftUserInfoStatusID = matchingGift.MatchingGiftUserInfoStatusID,
MatchingGiftUserInfoCompanyID = matchingGift.MatchingGiftUserInfoCompanyID,
DonorEmployeeID = matchingGift.DonorEmployeeID,
DonorDateGift = matchingGift.DonorDateGift,
DonorAmountGift = matchingGift.DonorAmountGift,
DonorAmountMatched = matchingGift.DonorAmountMatched,
DonorTypeGiftID = matchingGift.DonorTypeGiftID,
DonorOrganizationID = matchingGift.DonorOrganizationID,
DonorRestrictionPurpose = matchingGift.DonorRestrictionPurpose,
DonorStock = matchingGift.DonorStock,
DonorFamilyRelationshipYesNo = matchingGift.DonorFamilyRelationshipYesNo,
DonorFamilyRelationship = matchingGift.DonorFamilyRelationship,
RecipientsOrganizationID = matchingGift.RecipientsOrganizationID,
RecipientsIRSCodeID = matchingGift.RecipientsIRSCodeID,
RecipientsDateGift = matchingGift.RecipientsDateGift,
RecipientsAmountGift = matchingGift.RecipientsAmountGift,
RecipientsAmountTaxDeductible = matchingGift.RecipientsAmountTaxDeductible,
RecipientsCopyDonorReceiptYesNo = matchingGift.RecipientsCopyDonorReceiptYesNo,
RecipientsFamilyRelationshipYesNo = matchingGift.RecipientsFamilyRelationshipYesNo,
MatchingGiftActiveYesNo = matchingGift.MatchingGiftActiveYesNo
    };

    return View(matchingGiftViewModel);

    }


    // GET: MatchingGift/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: MatchingGift/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(MatchingGiftViewModel matchingGiftViewModel)
    {
    try
    {
    if (matchingGiftViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    MatchingGift matchingGift = new MatchingGift()
    {
    MatchingGiftID = 1,
MatchingGiftUserInfoStatusID = matchingGiftViewModel.MatchingGiftUserInfoStatusID,
MatchingGiftUserInfoCompanyID = matchingGiftViewModel.MatchingGiftUserInfoCompanyID,
DonorEmployeeID = matchingGiftViewModel.DonorEmployeeID,
DonorDateGift = matchingGiftViewModel.DonorDateGift,
DonorAmountGift = matchingGiftViewModel.DonorAmountGift,
DonorAmountMatched = matchingGiftViewModel.DonorAmountMatched,
DonorTypeGiftID = matchingGiftViewModel.DonorTypeGiftID,
DonorOrganizationID = matchingGiftViewModel.DonorOrganizationID,
DonorRestrictionPurpose = matchingGiftViewModel.DonorRestrictionPurpose,
DonorStock = matchingGiftViewModel.DonorStock,
DonorFamilyRelationshipYesNo = matchingGiftViewModel.DonorFamilyRelationshipYesNo,
DonorFamilyRelationship = matchingGiftViewModel.DonorFamilyRelationship,
RecipientsOrganizationID = matchingGiftViewModel.RecipientsOrganizationID,
RecipientsIRSCodeID = matchingGiftViewModel.RecipientsIRSCodeID,
RecipientsDateGift = matchingGiftViewModel.RecipientsDateGift,
RecipientsAmountGift = matchingGiftViewModel.RecipientsAmountGift,
RecipientsAmountTaxDeductible = matchingGiftViewModel.RecipientsAmountTaxDeductible,
RecipientsCopyDonorReceiptYesNo = matchingGiftViewModel.RecipientsCopyDonorReceiptYesNo,
RecipientsFamilyRelationshipYesNo = matchingGiftViewModel.RecipientsFamilyRelationshipYesNo,
MatchingGiftActiveYesNo = matchingGiftViewModel.MatchingGiftActiveYesNo
    };

    if (bl.InsertMatchingGift(matchingGift))
    {
    if (matchingGift.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2MatchingGift", new { id = matchingGift.MatchingGiftID, area = "Admin" });
    }
    else
    {
    DisplayAlert(matchingGift.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(matchingGift));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(matchingGiftViewModel);
    }

    // GET: MatchingGift/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    MatchingGift matchingGift = bl.GetMatchingGiftById((int)id);
    if (matchingGift == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    MatchingGiftViewModel matchingGiftViewModel = new MatchingGiftViewModel()
    {
    MatchingGiftID = matchingGift.MatchingGiftID,
MatchingGiftUserInfoStatusID = matchingGift.MatchingGiftUserInfoStatusID,
MatchingGiftUserInfoCompanyID = matchingGift.MatchingGiftUserInfoCompanyID,
DonorEmployeeID = matchingGift.DonorEmployeeID,
DonorDateGift = matchingGift.DonorDateGift,
DonorAmountGift = matchingGift.DonorAmountGift,
DonorAmountMatched = matchingGift.DonorAmountMatched,
DonorTypeGiftID = matchingGift.DonorTypeGiftID,
DonorOrganizationID = matchingGift.DonorOrganizationID,
DonorRestrictionPurpose = matchingGift.DonorRestrictionPurpose,
DonorStock = matchingGift.DonorStock,
DonorFamilyRelationshipYesNo = matchingGift.DonorFamilyRelationshipYesNo,
DonorFamilyRelationship = matchingGift.DonorFamilyRelationship,
RecipientsOrganizationID = matchingGift.RecipientsOrganizationID,
RecipientsIRSCodeID = matchingGift.RecipientsIRSCodeID,
RecipientsDateGift = matchingGift.RecipientsDateGift,
RecipientsAmountGift = matchingGift.RecipientsAmountGift,
RecipientsAmountTaxDeductible = matchingGift.RecipientsAmountTaxDeductible,
RecipientsCopyDonorReceiptYesNo = matchingGift.RecipientsCopyDonorReceiptYesNo,
RecipientsFamilyRelationshipYesNo = matchingGift.RecipientsFamilyRelationshipYesNo,
MatchingGiftActiveYesNo = matchingGift.MatchingGiftActiveYesNo
    };

    return View(matchingGiftViewModel);

    }

    // POST: MatchingGift/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, MatchingGiftViewModel matchingGiftViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (matchingGiftViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    MatchingGift matchingGift = new MatchingGift()
    {
    MatchingGiftID = matchingGiftViewModel.MatchingGiftID,
MatchingGiftUserInfoStatusID = matchingGiftViewModel.MatchingGiftUserInfoStatusID,
MatchingGiftUserInfoCompanyID = matchingGiftViewModel.MatchingGiftUserInfoCompanyID,
DonorEmployeeID = matchingGiftViewModel.DonorEmployeeID,
DonorDateGift = matchingGiftViewModel.DonorDateGift,
DonorAmountGift = matchingGiftViewModel.DonorAmountGift,
DonorAmountMatched = matchingGiftViewModel.DonorAmountMatched,
DonorTypeGiftID = matchingGiftViewModel.DonorTypeGiftID,
DonorOrganizationID = matchingGiftViewModel.DonorOrganizationID,
DonorRestrictionPurpose = matchingGiftViewModel.DonorRestrictionPurpose,
DonorStock = matchingGiftViewModel.DonorStock,
DonorFamilyRelationshipYesNo = matchingGiftViewModel.DonorFamilyRelationshipYesNo,
DonorFamilyRelationship = matchingGiftViewModel.DonorFamilyRelationship,
RecipientsOrganizationID = matchingGiftViewModel.RecipientsOrganizationID,
RecipientsIRSCodeID = matchingGiftViewModel.RecipientsIRSCodeID,
RecipientsDateGift = matchingGiftViewModel.RecipientsDateGift,
RecipientsAmountGift = matchingGiftViewModel.RecipientsAmountGift,
RecipientsAmountTaxDeductible = matchingGiftViewModel.RecipientsAmountTaxDeductible,
RecipientsCopyDonorReceiptYesNo = matchingGiftViewModel.RecipientsCopyDonorReceiptYesNo,
RecipientsFamilyRelationshipYesNo = matchingGiftViewModel.RecipientsFamilyRelationshipYesNo,
MatchingGiftActiveYesNo = matchingGiftViewModel.MatchingGiftActiveYesNo
    };

    if (bl.UpdateMatchingGift(matchingGift))
    {
    if (matchingGift.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2MatchingGift", new { id = matchingGift.MatchingGiftID, area = "Admin" });
    }
    else
    {
    DisplayAlert(matchingGift.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(matchingGift));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(matchingGiftViewModel);
    }


    // POST: MatchingGift/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    MatchingGift matchingGift = bl.GetMatchingGiftById(id);
    if (matchingGift != null)
    {

    if (bl.DeleteMatchingGift(id, matchingGift))
    {
    if (matchingGift.ErrID != 0)
    {
    msg = matchingGift.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "MatchingGiftID cannot be zero.";
    }
    }
    else
    {
    msg = "MatchingGift is null.";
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

    protected string MsgText(MatchingGift matchingGift)
    {
    string msg = string.Empty;

    if (matchingGift != null)
    {

    Dictionary<string, string>
    isVal = bl.MatchingGiftIsValid(matchingGift);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "MatchingGift cannot be null.";
    }

    return msg;
    }

    }

  
    }
  