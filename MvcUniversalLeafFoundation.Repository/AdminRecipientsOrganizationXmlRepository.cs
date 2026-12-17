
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

    
    public partial class AdminRecipientsOrganizationXmlRepository : SerializeDeserializeXmlRepository, IRecipientsOrganizationRepository
    {

    #region AdminRecipientsOrganizationXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlRecipientsOrganization;

    public AdminRecipientsOrganizationXmlRepository()
    {

    string xmlFolder = urlMapPath + "\\Xml";
    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    xmlRecipientsOrganization = xmlFolder + "\\RecipientsOrganizationXml.xml";
    if (!File.Exists(xmlRecipientsOrganization))
    {
    File.WriteAllText(xmlRecipientsOrganization, "<?xml version=\"1.0\" encoding=\"utf-8\"?><RecipientsOrganizationXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><RecipientsOrganizationLists></RecipientsOrganizationLists></RecipientsOrganizationXml>");
    }


    }

    public IEnumerable<RecipientsOrganization> GetRecipientsOrganizations()
    {
    List<RecipientsOrganization> recipientsOrganizationLists = new List<RecipientsOrganization>();

    try
    {
    RecipientsOrganizationXml recipientsOrganizationXml = XmlDeserialize<RecipientsOrganizationXml>(xmlRecipientsOrganization);
    recipientsOrganizationLists = recipientsOrganizationXml.RecipientsOrganizationLists;
    recipientsOrganizationLists.Sort((u1, u2) => u1.RecipientsOrganizationId.CompareTo(u2.RecipientsOrganizationId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsOrganizationLists;
    }

    public RecipientsOrganization GetRecipientsOrganizationById(int recipientsOrganizationId)
    {
    RecipientsOrganization recipientsOrganization = new RecipientsOrganization();

    try
    {

    if(recipientsOrganizationId != 0)
    {

    List<RecipientsOrganization> recipientsOrganizationLists = new List<RecipientsOrganization>();

    RecipientsOrganizationXml recipientsOrganizationXml = XmlDeserialize<RecipientsOrganizationXml>(xmlRecipientsOrganization);
    recipientsOrganizationLists = recipientsOrganizationXml.RecipientsOrganizationLists.Where(a => a.RecipientsOrganizationId == recipientsOrganizationId).ToList();
    recipientsOrganizationLists.Sort((u1, u2) => u1.RecipientsOrganizationId.CompareTo(u2.RecipientsOrganizationId));
    recipientsOrganization = recipientsOrganizationLists.FirstOrDefault();

    }
    else
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "recipientsOrganizationId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(recipientsOrganization);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsOrganization;
    }

    public RecipientsOrganization InsertRecipientsOrganization(RecipientsOrganization recipientsOrganization)
    {

    try
    {
    if(recipientsOrganization != null)
    {
    if(recipientsOrganization.RecipientsOrganizationId != 0)
    {

    RecipientsOrganizationXml recipientsOrganizationXml = XmlDeserialize<RecipientsOrganizationXml>(xmlRecipientsOrganization);

    if (recipientsOrganizationXml.RecipientsOrganizationLists == null)
    {
    recipientsOrganizationXml.RecipientsOrganizationLists = new List<RecipientsOrganization>();
    }

    recipientsOrganizationXml.RecipientsOrganizationLists.Sort((u1, u2) => u1.RecipientsOrganizationId.CompareTo(u2.RecipientsOrganizationId));
    recipientsOrganization.RecipientsOrganizationId = recipientsOrganizationXml.RecipientsOrganizationLists.Count == 0 ? 1 : recipientsOrganizationXml.RecipientsOrganizationLists.Max(x => x.RecipientsOrganizationId) + 1;
    recipientsOrganizationXml.RecipientsOrganizationLists.Add(recipientsOrganization);
    XmlSerialize(recipientsOrganizationXml, xmlRecipientsOrganization);

    }
    else
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "RecipientsOrganizationId cannot be zero.";
    }

    }
    else
    {
    recipientsOrganization = new RecipientsOrganization(){
    ErrID = 1,
    ErrText = "RecipientsOrganization cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(recipientsOrganization);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsOrganization;
    }

    public RecipientsOrganization UpdateRecipientsOrganization(RecipientsOrganization recipientsOrganization)
    {

    try
    {
    if(recipientsOrganization != null)
    {
    if(recipientsOrganization.RecipientsOrganizationId != 0)
    {

    RecipientsOrganizationXml recipientsOrganizationXml = XmlDeserialize<RecipientsOrganizationXml>(xmlRecipientsOrganization);

    if (recipientsOrganizationXml.RecipientsOrganizationLists == null)
    {
    recipientsOrganizationXml.RecipientsOrganizationLists = new List<RecipientsOrganization>();
    }

    foreach (RecipientsOrganization _recipientsOrganization in recipientsOrganizationXml.RecipientsOrganizationLists)
    {
    if (_recipientsOrganization.RecipientsOrganizationId == recipientsOrganization.RecipientsOrganizationId)
    {
    _recipientsOrganization.RecipientsCategoryId = recipientsOrganization.RecipientsCategoryId;
_recipientsOrganization.RecipientsEIN = recipientsOrganization.RecipientsEIN;
_recipientsOrganization.RecipientsOrganizationName = recipientsOrganization.RecipientsOrganizationName;
_recipientsOrganization.RecipientsAddress1 = recipientsOrganization.RecipientsAddress1;
_recipientsOrganization.RecipientsAddress2 = recipientsOrganization.RecipientsAddress2;
_recipientsOrganization.RecipientsCityStateZip = recipientsOrganization.RecipientsCityStateZip;
_recipientsOrganization.RecipientsTelephone = recipientsOrganization.RecipientsTelephone;
_recipientsOrganization.RecipientsEmailAddress = recipientsOrganization.RecipientsEmailAddress;
_recipientsOrganization.RecipientsWebsiteAddress = recipientsOrganization.RecipientsWebsiteAddress;
_recipientsOrganization.RecipientsOrganizationActiveYesNo = recipientsOrganization.RecipientsOrganizationActiveYesNo;

    _recipientsOrganization.UpdateUserName = recipientsOrganization.UpdateUserName;
    _recipientsOrganization.UpdateFullName = recipientsOrganization.UpdateFullName;
    _recipientsOrganization.UpdateDate = recipientsOrganization.UpdateDate;
    XmlSerialize(recipientsOrganizationXml, xmlRecipientsOrganization);
    break;
    }
    }

    }
    else
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "RecipientsOrganizationId cannot be zero.";
    }

    }
    else
    {
    recipientsOrganization = new RecipientsOrganization(){
    ErrID = 1,
    ErrText = "RecipientsOrganization cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(recipientsOrganization);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsOrganization;
    }

    public RecipientsOrganization DeleteRecipientsOrganization(int recipientsOrganizationId, RecipientsOrganization recipientsOrganization)
    {

    try
    {

    if(recipientsOrganization != null)
    {
    if(recipientsOrganizationId != 0)
    {

    RecipientsOrganizationXml recipientsOrganizationXml = XmlDeserialize<RecipientsOrganizationXml>(xmlRecipientsOrganization);

    if (recipientsOrganizationXml.RecipientsOrganizationLists == null)
    {
    recipientsOrganizationXml.RecipientsOrganizationLists = new List<RecipientsOrganization>();
    }

    recipientsOrganizationXml.RecipientsOrganizationLists.RemoveAll(x => x.RecipientsOrganizationId == recipientsOrganizationId);
    XmlSerialize(recipientsOrganizationXml, xmlRecipientsOrganization);

    recipientsOrganization.DeleteTrueFalse = true;

    }
    else
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "recipientsOrganizationId cannot be zero.";
    }
    }
    else
    {
    recipientsOrganization = new RecipientsOrganization(){
    ErrID = 1,
    ErrText = "RecipientsOrganization cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(recipientsOrganization);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsOrganization;
    }

    private void XmlErrors(RecipientsOrganization recipientsOrganization)
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  