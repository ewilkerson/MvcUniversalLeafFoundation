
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

    public class TelerikMvc2ViewMatchingGiftController : AdminBaseObjectController
    {
        // GET: ViewMatchingGift
        private IViewMatchingGiftBL bl;


        public TelerikMvc2ViewMatchingGiftController()
        {
            bl = new AdminViewMatchingGiftBL(new AdminViewMatchingGiftXmlRepository());
        }

        private void BindUserInfo(int id)
        {
            try
            {
                if (id != 0)
                {
                    IEnumerable<MatchingGiftApprove> viewMatchingGiftApprovesLists = bl.GetViewMatchingGiftApprovesById(id);
                    ViewData["viewMatchingGiftApprovesLists"] = viewMatchingGiftApprovesLists;

                    IEnumerable<MatchingGiftLog> viewMatchingGiftLogsLists = bl.GetViewMatchingGiftLogsById(id);
                    ViewData["viewMatchingGiftLogsLists"] = viewMatchingGiftLogsLists;
                }
                else
                {
                    DisplayAlert("id cannot be zero.");
                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.Ex(exception);
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");

            }
        }

        private void BindUserInfo2()
        {
            try
            {
                int userInfoID = SessionBool() ? (int)Session[SessionName() + "UserInfoID"] : 0;
                IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = bl.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
                ViewData["userInfoUserInfoCompanyXrefLists"] = userInfoUserInfoCompanyXrefLists;

                IEmployeeBL blEmployee = new AdminEmployeeBL(new AdminEmployeeXmlRepository());
                IEnumerable<Employee> employeeLists = blEmployee.GetEmployees();
                ViewData["employeeLists"] = employeeLists;

                ITypeGiftBL blTypeGift = new AdminTypeGiftBL(new AdminTypeGiftXmlRepository());
                IEnumerable<TypeGift> typeGiftLists = blTypeGift.GetTypeGifts();
                ViewData["typeGiftLists"] = typeGiftLists;

                IUserInfoCompanyBL blDonorOrganization = new AdminUserInfoCompanyBL(new AdminUserInfoCompanyXmlRepository());
                IEnumerable<UserInfoCompany> donorOrganizationLists = blDonorOrganization.GetUserInfoCompanys();
                ViewData["donorOrganizationLists"] = donorOrganizationLists;


                IIRSCodeBL blIRSCode = new AdminIRSCodeBL(new AdminIRSCodeXmlRepository());
                IEnumerable<IRSCode> irsCodeLists = blIRSCode.GetIRSCodes();
                ViewData["irsCodeLists"] = irsCodeLists;

                IRecipientsOrganizationBL blRecipientsOrganization = new AdminRecipientsOrganizationBL(new AdminRecipientsOrganizationXmlRepository());
                IEnumerable<RecipientsOrganization> recipientsOrganizationLists = blRecipientsOrganization.GetRecipientsOrganizations();
                ViewData["recipientsOrganizationLists"] = recipientsOrganizationLists;

            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.Ex(exception);
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");

            }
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

        // GET: ViewMatchingGift/Details
        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            ViewMatchingGift viewMatchingGift = bl.GetViewMatchingGiftById((int)id);
            if (viewMatchingGift == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            ViewMatchingGiftViewModel viewMatchingGiftViewModel = new ViewMatchingGiftViewModel()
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

            };
            BindUserInfo((int)id);
            return View(viewMatchingGiftViewModel);

        }


        // GET: ViewMatchingGift/Create
        public ActionResult Create()
        {
            ViewMatchingGiftViewModel viewMatchingGiftViewModel = new ViewMatchingGiftViewModel()
            {
                MatchingGiftID = 1,
                MatchingGiftUserInfoStatusID = (int)EnumUserInfoStatus.Created,
                MatchingGiftUserInfoCompanyID = 1,
                UserInfoStatusName = "Not Created",
                DonorEmployeeID = 1,
                DonorTypeGiftID = 1,
                DonorOrganizationID = 1,
                RecipientsOrganizationID = 1,
                RecipientsIRSCodeID = 1,

            };
            BindUserInfo2();
            return View(viewMatchingGiftViewModel);
        }

        // POST: ViewMatchingGift/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ViewMatchingGiftViewModel viewMatchingGiftViewModel)
        {
            try
            {

                if (viewMatchingGiftViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                int userInfoCompanyID;
                bool successUserInfoCompanyID = int.TryParse(viewMatchingGiftViewModel.UserInfoCompanyIDString, out userInfoCompanyID);
                if (!successUserInfoCompanyID)
                {
                    userInfoCompanyID = 0;
                }
                viewMatchingGiftViewModel.MatchingGiftUserInfoCompanyID = userInfoCompanyID;

                int donorEmployeeID;
                bool successDonorEmployeeID = int.TryParse(viewMatchingGiftViewModel.DonorEmployeeIDString, out donorEmployeeID);
                if (!successDonorEmployeeID)
                {
                    donorEmployeeID = 0;
                }
                viewMatchingGiftViewModel.DonorEmployeeID = donorEmployeeID;

                int donorTypeGiftID;
                bool successDonorTypeGiftID = int.TryParse(viewMatchingGiftViewModel.DonorTypeGiftIDString, out donorTypeGiftID);
                if (!successDonorTypeGiftID)
                {
                    donorTypeGiftID = 0;
                }
                viewMatchingGiftViewModel.DonorTypeGiftID = donorTypeGiftID;

                int donorOrganizationID;
                bool successDonorOrganizationID = int.TryParse(viewMatchingGiftViewModel.DonorOrganizationIDString, out donorOrganizationID);
                if (!successDonorOrganizationID)
                {
                    donorOrganizationID = 0;
                }
                viewMatchingGiftViewModel.DonorOrganizationID = donorOrganizationID;

                int recipientsOrganizationID;
                bool successRecipientsOrganizationID = int.TryParse(viewMatchingGiftViewModel.RecipientsOrganizationIDString, out recipientsOrganizationID);
                if (!successRecipientsOrganizationID)
                {
                    recipientsOrganizationID = 0;
                }
                viewMatchingGiftViewModel.RecipientsOrganizationID = recipientsOrganizationID;

                int recipientsIRSCodeID;
                bool successRecipientsIRSCodeID = int.TryParse(viewMatchingGiftViewModel.RecipientsIRSCodeIDString, out recipientsIRSCodeID);
                if (!successRecipientsIRSCodeID)
                {
                    recipientsIRSCodeID = 0;
                }
                viewMatchingGiftViewModel.RecipientsIRSCodeID = recipientsIRSCodeID;


                if (ModelState.IsValid)
                {

                    ViewMatchingGift viewMatchingGift = new ViewMatchingGift()
                    {
                        MatchingGiftID = viewMatchingGiftViewModel.MatchingGiftID,
                        MatchingGiftUserInfoStatusID = viewMatchingGiftViewModel.MatchingGiftUserInfoStatusID,
                        MatchingGiftUserInfoCompanyID = viewMatchingGiftViewModel.MatchingGiftUserInfoCompanyID,
                        DonorEmployeeID = viewMatchingGiftViewModel.DonorEmployeeID,
                        DonorDateGift = viewMatchingGiftViewModel.DonorDateGift,
                        DonorAmountGift = viewMatchingGiftViewModel.DonorAmountGift,
                        DonorAmountMatched = viewMatchingGiftViewModel.DonorAmountMatched,
                        DonorTypeGiftID = viewMatchingGiftViewModel.DonorTypeGiftID,
                        DonorOrganizationID = viewMatchingGiftViewModel.DonorOrganizationID,
                        DonorRestrictionPurpose = viewMatchingGiftViewModel.DonorRestrictionPurpose,
                        DonorStock = viewMatchingGiftViewModel.DonorStock,
                        DonorFamilyRelationshipYesNo = viewMatchingGiftViewModel.DonorFamilyRelationshipYesNo,
                        DonorFamilyRelationship = viewMatchingGiftViewModel.DonorFamilyRelationship,
                        RecipientsOrganizationID = viewMatchingGiftViewModel.RecipientsOrganizationID,
                        RecipientsIRSCodeID = viewMatchingGiftViewModel.RecipientsIRSCodeID,
                        RecipientsDateGift = viewMatchingGiftViewModel.RecipientsDateGift,
                        RecipientsAmountGift = viewMatchingGiftViewModel.RecipientsAmountGift,
                        RecipientsAmountTaxDeductible = viewMatchingGiftViewModel.RecipientsAmountTaxDeductible,
                        RecipientsCopyDonorReceiptYesNo = viewMatchingGiftViewModel.RecipientsCopyDonorReceiptYesNo,
                        RecipientsFamilyRelationshipYesNo = viewMatchingGiftViewModel.RecipientsFamilyRelationshipYesNo,
                        MatchingGiftActiveYesNo = viewMatchingGiftViewModel.MatchingGiftActiveYesNo,
                    };

                    if (bl.InsertViewMatchingGift(viewMatchingGift))
                    {
                        if (viewMatchingGift.ErrID == 0)
                        {
                            return RedirectToAction("Edit", "TelerikMvc2ViewMatchingGift", new { id = viewMatchingGift.MatchingGiftID, area = "Admin" });
                        }
                        else
                        {
                            DisplayAlert(viewMatchingGift.ErrText);
                        }
                    }
                    else
                    {
                        DisplayAlert(MsgText(viewMatchingGift));
                    }
                }

                BindUserInfo2();

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return View(viewMatchingGiftViewModel);
        }


        // GET: ViewMatchingGift/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            ViewMatchingGift viewMatchingGift = bl.GetViewMatchingGiftById((int)id);
            if (viewMatchingGift == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            ViewMatchingGiftViewModel viewMatchingGiftViewModel = new ViewMatchingGiftViewModel()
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

                UserInfoCompanyIDString = viewMatchingGift.MatchingGiftUserInfoCompanyID.ToString(),
                DonorEmployeeIDString = viewMatchingGift.DonorEmployeeID.ToString(),
                DonorTypeGiftIDString = viewMatchingGift.DonorTypeGiftID.ToString(),
                DonorOrganizationIDString = viewMatchingGift.DonorOrganizationID.ToString(),
                RecipientsOrganizationIDString = viewMatchingGift.RecipientsOrganizationID.ToString(),
                RecipientsIRSCodeIDString = viewMatchingGift.RecipientsIRSCodeID.ToString(),

            };

            ButtonEditApprovedYesNo((int)id, viewMatchingGiftViewModel.MatchingGiftUserInfoStatusID);
            BindUserInfo((int)id);
            BindUserInfo2();

            return View(viewMatchingGiftViewModel);

        }

        // POST: ViewMatchingGift/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, string buttonForm, ViewMatchingGiftViewModel viewMatchingGiftViewModel)
        {
            try
            {

                if (!id.HasValue)
                {
                    return RedirectToAction("BadRequest", "Error", new { area = "" });
                }

                if (viewMatchingGiftViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                int userInfoCompanyID;
                bool successUserInfoCompanyID = int.TryParse(viewMatchingGiftViewModel.UserInfoCompanyIDString, out userInfoCompanyID);
                if (!successUserInfoCompanyID)
                {
                    userInfoCompanyID = 0;
                }
                viewMatchingGiftViewModel.MatchingGiftUserInfoCompanyID = userInfoCompanyID;

                int donorEmployeeID;
                bool successDonorEmployeeID = int.TryParse(viewMatchingGiftViewModel.DonorEmployeeIDString, out donorEmployeeID);
                if (!successDonorEmployeeID)
                {
                    donorEmployeeID = 0;
                }
                viewMatchingGiftViewModel.DonorEmployeeID = donorEmployeeID;

                int donorTypeGiftID;
                bool successDonorTypeGiftID = int.TryParse(viewMatchingGiftViewModel.DonorTypeGiftIDString, out donorTypeGiftID);
                if (!successDonorTypeGiftID)
                {
                    donorTypeGiftID = 0;
                }
                viewMatchingGiftViewModel.DonorTypeGiftID = donorTypeGiftID;

                int donorOrganizationID;
                bool successDonorOrganizationID = int.TryParse(viewMatchingGiftViewModel.DonorOrganizationIDString, out donorOrganizationID);
                if (!successDonorOrganizationID)
                {
                    donorOrganizationID = 0;
                }
                viewMatchingGiftViewModel.DonorOrganizationID = donorOrganizationID;

                int recipientsOrganizationID;
                bool successRecipientsOrganizationID = int.TryParse(viewMatchingGiftViewModel.RecipientsOrganizationIDString, out recipientsOrganizationID);
                if (!successRecipientsOrganizationID)
                {
                    recipientsOrganizationID = 0;
                }
                viewMatchingGiftViewModel.RecipientsOrganizationID = recipientsOrganizationID;

                int recipientsIRSCodeID;
                bool successRecipientsIRSCodeID = int.TryParse(viewMatchingGiftViewModel.RecipientsIRSCodeIDString, out recipientsIRSCodeID);
                if (!successRecipientsIRSCodeID)
                {
                    recipientsIRSCodeID = 0;
                }
                viewMatchingGiftViewModel.RecipientsIRSCodeID = recipientsIRSCodeID;


                if (ModelState.IsValid)
                {

                    if (buttonForm == "E" || buttonForm == "S")
                    {

                        ViewMatchingGift viewMatchingGift = new ViewMatchingGift()
                        {
                            MatchingGiftID = viewMatchingGiftViewModel.MatchingGiftID,
                            MatchingGiftUserInfoStatusID = viewMatchingGiftViewModel.MatchingGiftUserInfoStatusID,
                            MatchingGiftUserInfoCompanyID = viewMatchingGiftViewModel.MatchingGiftUserInfoCompanyID,
                            DonorEmployeeID = viewMatchingGiftViewModel.DonorEmployeeID,
                            DonorDateGift = viewMatchingGiftViewModel.DonorDateGift,
                            DonorAmountGift = viewMatchingGiftViewModel.DonorAmountGift,
                            DonorAmountMatched = viewMatchingGiftViewModel.DonorAmountMatched,
                            DonorTypeGiftID = viewMatchingGiftViewModel.DonorTypeGiftID,
                            DonorOrganizationID = viewMatchingGiftViewModel.DonorOrganizationID,
                            DonorRestrictionPurpose = viewMatchingGiftViewModel.DonorRestrictionPurpose,
                            DonorStock = viewMatchingGiftViewModel.DonorStock,
                            DonorFamilyRelationshipYesNo = viewMatchingGiftViewModel.DonorFamilyRelationshipYesNo,
                            DonorFamilyRelationship = viewMatchingGiftViewModel.DonorFamilyRelationship,
                            RecipientsOrganizationID = viewMatchingGiftViewModel.RecipientsOrganizationID,
                            RecipientsIRSCodeID = viewMatchingGiftViewModel.RecipientsIRSCodeID,
                            RecipientsDateGift = viewMatchingGiftViewModel.RecipientsDateGift,
                            RecipientsAmountGift = viewMatchingGiftViewModel.RecipientsAmountGift,
                            RecipientsAmountTaxDeductible = viewMatchingGiftViewModel.RecipientsAmountTaxDeductible,
                            RecipientsCopyDonorReceiptYesNo = viewMatchingGiftViewModel.RecipientsCopyDonorReceiptYesNo,
                            RecipientsFamilyRelationshipYesNo = viewMatchingGiftViewModel.RecipientsFamilyRelationshipYesNo,
                            MatchingGiftActiveYesNo = viewMatchingGiftViewModel.MatchingGiftActiveYesNo,
                        };

                        if (buttonForm == "E")
                        {

                            if (bl.UpdateViewMatchingGift(viewMatchingGift))
                            {
                                if (viewMatchingGift.ErrID != 0)
                                {
                                    DisplayAlert(viewMatchingGift.ErrText);
                                }
                                else
                                {
                                    return RedirectToAction("Edit", "TelerikMvc2ViewMatchingGift", new { id = viewMatchingGift.MatchingGiftID, area = "Admin" });
                                }
                            }
                            else
                            {
                                DisplayAlert(MsgText(viewMatchingGift));
                            }
                        }
                        else if (buttonForm == "S")
                        {
                            viewMatchingGift.MatchingGiftUserInfoStatusID = (int)EnumUserInfoStatus.Signed;
                            if (bl.SignedUnsignedUpdateViewMatchingGift(viewMatchingGift))
                            {
                                if (viewMatchingGift.ErrID != 0)
                                {
                                    DisplayAlert(viewMatchingGift.ErrText);
                                }
                                else
                                {
                                    MailMessage(viewMatchingGift);
                                    return RedirectToAction("Edit", "TelerikMvc2ViewMatchingGift", new { id = viewMatchingGift.MatchingGiftID, area = "Admin" });
                                }

                            }
                            else
                            {
                                DisplayAlert(MsgText(viewMatchingGift));
                            }
                        }
                    }

                }
                else if (buttonForm == "U")
                {

                    ViewMatchingGift viewMatchingGift = bl.GetViewMatchingGiftById((int)id);

                    viewMatchingGift.MatchingGiftUserInfoStatusID = (int)EnumUserInfoStatus.Unsigned;

                    if (bl.SignedUnsignedUpdateViewMatchingGift(viewMatchingGift))
                    {
                        if (viewMatchingGift.ErrID != 0)
                        {
                            DisplayAlert(viewMatchingGift.ErrText);
                        }
                        else
                        {
                            MailMessage(viewMatchingGift);
                            return RedirectToAction("Edit", "TelerikMvc2ViewMatchingGift", new { id = viewMatchingGift.MatchingGiftID, area = "Admin" });
                        }
                    }
                    else
                    {
                        DisplayAlert(MsgText(viewMatchingGift));
                    }

                }

                ButtonEditApprovedYesNo((int)id, viewMatchingGiftViewModel.MatchingGiftUserInfoStatusID);
                BindUserInfo((int)id);
                BindUserInfo2();

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return View(viewMatchingGiftViewModel);
        }

        public ActionResult UserInfoStatusACRR(int? id)
        {

            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            IList<ListItem> approveCompeteRejectRevokeLists = new List<ListItem>();
            foreach (int us in Enum.GetValues(typeof(EnumUserInfoStatusACRR)))
            {
                ListItem item = new ListItem(Enum.GetName(typeof(EnumUserInfoStatusACRR), us), us.ToString());
                approveCompeteRejectRevokeLists.Add(item);
            }
            ViewData["approveCompeteRejectRevokeLists"] = approveCompeteRejectRevokeLists;

            UserInfoStatusACRRViewModel model = new UserInfoStatusACRRViewModel();
            model.UserInfoStatusACRRID = (int)id;
            return PartialView(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit_ApproveCompeteRejectRevoke(UserInfoStatusACRRViewModel model)
        {
            try
            {

                if (model == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                ViewMatchingGift viewMatchingGift = bl.GetViewMatchingGiftById(model.UserInfoStatusACRRID);

                if (viewMatchingGift == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }


                viewMatchingGift.MatchingGiftUserInfoStatusID = (int)model.UserInfoStatusACRREnum;

                if (bl.ApproveCompeteRejectRevokeViewMatchingGift(viewMatchingGift, model.NoteMessage))
                {
                    if (viewMatchingGift.ErrID != 0)
                    {
                        DisplayAlert(viewMatchingGift.ErrText);
                    }
                    else
                    {
                        MailMessage(viewMatchingGift);
                        return RedirectToAction("Edit", "TelerikMvc2ViewMatchingGift", new { id = model.UserInfoStatusACRRID, area = "Admin" });
                    }
                }
                else
                {
                    DisplayAlert(MsgText(viewMatchingGift));
                }

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return null;
        }


        // POST: ViewMatchingGift/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            string msg = string.Empty;

            try
            {
                if (id != 0)
                {
                    ViewMatchingGift viewMatchingGift = bl.GetViewMatchingGiftById(id);
                    if (viewMatchingGift != null)
                    {

                        if (bl.DeleteViewMatchingGift(id, viewMatchingGift))
                        {
                            if (viewMatchingGift.ErrID != 0)
                            {
                                msg = viewMatchingGift.ErrText;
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
                        msg = "ViewMatchingGift is null.";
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

        public string MsgText(ViewMatchingGift viewMatchingGift)
        {
            string msg = string.Empty;

            if (viewMatchingGift != null)
            {

                Dictionary<string, string>
                isVal = bl.ViewMatchingGiftIsValid(viewMatchingGift);


                foreach (var kvp in isVal)
                    msg += "*\t" + kvp.Value + "\n";

            }
            else
            {
                msg = "ViewMatchingGift cannot be null.";
            }

            return msg;
        }

        public void MailMessage(ViewMatchingGift viewMatchingGift)
        {
            if (viewMatchingGift != null)
            {
                MailMessageObject mail = new MailMessageObject();
                mail.MailMessage(viewMatchingGift.MatchingGiftID, viewMatchingGift.MatchingGiftUserInfoCompanyID, viewMatchingGift.NoteMessage);
            }
            else
            {
                DisplayAlert("ViewMatchingGift cannot be null.");
            }

        }
    }

}
