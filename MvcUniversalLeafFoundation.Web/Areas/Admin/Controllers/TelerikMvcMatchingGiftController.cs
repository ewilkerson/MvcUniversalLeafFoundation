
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
    
    public class TelerikMvcMatchingGiftController : AdminBaseObjectController
    {
    private IMatchingGiftBL bl;

    public TelerikMvcMatchingGiftController()
    {
    bl = new AdminMatchingGiftBL(new AdminMatchingGiftXmlRepository());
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
    return Json(matchingGiftViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, MatchingGiftViewModel matchingGiftViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (matchingGift.ErrID != 0)
    {
    DisplayAlert(matchingGift.ErrText);
    }
    else
    {
    matchingGiftViewModel.MatchingGiftID = matchingGift.MatchingGiftID;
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

    return Json(new[] { matchingGiftViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, MatchingGiftViewModel matchingGiftViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (matchingGift.ErrID != 0)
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

    return Json(new[] { matchingGiftViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, MatchingGiftViewModel matchingGiftViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (matchingGiftViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    MatchingGift matchingGift = bl.GetMatchingGiftById(matchingGiftViewModel.MatchingGiftID);

    if (bl.DeleteMatchingGift(matchingGift.MatchingGiftID, matchingGift))
    {
    if (matchingGift.ErrID != 0)
    {
    DisplayAlert(matchingGift.ErrText);
    }
    }
    else
    {
    DisplayAlert("MatchingGiftID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { matchingGiftViewModel }.ToDataSourceResult(request, ModelState));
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
  