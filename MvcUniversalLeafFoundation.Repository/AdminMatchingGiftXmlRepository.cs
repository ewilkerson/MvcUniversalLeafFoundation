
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

    
    public partial class AdminMatchingGiftXmlRepository : SerializeDeserializeXmlRepository, IMatchingGiftRepository
    {

    #region AdminMatchingGiftXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlMatchingGift;

    public AdminMatchingGiftXmlRepository()
    {

    string xmlFolder = urlMapPath + "\\Xml";
    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    xmlMatchingGift = xmlFolder + "\\MatchingGiftXml.xml";
    if (!File.Exists(xmlMatchingGift))
    {
    File.WriteAllText(xmlMatchingGift, "<?xml version=\"1.0\" encoding=\"utf-8\"?><MatchingGiftXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><MatchingGiftLists></MatchingGiftLists></MatchingGiftXml>");
    }


    }

    public IEnumerable<MatchingGift> GetMatchingGifts()
    {
    List<MatchingGift> matchingGiftLists = new List<MatchingGift>();

    try
    {
    MatchingGiftXml matchingGiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);
    matchingGiftLists = matchingGiftXml.MatchingGiftLists;
    matchingGiftLists.Sort((u1, u2) => u1.MatchingGiftID.CompareTo(u2.MatchingGiftID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftLists;
    }

    public MatchingGift GetMatchingGiftById(int matchingGiftID)
    {
    MatchingGift matchingGift = new MatchingGift();

    try
    {

    if(matchingGiftID != 0)
    {

    List<MatchingGift> matchingGiftLists = new List<MatchingGift>();

    MatchingGiftXml matchingGiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);
    matchingGiftLists = matchingGiftXml.MatchingGiftLists.Where(a => a.MatchingGiftID == matchingGiftID).ToList();
    matchingGiftLists.Sort((u1, u2) => u1.MatchingGiftID.CompareTo(u2.MatchingGiftID));
    matchingGift = matchingGiftLists.FirstOrDefault();

    }
    else
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "matchingGiftID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(matchingGift);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGift;
    }

    public MatchingGift InsertMatchingGift(MatchingGift matchingGift)
    {

    try
    {
    if(matchingGift != null)
    {
    if(matchingGift.MatchingGiftID != 0)
    {

    MatchingGiftXml matchingGiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);

    if (matchingGiftXml.MatchingGiftLists == null)
    {
    matchingGiftXml.MatchingGiftLists = new List<MatchingGift>();
    }

    matchingGiftXml.MatchingGiftLists.Sort((u1, u2) => u1.MatchingGiftID.CompareTo(u2.MatchingGiftID));
    matchingGift.MatchingGiftID = matchingGiftXml.MatchingGiftLists.Count == 0 ? 1 : matchingGiftXml.MatchingGiftLists.Max(x => x.MatchingGiftID) + 1;
    matchingGiftXml.MatchingGiftLists.Add(matchingGift);
    XmlSerialize(matchingGiftXml, xmlMatchingGift);

    }
    else
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "MatchingGiftID cannot be zero.";
    }

    }
    else
    {
    matchingGift = new MatchingGift(){
    ErrID = 1,
    ErrText = "MatchingGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(matchingGift);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGift;
    }

    public MatchingGift UpdateMatchingGift(MatchingGift matchingGift)
    {

    try
    {
    if(matchingGift != null)
    {
    if(matchingGift.MatchingGiftID != 0)
    {

    MatchingGiftXml matchingGiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);

    if (matchingGiftXml.MatchingGiftLists == null)
    {
    matchingGiftXml.MatchingGiftLists = new List<MatchingGift>();
    }

    foreach (MatchingGift _matchingGift in matchingGiftXml.MatchingGiftLists)
    {
    if (_matchingGift.MatchingGiftID == matchingGift.MatchingGiftID)
    {
    _matchingGift.MatchingGiftUserInfoStatusID = matchingGift.MatchingGiftUserInfoStatusID;
_matchingGift.MatchingGiftUserInfoCompanyID = matchingGift.MatchingGiftUserInfoCompanyID;
_matchingGift.DonorEmployeeID = matchingGift.DonorEmployeeID;
_matchingGift.DonorDateGift = matchingGift.DonorDateGift;
_matchingGift.DonorAmountGift = matchingGift.DonorAmountGift;
_matchingGift.DonorAmountMatched = matchingGift.DonorAmountMatched;
_matchingGift.DonorTypeGiftID = matchingGift.DonorTypeGiftID;
_matchingGift.DonorOrganizationID = matchingGift.DonorOrganizationID;
_matchingGift.DonorRestrictionPurpose = matchingGift.DonorRestrictionPurpose;
_matchingGift.DonorStock = matchingGift.DonorStock;
_matchingGift.DonorFamilyRelationshipYesNo = matchingGift.DonorFamilyRelationshipYesNo;
_matchingGift.DonorFamilyRelationship = matchingGift.DonorFamilyRelationship;
_matchingGift.RecipientsOrganizationID = matchingGift.RecipientsOrganizationID;
_matchingGift.RecipientsIRSCodeID = matchingGift.RecipientsIRSCodeID;
_matchingGift.RecipientsDateGift = matchingGift.RecipientsDateGift;
_matchingGift.RecipientsAmountGift = matchingGift.RecipientsAmountGift;
_matchingGift.RecipientsAmountTaxDeductible = matchingGift.RecipientsAmountTaxDeductible;
_matchingGift.RecipientsCopyDonorReceiptYesNo = matchingGift.RecipientsCopyDonorReceiptYesNo;
_matchingGift.RecipientsFamilyRelationshipYesNo = matchingGift.RecipientsFamilyRelationshipYesNo;
_matchingGift.MatchingGiftActiveYesNo = matchingGift.MatchingGiftActiveYesNo;

    _matchingGift.UpdateUserName = matchingGift.UpdateUserName;
    _matchingGift.UpdateFullName = matchingGift.UpdateFullName;
    _matchingGift.UpdateDate = matchingGift.UpdateDate;
    XmlSerialize(matchingGiftXml, xmlMatchingGift);
    break;
    }
    }

    }
    else
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "MatchingGiftID cannot be zero.";
    }

    }
    else
    {
    matchingGift = new MatchingGift(){
    ErrID = 1,
    ErrText = "MatchingGift cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(matchingGift);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGift;
    }

    public MatchingGift DeleteMatchingGift(int matchingGiftID, MatchingGift matchingGift)
    {

    try
    {

    if(matchingGift != null)
    {
    if(matchingGiftID != 0)
    {

    MatchingGiftXml matchingGiftXml = XmlDeserialize<MatchingGiftXml>(xmlMatchingGift);

    if (matchingGiftXml.MatchingGiftLists == null)
    {
    matchingGiftXml.MatchingGiftLists = new List<MatchingGift>();
    }

    matchingGiftXml.MatchingGiftLists.RemoveAll(x => x.MatchingGiftID == matchingGiftID);
    XmlSerialize(matchingGiftXml, xmlMatchingGift);

    matchingGift.DeleteTrueFalse = true;

    }
    else
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "matchingGiftID cannot be zero.";
    }
    }
    else
    {
    matchingGift = new MatchingGift(){
    ErrID = 1,
    ErrText = "MatchingGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(matchingGift);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGift;
    }

    private void XmlErrors(MatchingGift matchingGift)
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  