
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using System.IO;
using System.Web;
using System.Xml.Serialization;
using System.Linq;
using MvcUniversalLeafFoundation.Models;
using MvcUniversalLeafFoundation.Models.Interface;

namespace MvcUniversalLeafFoundation.Repository
{


    public partial class AdminViewMatchingGiftXmlRepository : SerializeDeserializeXmlRepository, IViewMatchingGiftRepository, IViewMatchingGiftXmlRepository
    {

        #region AdminViewMatchingGiftXmlRepository

        private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
        private string xmlMatchingGift;
        private string xmlMatchingGiftApprove;
        private string xmlMatchingGiftLog;
        private string xmlUserInfoCompany;
        private string xmlUserInfoUserInfoCompanyXref;
        private string xmlUserInfoStatus;
        private string xmlIRSCode;
        private string xmlRecipientsOrganization;
        private string xmlTypeGift;
        private string xmlEmployee;

        public AdminViewMatchingGiftXmlRepository()
        {
            string xmlFolder = urlMapPath + "\\Xml";

            if (!Directory.Exists(xmlFolder))
                Directory.CreateDirectory(xmlFolder);

            xmlMatchingGift = xmlFolder + "\\MatchingGiftXml.xml";
            if (!File.Exists(xmlMatchingGift))
            {
                File.WriteAllText(xmlMatchingGift, "<?xml version=\"1.0\" encoding=\"utf-8\"?><MatchingGiftXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><ViewMatchingGiftLists></ViewMatchingGiftLists></MatchingGiftXml>");
            }

            xmlMatchingGiftApprove = xmlFolder + "\\MatchingGiftApproveXml.xml";
            if (!File.Exists(xmlMatchingGiftApprove))
            {
                File.WriteAllText(xmlMatchingGiftApprove, "<?xml version=\"1.0\" encoding=\"utf-8\"?><MatchingGiftApproveXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><MatchingGiftApproveLists></MatchingGiftApproveLists></MatchingGiftApproveXml>");
            }

            xmlMatchingGiftLog = xmlFolder + "\\MatchingGiftLogXml.xml";
            if (!File.Exists(xmlMatchingGiftLog))
            {
                File.WriteAllText(xmlMatchingGiftLog, "<?xml version=\"1.0\" encoding=\"utf-8\"?><MatchingGiftLogXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><MatchingGiftLogLists></MatchingGiftLogLists></MatchingGiftLogXml>");
            }

            xmlUserInfoCompany = xmlFolder + "\\UserInfoCompanyXml.xml";
            if (!System.IO.File.Exists(xmlUserInfoCompany))
            {
                System.IO.File.WriteAllText(xmlUserInfoCompany, "<?xml version=\"1.0\" encoding=\"utf-8\"?><UserInfoCompanyXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><UserInfoCompanyLists></UserInfoCompanyLists></UserInfoCompanyXml>");
            }

            xmlUserInfoUserInfoCompanyXref = xmlFolder + "\\UserInfoUserInfoCompanyXrefXml.xml";
            if (!System.IO.File.Exists(xmlUserInfoUserInfoCompanyXref))
            {
                System.IO.File.WriteAllText(xmlUserInfoUserInfoCompanyXref, "<?xml version=\"1.0\" encoding=\"utf-8\"?><UserInfoUserInfoCompanyXrefXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><UserInfoUserInfoCompanyXrefLists></UserInfoUserInfoCompanyXrefLists></UserInfoUserInfoCompanyXrefXml>");
            }

            xmlUserInfoStatus = xmlFolder + "\\UserInfoStatusXml.xml";
            if (!System.IO.File.Exists(xmlUserInfoStatus))
            {
                System.IO.File.WriteAllText(xmlUserInfoStatus, "<?xml version=\"1.0\" encoding=\"utf-8\"?><UserInfoStatusXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><UserInfoStatusLists></UserInfoStatusLists></UserInfoStatusXml>");
            }

            xmlIRSCode = xmlFolder + "\\IRSCodeXml.xml";
            if (!File.Exists(xmlIRSCode))
            {
                File.WriteAllText(xmlIRSCode, "<?xml version=\"1.0\" encoding=\"utf-8\"?><IRSCodeXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><IRSCodeLists></IRSCodeLists></IRSCodeXml>");
            }

            xmlRecipientsOrganization = xmlFolder + "\\RecipientsOrganizationXml.xml";
            if (!File.Exists(xmlRecipientsOrganization))
            {
                File.WriteAllText(xmlRecipientsOrganization, "<?xml version=\"1.0\" encoding=\"utf-8\"?><RecipientsOrganizationXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><RecipientsOrganizationLists></RecipientsOrganizationLists></RecipientsOrganizationXml>");
            }

            xmlTypeGift = xmlFolder + "\\TypeGiftXml.xml";
            if (!File.Exists(xmlTypeGift))
            {
                File.WriteAllText(xmlTypeGift, "<?xml version=\"1.0\" encoding=\"utf-8\"?><TypeGiftXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><TypeGiftLists></TypeGiftLists></TypeGiftXml>");
            }

            xmlEmployee = xmlFolder + "\\EmployeeXml.xml";
            if (!File.Exists(xmlEmployee))
            {
                File.WriteAllText(xmlEmployee, "<?xml version=\"1.0\" encoding=\"utf-8\"?><EmployeeXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><EmployeeLists></EmployeeLists></EmployeeXml>");
            }


        }

