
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

    
    public partial class AdminRecipientsCategoryXmlRepository : SerializeDeserializeXmlRepository, IRecipientsCategoryRepository
    {

    #region AdminRecipientsCategoryXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlRecipientsCategory;

    public AdminRecipientsCategoryXmlRepository()
    {

    string xmlFolder = urlMapPath + "\\Xml";
    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    xmlRecipientsCategory = xmlFolder + "\\RecipientsCategoryXml.xml";
    if (!File.Exists(xmlRecipientsCategory))
    {
    File.WriteAllText(xmlRecipientsCategory, "<?xml version=\"1.0\" encoding=\"utf-8\"?><RecipientsCategoryXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><RecipientsCategoryLists></RecipientsCategoryLists></RecipientsCategoryXml>");
    }


    }

    public IEnumerable<RecipientsCategory> GetRecipientsCategorys()
    {
    List<RecipientsCategory> recipientsCategoryLists = new List<RecipientsCategory>();

    try
    {
    RecipientsCategoryXml recipientsCategoryXml = XmlDeserialize<RecipientsCategoryXml>(xmlRecipientsCategory);
    recipientsCategoryLists = recipientsCategoryXml.RecipientsCategoryLists;
    recipientsCategoryLists.Sort((u1, u2) => u1.RecipientsCategoryId.CompareTo(u2.RecipientsCategoryId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsCategoryLists;
    }

    public RecipientsCategory GetRecipientsCategoryById(int recipientsCategoryId)
    {
    RecipientsCategory recipientsCategory = new RecipientsCategory();

    try
    {

    if(recipientsCategoryId != 0)
    {

    List<RecipientsCategory> recipientsCategoryLists = new List<RecipientsCategory>();

    RecipientsCategoryXml recipientsCategoryXml = XmlDeserialize<RecipientsCategoryXml>(xmlRecipientsCategory);
    recipientsCategoryLists = recipientsCategoryXml.RecipientsCategoryLists.Where(a => a.RecipientsCategoryId == recipientsCategoryId).ToList();
    recipientsCategoryLists.Sort((u1, u2) => u1.RecipientsCategoryId.CompareTo(u2.RecipientsCategoryId));
    recipientsCategory = recipientsCategoryLists.FirstOrDefault();

    }
    else
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "recipientsCategoryId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(recipientsCategory);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsCategory;
    }

    public RecipientsCategory InsertRecipientsCategory(RecipientsCategory recipientsCategory)
    {

    try
    {
    if(recipientsCategory != null)
    {
    if(recipientsCategory.RecipientsCategoryId != 0)
    {

    RecipientsCategoryXml recipientsCategoryXml = XmlDeserialize<RecipientsCategoryXml>(xmlRecipientsCategory);

    if (recipientsCategoryXml.RecipientsCategoryLists == null)
    {
    recipientsCategoryXml.RecipientsCategoryLists = new List<RecipientsCategory>();
    }

    recipientsCategoryXml.RecipientsCategoryLists.Sort((u1, u2) => u1.RecipientsCategoryId.CompareTo(u2.RecipientsCategoryId));
    recipientsCategory.RecipientsCategoryId = recipientsCategoryXml.RecipientsCategoryLists.Count == 0 ? 1 : recipientsCategoryXml.RecipientsCategoryLists.Max(x => x.RecipientsCategoryId) + 1;
    recipientsCategoryXml.RecipientsCategoryLists.Add(recipientsCategory);
    XmlSerialize(recipientsCategoryXml, xmlRecipientsCategory);

    }
    else
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "RecipientsCategoryId cannot be zero.";
    }

    }
    else
    {
    recipientsCategory = new RecipientsCategory(){
    ErrID = 1,
    ErrText = "RecipientsCategory cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(recipientsCategory);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsCategory;
    }

    public RecipientsCategory UpdateRecipientsCategory(RecipientsCategory recipientsCategory)
    {

    try
    {
    if(recipientsCategory != null)
    {
    if(recipientsCategory.RecipientsCategoryId != 0)
    {

    RecipientsCategoryXml recipientsCategoryXml = XmlDeserialize<RecipientsCategoryXml>(xmlRecipientsCategory);

    if (recipientsCategoryXml.RecipientsCategoryLists == null)
    {
    recipientsCategoryXml.RecipientsCategoryLists = new List<RecipientsCategory>();
    }

    foreach (RecipientsCategory _recipientsCategory in recipientsCategoryXml.RecipientsCategoryLists)
    {
    if (_recipientsCategory.RecipientsCategoryId == recipientsCategory.RecipientsCategoryId)
    {
    _recipientsCategory.RecipientsCategoryNumber = recipientsCategory.RecipientsCategoryNumber;
_recipientsCategory.RecipientsCategoryName = recipientsCategory.RecipientsCategoryName;
_recipientsCategory.RecipientsCategoryActiveYesNo = recipientsCategory.RecipientsCategoryActiveYesNo;

    _recipientsCategory.UpdateUserName = recipientsCategory.UpdateUserName;
    _recipientsCategory.UpdateFullName = recipientsCategory.UpdateFullName;
    _recipientsCategory.UpdateDate = recipientsCategory.UpdateDate;
    XmlSerialize(recipientsCategoryXml, xmlRecipientsCategory);
    break;
    }
    }

    }
    else
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "RecipientsCategoryId cannot be zero.";
    }

    }
    else
    {
    recipientsCategory = new RecipientsCategory(){
    ErrID = 1,
    ErrText = "RecipientsCategory cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(recipientsCategory);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsCategory;
    }

    public RecipientsCategory DeleteRecipientsCategory(int recipientsCategoryId, RecipientsCategory recipientsCategory)
    {

    try
    {

    if(recipientsCategory != null)
    {
    if(recipientsCategoryId != 0)
    {

    RecipientsCategoryXml recipientsCategoryXml = XmlDeserialize<RecipientsCategoryXml>(xmlRecipientsCategory);

    if (recipientsCategoryXml.RecipientsCategoryLists == null)
    {
    recipientsCategoryXml.RecipientsCategoryLists = new List<RecipientsCategory>();
    }

    recipientsCategoryXml.RecipientsCategoryLists.RemoveAll(x => x.RecipientsCategoryId == recipientsCategoryId);
    XmlSerialize(recipientsCategoryXml, xmlRecipientsCategory);

    recipientsCategory.DeleteTrueFalse = true;

    }
    else
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "recipientsCategoryId cannot be zero.";
    }
    }
    else
    {
    recipientsCategory = new RecipientsCategory(){
    ErrID = 1,
    ErrText = "RecipientsCategory cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(recipientsCategory);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return recipientsCategory;
    }

    private void XmlErrors(RecipientsCategory recipientsCategory)
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  