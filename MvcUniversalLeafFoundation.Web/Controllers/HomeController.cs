
using MvcUniversalLeafFoundation.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using MvcUniversalLeafFoundation.Repository;
using MvcUniversalLeafFoundation.Web.Models;
using MvcUniversalLeafFoundation.BL;
using MvcUniversalLeafFoundation.Models.Interface;

namespace MvcUniversalLeafFoundation.Web.Controllers
{
    public class HomeController : BaseController
    {
        // GET: ViewMatchingGift
        private IViewMatchingGiftBL bl;


        public HomeController()
        {
            bl = new ViewMatchingGiftBL(new ViewMatchingGiftXmlRepository());
        }

        public ActionResult Index()
        {
            List<ViewMatchingGiftViewModel> viewMatchingGiftViewModels = new List<ViewMatchingGiftViewModel>();
            int userInfoID = SessionBool() ? (int)Session[SessionName() + "UserInfoID"] : 0;
            IEnumerable<ViewMatchingGift> viewMatchingGifts = bl.GetViewMatchingGifts(userInfoID);
            foreach (var viewMatchingGift in viewMatchingGifts)
            {
                viewMatchingGiftViewModels.Add(new ViewMatchingGiftViewModel()
                {
                    MatchingGiftID = viewMatchingGift.MatchingGiftID,
                    MatchingGiftUserInfoStatusID = viewMatchingGift.MatchingGiftUserInfoStatusID,
                    MatchingGiftUserInfoCompanyID = viewMatchingGift.MatchingGiftUserInfoCompanyID,
                    DonorEmployeeID = viewMatchingGift.DonorEmployeeID,
                    DonorDateGift = viewMatchingGift.DonorDateGift,
                    DonorAmountGift = viewMatchingGift.DonorAmountGift,
                    DonorAmountMatched = viewMatchingGift.DonorAmountMatched,
                    DonorTypeGiftID = viewMatchingGift.DonorTypeGiftID,
                    DonorOrganizationID = viewMatchingGift.DonorOrganizationID,
                    DonorRestrictionPurpose = viewMatchingGift.DonorRestrictionPurpose,
                    DonorStock = viewMatchingGift.DonorStock,
                    DonorFamilyRelationshipYesNo = viewMatchingGift.DonorFamilyRelationshipYesNo,
                    DonorFamilyRelationship = viewMatchingGift.DonorFamilyRelationship,
                    RecipientsOrganizationID = viewMatchingGift.RecipientsOrganizationID,
                    RecipientsIRSCodeID = viewMatchingGift.RecipientsIRSCodeID,
                    RecipientsDateGift = viewMatchingGift.RecipientsDateGift,
                    RecipientsAmountGift = viewMatchingGift.RecipientsAmountGift,
                    RecipientsAmountTaxDeductible = viewMatchingGift.RecipientsAmountTaxDeductible,
                    RecipientsCopyDonorReceiptYesNo = viewMatchingGift.RecipientsCopyDonorReceiptYesNo,
                    RecipientsFamilyRelationshipYesNo = viewMatchingGift.RecipientsFamilyRelationshipYesNo,
                    MatchingGiftActiveYesNo = viewMatchingGift.MatchingGiftActiveYesNo,
                    IRSCodeName = viewMatchingGift.IRSCodeName,
                    TypeGiftName = viewMatchingGift.TypeGiftName,
                    RecipientsOrganizationName = viewMatchingGift.RecipientsOrganizationName,
                    UserInfoCompanyName = viewMatchingGift.UserInfoCompanyName,
                    UserInfoStatusName = viewMatchingGift.UserInfoStatusName,
                    DonorOrganizationName = viewMatchingGift.DonorOrganizationName,
                    EmployeeFullName = viewMatchingGift.EmployeeFullName,

                });
            }

            return View(viewMatchingGiftViewModels);
        }


    }

}