        public IEnumerable<ViewMatchingGift> GetViewMatchingGifts(int userInfoID)
        {
            List<ViewMatchingGift> viewMatchingGiftLists = new List<ViewMatchingGift>();
            try
            {
                if (userInfoID != 0)
                {

                    List<UserInfoCompany> userInfoCompanyLists = new List<UserInfoCompany>();
                    UserInfoCompanyXml userInfoCompanyXml = XmlDeserialize<UserInfoCompanyXml>(xmlUserInfoCompany);
                    userInfoCompanyLists = userInfoCompanyXml.UserInfoCompanyLists.ToList();

                    List<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = new List<UserInfoUserInfoCompanyXref>();
                    UserInfoUserInfoCompanyXrefXml userInfoUserInfoCompanyXrefXml = XmlDeserialize<UserInfoUserInfoCompanyXrefXml>(xmlUserInfoUserInfoCompanyXref);
                    userInfoUserInfoCompanyXrefLists = userInfoUserInfoCompanyXrefXml.UserInfoUserInfoCompanyXrefLists.ToList();

                    List<UserInfoStatus> userInfoStatusLists = new List<UserInfoStatus>();
                    UserInfoStatusXml userInfoStatusXml = XmlDeserialize<UserInfoStatusXml>(xmlUserInfoStatus);
                    userInfoStatusLists = userInfoStatusXml.UserInfoStatusLists.ToList();

                    List<MatchingGift> vMatchingGiftLists = new List<MatchingGift>();
                    MatchingGiftXml matchinggiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);
                    vMatchingGiftLists = matchinggiftXml.MatchingGiftLists.ToList();

                    List<IRSCode> iRSCodeLists = new List<IRSCode>();
                    IRSCodeXml iRSCodeXml = XmlDeserialize<IRSCodeXml>(xmlIRSCode);
                    iRSCodeLists = iRSCodeXml.IRSCodeLists;

                    List<RecipientsOrganization> recipientsOrganizationLists = new List<RecipientsOrganization>();
                    RecipientsOrganizationXml recipientsOrganizationXml = XmlDeserialize<RecipientsOrganizationXml>(xmlRecipientsOrganization);
                    recipientsOrganizationLists = recipientsOrganizationXml.RecipientsOrganizationLists;

                    List<TypeGift> typeGiftLists = new List<TypeGift>();
                    TypeGiftXml typeGiftXml = XmlDeserialize<TypeGiftXml>(xmlTypeGift);
                    typeGiftLists = typeGiftXml.TypeGiftLists;

                    List<UserInfoCompany> donorOrganizationLists = new List<UserInfoCompany>();
                    donorOrganizationLists = userInfoCompanyXml.UserInfoCompanyLists.ToList();

                    List<Employee> employeeLists = new List<Employee>();
                    EmployeeXml employeeXml = XmlDeserialize<EmployeeXml>(xmlEmployee);
                    employeeLists = employeeXml.EmployeeLists;


                    var vViewMatchingGiftLists =
                    (from VMatchingGift in vMatchingGiftLists
                     join UUC in userInfoUserInfoCompanyXrefLists on VMatchingGift.MatchingGiftUserInfoCompanyID equals UUC.UserInfoCompanyID
                     join UC in userInfoCompanyLists on UUC.UserInfoCompanyID equals UC.UserInfoCompanyID
                     join US in userInfoStatusLists on VMatchingGift.MatchingGiftUserInfoStatusID equals US.UserInfoStatusID
                     join IC in iRSCodeLists on VMatchingGift.RecipientsIRSCodeID equals IC.IRSCodeID
                     join RO in recipientsOrganizationLists on VMatchingGift.RecipientsOrganizationID equals RO.RecipientsOrganizationId
                     join TG in typeGiftLists on VMatchingGift.DonorTypeGiftID equals TG.TypeGiftID
                     join DO in donorOrganizationLists on VMatchingGift.DonorOrganizationID equals DO.UserInfoCompanyID
                     join E in employeeLists on VMatchingGift.DonorEmployeeID equals E.EmployeeID
                     where UUC.UserInfoID == userInfoID
                     orderby VMatchingGift.MatchingGiftID
                     select new ViewMatchingGift()
                     {
                         MatchingGiftID = VMatchingGift.MatchingGiftID,
                         MatchingGiftUserInfoStatusID = VMatchingGift.MatchingGiftUserInfoStatusID,
                         MatchingGiftUserInfoCompanyID = VMatchingGift.MatchingGiftUserInfoCompanyID,
                         DonorEmployeeID = VMatchingGift.DonorEmployeeID,
                         DonorDateGift = VMatchingGift.DonorDateGift,
                         DonorAmountGift = VMatchingGift.DonorAmountGift,
                         DonorAmountMatched = VMatchingGift.DonorAmountMatched,
                         DonorTypeGiftID = VMatchingGift.DonorTypeGiftID,
                         DonorOrganizationID = VMatchingGift.DonorOrganizationID,
                         DonorRestrictionPurpose = VMatchingGift.DonorRestrictionPurpose,
                         DonorStock = VMatchingGift.DonorStock,
                         DonorFamilyRelationshipYesNo = VMatchingGift.DonorFamilyRelationshipYesNo,
                         DonorFamilyRelationship = VMatchingGift.DonorFamilyRelationship,
                         RecipientsOrganizationID = VMatchingGift.RecipientsOrganizationID,
                         RecipientsIRSCodeID = VMatchingGift.RecipientsIRSCodeID,
                         RecipientsDateGift = VMatchingGift.RecipientsDateGift,
                         RecipientsAmountGift = VMatchingGift.RecipientsAmountGift,
                         RecipientsAmountTaxDeductible = VMatchingGift.RecipientsAmountTaxDeductible,
                         RecipientsCopyDonorReceiptYesNo = VMatchingGift.RecipientsCopyDonorReceiptYesNo,
                         RecipientsFamilyRelationshipYesNo = VMatchingGift.RecipientsFamilyRelationshipYesNo,
                         MatchingGiftActiveYesNo = VMatchingGift.MatchingGiftActiveYesNo,
                         IRSCodeName = IC.IRSCodeName,
                         TypeGiftName = TG.TypeGiftName,
                         RecipientsOrganizationName = RO.RecipientsOrganizationName,
                         DonorOrganizationName = DO.UserInfoCompanyName,
                         EmployeeFullName = E.EmployeeFullName,

                         UserInfoStatusName = US.UserInfoStatusName,
                         UserInfoCompanyName = UC.UserInfoCompanyName
                     });

                    viewMatchingGiftLists = vViewMatchingGiftLists.ToList();

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewMatchingGiftLists;
        }

        public IEnumerable<MatchingGiftApprove> GetViewMatchingGiftApprovesById(int matchingGiftID)
        {

            List<MatchingGiftApprove> matchinggiftApproveLists = new List<MatchingGiftApprove>();

            try
            {
                if (matchingGiftID != 0)
                {

                    MatchingGiftApproveXml matchinggiftApproveXml = XmlDeserialize<MatchingGiftApproveXml>(xmlMatchingGiftApprove);
                    matchinggiftApproveLists = matchinggiftApproveXml.MatchingGiftApproveLists.Where(a => a.MatchingGiftID == matchingGiftID).ToList();
                    matchinggiftApproveLists.Sort((u1, u2) => u1.MatchingGiftApproveID.CompareTo(u2.MatchingGiftApproveID));

                    int x = 0;
                    foreach (var matchinggiftApprove in matchinggiftApproveLists)
                    {
                        matchinggiftApprove.MatchingGiftApproveID = ++x;
                    }

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return matchinggiftApproveLists;

        }

        public IEnumerable<MatchingGiftLog> GetViewMatchingGiftLogsById(int matchingGiftID)
        {

            List<MatchingGiftLog> matchinggiftLogLists = new List<MatchingGiftLog>();

            try
            {
                if (matchingGiftID != 0)
                {


                    MatchingGiftLogXml matchinggiftLogXml = XmlDeserialize<MatchingGiftLogXml>(xmlMatchingGiftLog);
                    matchinggiftLogLists = matchinggiftLogXml.MatchingGiftLogLists.Where(a => a.MatchingGiftID == matchingGiftID).ToList();
                    matchinggiftLogLists.Sort((u1, u2) => u1.MatchingGiftLogID.CompareTo(u2.MatchingGiftLogID));

                    int y = 0;
                    foreach (var matchinggiftLog in matchinggiftLogLists)
                    {
                        matchinggiftLog.MatchingGiftLogID = ++y;
                    }

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return matchinggiftLogLists;

        }

        public IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID)
        {
            IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefList = new List<UserInfoUserInfoCompanyXref>();

            if (userInfoID != 0)
            {
                LoadUserInfoXmlStringRepository loadUserInfoXmlStringRepository = new LoadUserInfoXmlStringRepository();
                userInfoUserInfoCompanyXrefList = loadUserInfoXmlStringRepository.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
            }

            return userInfoUserInfoCompanyXrefList;

        }


        public ViewMatchingGift GetViewMatchingGiftById(int matchingGiftID)
        {
            ViewMatchingGift viewMatchingGift = new ViewMatchingGift();

            try
            {
                if (matchingGiftID != 0)
                {

                    List<UserInfoCompany> userInfoCompanyLists = new List<UserInfoCompany>();
                    UserInfoCompanyXml userInfoCompanyXml = XmlDeserialize<UserInfoCompanyXml>(xmlUserInfoCompany);
                    userInfoCompanyLists = userInfoCompanyXml.UserInfoCompanyLists.ToList();

                    List<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = new List<UserInfoUserInfoCompanyXref>();
                    UserInfoUserInfoCompanyXrefXml userInfoUserInfoCompanyXrefXml = XmlDeserialize<UserInfoUserInfoCompanyXrefXml>(xmlUserInfoUserInfoCompanyXref);
                    userInfoUserInfoCompanyXrefLists = userInfoUserInfoCompanyXrefXml.UserInfoUserInfoCompanyXrefLists.ToList();

                    List<UserInfoStatus> userInfoStatusLists = new List<UserInfoStatus>();
                    UserInfoStatusXml userInfoStatusXml = XmlDeserialize<UserInfoStatusXml>(xmlUserInfoStatus);
                    userInfoStatusLists = userInfoStatusXml.UserInfoStatusLists.ToList();

                    List<MatchingGift> vMatchingGiftLists = new List<MatchingGift>();
                    MatchingGiftXml matchinggiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);
                    vMatchingGiftLists = matchinggiftXml.MatchingGiftLists.ToList();

                    List<IRSCode> iRSCodeLists = new List<IRSCode>();
                    IRSCodeXml iRSCodeXml = XmlDeserialize<IRSCodeXml>(xmlIRSCode);
                    iRSCodeLists = iRSCodeXml.IRSCodeLists;

                    List<RecipientsOrganization> recipientsOrganizationLists = new List<RecipientsOrganization>();
                    RecipientsOrganizationXml recipientsOrganizationXml = XmlDeserialize<RecipientsOrganizationXml>(xmlRecipientsOrganization);
                    recipientsOrganizationLists = recipientsOrganizationXml.RecipientsOrganizationLists;

                    List<TypeGift> typeGiftLists = new List<TypeGift>();
                    TypeGiftXml typeGiftXml = XmlDeserialize<TypeGiftXml>(xmlTypeGift);
                    typeGiftLists = typeGiftXml.TypeGiftLists;

                    List<UserInfoCompany> donorOrganizationLists = new List<UserInfoCompany>();
                    donorOrganizationLists = userInfoCompanyXml.UserInfoCompanyLists.ToList();

                    List<Employee> employeeLists = new List<Employee>();
                    EmployeeXml employeeXml = XmlDeserialize<EmployeeXml>(xmlEmployee);
                    employeeLists = employeeXml.EmployeeLists;



                    var vViewMatchingGiftLists =
                    (from VMatchingGift in vMatchingGiftLists
                     join UUC in userInfoUserInfoCompanyXrefLists on VMatchingGift.MatchingGiftUserInfoCompanyID equals UUC.UserInfoCompanyID
                     join UC in userInfoCompanyLists on UUC.UserInfoCompanyID equals UC.UserInfoCompanyID
                     join US in userInfoStatusLists on VMatchingGift.MatchingGiftUserInfoStatusID equals US.UserInfoStatusID
                     join IC in iRSCodeLists on VMatchingGift.RecipientsIRSCodeID equals IC.IRSCodeID
                     join RO in recipientsOrganizationLists on VMatchingGift.RecipientsOrganizationID equals RO.RecipientsOrganizationId
                     join TG in typeGiftLists on VMatchingGift.DonorTypeGiftID equals TG.TypeGiftID
                     join DO in donorOrganizationLists on VMatchingGift.DonorOrganizationID equals DO.UserInfoCompanyID
                     join E in employeeLists on VMatchingGift.DonorEmployeeID equals E.EmployeeID
                     where VMatchingGift.MatchingGiftID == matchingGiftID
                     select new ViewMatchingGift()
                     {
                         MatchingGiftID = VMatchingGift.MatchingGiftID,
                         MatchingGiftUserInfoStatusID = VMatchingGift.MatchingGiftUserInfoStatusID,
                         MatchingGiftUserInfoCompanyID = VMatchingGift.MatchingGiftUserInfoCompanyID,
                         DonorEmployeeID = VMatchingGift.DonorEmployeeID,
                         DonorDateGift = VMatchingGift.DonorDateGift,
                         DonorAmountGift = VMatchingGift.DonorAmountGift,
                         DonorAmountMatched = VMatchingGift.DonorAmountMatched,
                         DonorTypeGiftID = VMatchingGift.DonorTypeGiftID,
                         DonorOrganizationID = VMatchingGift.DonorOrganizationID,
                         DonorRestrictionPurpose = VMatchingGift.DonorRestrictionPurpose,
                         DonorStock = VMatchingGift.DonorStock,
                         DonorFamilyRelationshipYesNo = VMatchingGift.DonorFamilyRelationshipYesNo,
                         DonorFamilyRelationship = VMatchingGift.DonorFamilyRelationship,
                         RecipientsOrganizationID = VMatchingGift.RecipientsOrganizationID,
                         RecipientsIRSCodeID = VMatchingGift.RecipientsIRSCodeID,
                         RecipientsDateGift = VMatchingGift.RecipientsDateGift,
                         RecipientsAmountGift = VMatchingGift.RecipientsAmountGift,
                         RecipientsAmountTaxDeductible = VMatchingGift.RecipientsAmountTaxDeductible,
                         RecipientsCopyDonorReceiptYesNo = VMatchingGift.RecipientsCopyDonorReceiptYesNo,
                         RecipientsFamilyRelationshipYesNo = VMatchingGift.RecipientsFamilyRelationshipYesNo,
                         MatchingGiftActiveYesNo = VMatchingGift.MatchingGiftActiveYesNo,
                         IRSCodeName = IC.IRSCodeName,
                         TypeGiftName = TG.TypeGiftName,
                         RecipientsOrganizationName = RO.RecipientsOrganizationName,
                         DonorOrganizationName = DO.UserInfoCompanyName,
                         EmployeeFullName = E.EmployeeFullName,

                         UserInfoStatusName = US.UserInfoStatusName,
                         UserInfoCompanyName = UC.UserInfoCompanyName
                     });

                    viewMatchingGift = vViewMatchingGiftLists.FirstOrDefault();

                }
                else
                {
                    viewMatchingGift.ErrID = 1;
                    viewMatchingGift.ErrText = "matchingGiftID cannot be zero.";
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewMatchingGift);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewMatchingGift;
        }

        public ViewMatchingGift InsertViewMatchingGift(ViewMatchingGift viewMatchingGift)
        {

            try
            {
                if (viewMatchingGift != null)
                {
                    if (viewMatchingGift.MatchingGiftID != 0)
                    {

                        MatchingGiftXml matchinggiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);

                        if (matchinggiftXml.MatchingGiftLists == null)
                        {
                            matchinggiftXml.MatchingGiftLists = new List<MatchingGift>();
                        }
                        matchinggiftXml.MatchingGiftLists.Sort((u1, u2) => u1.MatchingGiftID.CompareTo(u2.MatchingGiftID));

                        viewMatchingGift.MatchingGiftID = matchinggiftXml.MatchingGiftLists.Count == 0 ? 1 : matchinggiftXml.MatchingGiftLists.Max(x => x.MatchingGiftID) + 1;

                        MatchingGift matchinggift = new MatchingGift()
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

                        };

                        matchinggiftXml.MatchingGiftLists.Add(matchinggift);
                        XmlSerialize(matchinggiftXml, xmlMatchingGift);

                        InsertViewMatchingGiftLogXml(viewMatchingGift.MatchingGiftID, "Created");

                    }
                    else
                    {
                        viewMatchingGift.ErrID = 1;
                        viewMatchingGift.ErrText = "MatchingGiftID cannot be zero.";
                    }

                }
                else
                {
                    viewMatchingGift = new ViewMatchingGift()
                    {
                        ErrID = 1,
                        ErrText = "ViewMatchingGift cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewMatchingGift);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewMatchingGift;
        }

        public ViewMatchingGift UpdateViewMatchingGift(ViewMatchingGift viewMatchingGift)
        {

            try
            {
                if (viewMatchingGift != null)
                {

                    if (viewMatchingGift.MatchingGiftID != 0)
                    {

                        MatchingGiftXml matchinggiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);

                        if (matchinggiftXml.MatchingGiftLists == null)
                        {
                            matchinggiftXml.MatchingGiftLists = new List<MatchingGift>();
                        }

                        foreach (var matchinggift in matchinggiftXml.MatchingGiftLists)
                        {
                            if (matchinggift.MatchingGiftID == viewMatchingGift.MatchingGiftID)
                            {
                                matchinggift.MatchingGiftUserInfoStatusID = viewMatchingGift.MatchingGiftUserInfoStatusID;
                                matchinggift.MatchingGiftUserInfoCompanyID = viewMatchingGift.MatchingGiftUserInfoCompanyID;
                                matchinggift.DonorEmployeeID = viewMatchingGift.DonorEmployeeID;
                                matchinggift.DonorDateGift = viewMatchingGift.DonorDateGift;
                                matchinggift.DonorAmountGift = viewMatchingGift.DonorAmountGift;
                                matchinggift.DonorAmountMatched = viewMatchingGift.DonorAmountMatched;
                                matchinggift.DonorTypeGiftID = viewMatchingGift.DonorTypeGiftID;
                                matchinggift.DonorOrganizationID = viewMatchingGift.DonorOrganizationID;
                                matchinggift.DonorRestrictionPurpose = viewMatchingGift.DonorRestrictionPurpose;
                                matchinggift.DonorStock = viewMatchingGift.DonorStock;
                                matchinggift.DonorFamilyRelationshipYesNo = viewMatchingGift.DonorFamilyRelationshipYesNo;
                                matchinggift.DonorFamilyRelationship = viewMatchingGift.DonorFamilyRelationship;
                                matchinggift.RecipientsOrganizationID = viewMatchingGift.RecipientsOrganizationID;
                                matchinggift.RecipientsIRSCodeID = viewMatchingGift.RecipientsIRSCodeID;
                                matchinggift.RecipientsDateGift = viewMatchingGift.RecipientsDateGift;
                                matchinggift.RecipientsAmountGift = viewMatchingGift.RecipientsAmountGift;
                                matchinggift.RecipientsAmountTaxDeductible = viewMatchingGift.RecipientsAmountTaxDeductible;
                                matchinggift.RecipientsCopyDonorReceiptYesNo = viewMatchingGift.RecipientsCopyDonorReceiptYesNo;
                                matchinggift.RecipientsFamilyRelationshipYesNo = viewMatchingGift.RecipientsFamilyRelationshipYesNo;
                                matchinggift.MatchingGiftActiveYesNo = viewMatchingGift.MatchingGiftActiveYesNo;

                                matchinggift.UpdateUserName = viewMatchingGift.UpdateUserName;
                                matchinggift.UpdateFullName = viewMatchingGift.UpdateFullName;
                                matchinggift.UpdateDate = viewMatchingGift.UpdateDate;

                                XmlSerialize(matchinggiftXml, xmlMatchingGift);
                                InsertViewMatchingGiftLogXml(viewMatchingGift.MatchingGiftID, Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Created));
                                break;
                            }
                        }
                    }
                    else
                    {
                        viewMatchingGift.ErrID = 1;
                        viewMatchingGift.ErrText = "MatchingGiftID cannot be zero.";
                    }

                }
                else
                {
                    viewMatchingGift = new ViewMatchingGift()
                    {
                        ErrID = 1,
                        ErrText = "ViewMatchingGift cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewMatchingGift);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewMatchingGift;
        }

        public ViewMatchingGift SignedUnsignedUpdateViewMatchingGift(ViewMatchingGift viewMatchingGift)
        {

            try
            {
                if (viewMatchingGift != null)
                {
                    if (viewMatchingGift.MatchingGiftID != 0)
                    {

                        MatchingGiftXml matchinggiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);

                        if (matchinggiftXml.MatchingGiftLists == null)
                        {
                            matchinggiftXml.MatchingGiftLists = new List<MatchingGift>();
                        }

                        foreach (var matchinggift in matchinggiftXml.MatchingGiftLists)
                        {
                            if (matchinggift.MatchingGiftID == viewMatchingGift.MatchingGiftID)
                            {

                                string noteMessage = Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Signed);

                                noteMessage = viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Unsigned ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Unsigned) : noteMessage;

                                if (viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Unsigned)
                                {
                                    viewMatchingGift.MatchingGiftUserInfoStatusID = (int)EnumUserInfoStatus.Created;
                                }

                                matchinggift.MatchingGiftUserInfoStatusID = viewMatchingGift.MatchingGiftUserInfoStatusID;
                                matchinggift.MatchingGiftUserInfoCompanyID = viewMatchingGift.MatchingGiftUserInfoCompanyID;
                                matchinggift.DonorEmployeeID = viewMatchingGift.DonorEmployeeID;
                                matchinggift.DonorDateGift = viewMatchingGift.DonorDateGift;
                                matchinggift.DonorAmountGift = viewMatchingGift.DonorAmountGift;
                                matchinggift.DonorAmountMatched = viewMatchingGift.DonorAmountMatched;
                                matchinggift.DonorTypeGiftID = viewMatchingGift.DonorTypeGiftID;
                                matchinggift.DonorOrganizationID = viewMatchingGift.DonorOrganizationID;
                                matchinggift.DonorRestrictionPurpose = viewMatchingGift.DonorRestrictionPurpose;
                                matchinggift.DonorStock = viewMatchingGift.DonorStock;
                                matchinggift.DonorFamilyRelationshipYesNo = viewMatchingGift.DonorFamilyRelationshipYesNo;
                                matchinggift.DonorFamilyRelationship = viewMatchingGift.DonorFamilyRelationship;
                                matchinggift.RecipientsOrganizationID = viewMatchingGift.RecipientsOrganizationID;
                                matchinggift.RecipientsIRSCodeID = viewMatchingGift.RecipientsIRSCodeID;
                                matchinggift.RecipientsDateGift = viewMatchingGift.RecipientsDateGift;
                                matchinggift.RecipientsAmountGift = viewMatchingGift.RecipientsAmountGift;
                                matchinggift.RecipientsAmountTaxDeductible = viewMatchingGift.RecipientsAmountTaxDeductible;
                                matchinggift.RecipientsCopyDonorReceiptYesNo = viewMatchingGift.RecipientsCopyDonorReceiptYesNo;
                                matchinggift.RecipientsFamilyRelationshipYesNo = viewMatchingGift.RecipientsFamilyRelationshipYesNo;
                                matchinggift.MatchingGiftActiveYesNo = viewMatchingGift.MatchingGiftActiveYesNo;

                                matchinggift.UpdateUserName = viewMatchingGift.UpdateUserName;
                                matchinggift.UpdateFullName = viewMatchingGift.UpdateFullName;
                                matchinggift.UpdateDate = viewMatchingGift.UpdateDate;

                                XmlSerialize(matchinggiftXml, xmlMatchingGift);
                                InsertViewMatchingGiftLogXml(viewMatchingGift.MatchingGiftID, noteMessage);

                                viewMatchingGift.NoteMessage = noteMessage;
                                break;
                            }
                        }
                    }
                    else
                    {
                        viewMatchingGift.ErrID = 1;
                        viewMatchingGift.ErrText = "MatchingGiftID cannot be zero.";
                    }

                }
                else
                {
                    viewMatchingGift = new ViewMatchingGift()
                    {
                        ErrID = 1,
                        ErrText = "ViewMatchingGift cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewMatchingGift);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewMatchingGift;
        }

        public ViewMatchingGift ApproveCompeteRejectRevokeViewMatchingGift(ViewMatchingGift viewMatchingGift, string noteMessage)
        {

            try
            {
                if (viewMatchingGift != null)
                {
                    if (viewMatchingGift.MatchingGiftID != 0)
                    {

                        MatchingGiftXml matchinggiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);

                        if (matchinggiftXml.MatchingGiftLists == null)
                        {
                            matchinggiftXml.MatchingGiftLists = new List<MatchingGift>();
                        }

                        foreach (var matchinggift in matchinggiftXml.MatchingGiftLists)
                        {
                            if (matchinggift.MatchingGiftID == viewMatchingGift.MatchingGiftID)
                            {

                                if (viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Approved || viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Complete || viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Rejected || viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Revoked)
                                {
                                    string memoMessage = Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Approved);

                                    memoMessage = viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Rejected ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Rejected) : viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Complete ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Complete) : viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Revoked ? Enum.GetName(typeof(EnumUserInfoStatus), EnumUserInfoStatus.Revoked) : memoMessage;

                                    if (!string.IsNullOrWhiteSpace(noteMessage))
                                    {
                                        memoMessage = memoMessage + " - " + noteMessage;
                                    }

                                    if (viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Approved || viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Complete || viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Revoked)
                                    {
                                        matchinggift.MatchingGiftUserInfoStatusID = viewMatchingGift.MatchingGiftUserInfoStatusID;
                                        matchinggift.UpdateUserName = viewMatchingGift.UpdateUserName;
                                        matchinggift.UpdateFullName = viewMatchingGift.UpdateFullName;
                                        matchinggift.UpdateDate = viewMatchingGift.UpdateDate;
                                        XmlSerialize(matchinggiftXml, xmlMatchingGift);
                                        InsertViewMatchingGiftApprove(viewMatchingGift.MatchingGiftID);
                                    }
                                    else if (viewMatchingGift.MatchingGiftUserInfoStatusID == (int)EnumUserInfoStatus.Rejected)
                                    {
                                        matchinggift.MatchingGiftUserInfoStatusID = (int)EnumUserInfoStatus.Created;
                                        matchinggift.UpdateUserName = viewMatchingGift.UpdateUserName;
                                        matchinggift.UpdateFullName = viewMatchingGift.UpdateFullName;
                                        matchinggift.UpdateDate = viewMatchingGift.UpdateDate;
                                        XmlSerialize(matchinggiftXml, xmlMatchingGift);
                                        DeleteViewMatchingGiftApprove(viewMatchingGift.MatchingGiftID);
                                    }

                                    InsertViewMatchingGiftLogXml(viewMatchingGift.MatchingGiftID, memoMessage);
                                    viewMatchingGift.NoteMessage = memoMessage;
                                    break;
                                }

                            }
                        }

                    }
                    else
                    {
                        viewMatchingGift.ErrID = 1;
                        viewMatchingGift.ErrText = "MatchingGiftID cannot be zero.";
                    }

                }
                else
                {
                    viewMatchingGift = new ViewMatchingGift()
                    {
                        ErrID = 1,
                        ErrText = "ViewMatchingGift cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewMatchingGift);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewMatchingGift;

        }


        public ViewMatchingGift DeleteViewMatchingGift(int matchingGiftID, ViewMatchingGift viewMatchingGift)
        {

            try
            {
                if (viewMatchingGift != null)
                {
                    if (matchingGiftID != 0)
                    {

                        MatchingGiftApproveXml matchinggiftApproveXml = XmlDeserialize<MatchingGiftApproveXml>(xmlMatchingGiftApprove);
                        if (matchinggiftApproveXml.MatchingGiftApproveLists == null)
                        {
                            matchinggiftApproveXml.MatchingGiftApproveLists = new List<MatchingGiftApprove>();
                        }

                        MatchingGiftLogXml matchinggiftLogXml = XmlDeserialize<MatchingGiftLogXml>(xmlMatchingGiftLog);
                        if (matchinggiftLogXml.MatchingGiftLogLists == null)
                        {
                            matchinggiftLogXml.MatchingGiftLogLists = new List<MatchingGiftLog>();
                        }

                        MatchingGiftXml matchinggiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);

                        if (matchinggiftXml.MatchingGiftLists == null)
                        {
                            matchinggiftXml.MatchingGiftLists = new List<MatchingGift>();
                        }

                        matchinggiftApproveXml.MatchingGiftApproveLists.RemoveAll(x => x.MatchingGiftID == matchingGiftID);
                        XmlSerialize(matchinggiftApproveXml, xmlMatchingGiftApprove);

                        matchinggiftLogXml.MatchingGiftLogLists.RemoveAll(x => x.MatchingGiftID == matchingGiftID);
                        XmlSerialize(matchinggiftLogXml, xmlMatchingGiftLog);


                        matchinggiftXml.MatchingGiftLists.RemoveAll(x => x.MatchingGiftID == matchingGiftID);
                        XmlSerialize(matchinggiftXml, xmlMatchingGift);

                        viewMatchingGift.DeleteTrueFalse = true;

                    }
                    else
                    {
                        viewMatchingGift.ErrID = 1;
                        viewMatchingGift.ErrText = "matchingGiftID cannot be zero.";
                    }
                }
                else
                {
                    viewMatchingGift = new ViewMatchingGift()
                    {
                        ErrID = 1,
                        ErrText = "ViewMatchingGift cannot be null."
                    };
                }

            }
            catch (Exception exception)
            {
                XmlErrors(viewMatchingGift);
                Log4ExceptionConnDb.ExXml(exception);
            }

            return viewMatchingGift;
        }

        public MatchingGiftApprove InsertViewMatchingGiftApprove(int matchingGiftID)
        {

            MatchingGiftApprove matchinggiftApprove = new MatchingGiftApprove();

            try
            {
                if (matchingGiftID != 0)
                {

                    MatchingGiftApproveXml matchinggiftApproveXml = XmlDeserialize<MatchingGiftApproveXml>(xmlMatchingGiftApprove);

                    if (matchinggiftApproveXml.MatchingGiftApproveLists == null)
                    {
                        matchinggiftApproveXml.MatchingGiftApproveLists = new List<MatchingGiftApprove>();
                    }

                    matchinggiftApproveXml.MatchingGiftApproveLists.Sort((u1, u2) => u1.MatchingGiftID.CompareTo(u2.MatchingGiftID));

                    List<MatchingGiftApprove> matchinggiftApproveLists = matchinggiftApproveXml.MatchingGiftApproveLists.Where(a => a.UserInfoID == matchinggiftApprove._UserInfoID).ToList();
                    if (matchinggiftApproveLists.Count == 0)
                    {

                        matchinggiftApprove.MatchingGiftApproveID = matchinggiftApproveXml.MatchingGiftApproveLists.Count == 0 ? 1 : matchinggiftApproveXml.MatchingGiftApproveLists.Max(x => x.MatchingGiftApproveID) + 1;
                        matchinggiftApprove.MatchingGiftID = matchingGiftID;
                        matchinggiftApprove.UserInfoID = matchinggiftApprove._UserInfoID;
                        matchinggiftApprove.UserInfoJobTitle = matchinggiftApprove._UserInfoJobTitle;
                        matchinggiftApproveXml.MatchingGiftApproveLists.Add(matchinggiftApprove);
                        XmlSerialize(matchinggiftApproveXml, xmlMatchingGiftApprove);
                    }

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return matchinggiftApprove;
        }

        public MatchingGiftApprove DeleteViewMatchingGiftApprove(int matchingGiftID)
        {

            MatchingGiftApprove matchinggiftApprove = new MatchingGiftApprove();
            try
            {

                if (matchingGiftID != 0)
                {

                    MatchingGiftApproveXml matchinggiftApproveXml = XmlDeserialize<MatchingGiftApproveXml>(xmlMatchingGiftApprove);

                    if (matchinggiftApproveXml.MatchingGiftApproveLists == null)
                    {
                        matchinggiftApproveXml.MatchingGiftApproveLists = new List<MatchingGiftApprove>();
                    }

                    matchinggiftApproveXml.MatchingGiftApproveLists.RemoveAll(x => x.MatchingGiftID == matchingGiftID);
                    XmlSerialize(matchinggiftApproveXml, xmlMatchingGiftApprove);

                    matchinggiftApprove.DeleteTrueFalse = true;

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return matchinggiftApprove;
        }

        public MatchingGiftLog InsertViewMatchingGiftLogXml(int matchingGiftID, string memoMessage)
        {

            MatchingGiftLog matchinggiftLog = new MatchingGiftLog();

            try
            {
                if (matchingGiftID != 0)
                {


                    MatchingGiftLogXml matchinggiftLogXml = XmlDeserialize<MatchingGiftLogXml>(xmlMatchingGiftLog);

                    if (matchinggiftLogXml.MatchingGiftLogLists == null)
                    {
                        matchinggiftLogXml.MatchingGiftLogLists = new List<MatchingGiftLog>();
                    }

                    matchinggiftLogXml.MatchingGiftLogLists.Sort((u1, u2) => u1.MatchingGiftID.CompareTo(u2.MatchingGiftID));
                    matchinggiftLog.MatchingGiftLogID = matchinggiftLogXml.MatchingGiftLogLists.Count == 0 ? 1 : matchinggiftLogXml.MatchingGiftLogLists.Max(x => x.MatchingGiftLogID) + 1;
                    matchinggiftLog.MatchingGiftID = matchingGiftID;
                    matchinggiftLog.LogMessage = memoMessage;

                    matchinggiftLogXml.MatchingGiftLogLists.Add(matchinggiftLog);
                    XmlSerialize(matchinggiftLogXml, xmlMatchingGiftLog);

                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.ExXml(exception);
            }

            return matchinggiftLog;
        }


        private void XmlErrors(ViewMatchingGift viewMatchingGift)
        {
            viewMatchingGift.ErrID = 1;
            viewMatchingGift.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
        }
        #endregion


    }


}
