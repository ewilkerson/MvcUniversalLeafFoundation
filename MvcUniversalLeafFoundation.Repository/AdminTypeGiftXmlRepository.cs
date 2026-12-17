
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

    
    public partial class AdminTypeGiftXmlRepository : SerializeDeserializeXmlRepository, ITypeGiftRepository
    {

    #region AdminTypeGiftXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlTypeGift;

    public AdminTypeGiftXmlRepository()
    {

    string xmlFolder = urlMapPath + "\\Xml";
    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    xmlTypeGift = xmlFolder + "\\TypeGiftXml.xml";
    if (!File.Exists(xmlTypeGift))
    {
    File.WriteAllText(xmlTypeGift, "<?xml version=\"1.0\" encoding=\"utf-8\"?><TypeGiftXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><TypeGiftLists></TypeGiftLists></TypeGiftXml>");
    }


    }

    public IEnumerable<TypeGift> GetTypeGifts()
    {
    List<TypeGift> typeGiftLists = new List<TypeGift>();

    try
    {
    TypeGiftXml typeGiftXml = XmlDeserialize<TypeGiftXml>(xmlTypeGift);
    typeGiftLists = typeGiftXml.TypeGiftLists;
    typeGiftLists.Sort((u1, u2) => u1.TypeGiftID.CompareTo(u2.TypeGiftID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return typeGiftLists;
    }

    public TypeGift GetTypeGiftById(int typeGiftID)
    {
    TypeGift typeGift = new TypeGift();

    try
    {

    if(typeGiftID != 0)
    {

    List<TypeGift> typeGiftLists = new List<TypeGift>();

    TypeGiftXml typeGiftXml = XmlDeserialize<TypeGiftXml>(xmlTypeGift);
    typeGiftLists = typeGiftXml.TypeGiftLists.Where(a => a.TypeGiftID == typeGiftID).ToList();
    typeGiftLists.Sort((u1, u2) => u1.TypeGiftID.CompareTo(u2.TypeGiftID));
    typeGift = typeGiftLists.FirstOrDefault();

    }
    else
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "typeGiftID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(typeGift);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return typeGift;
    }

    public TypeGift InsertTypeGift(TypeGift typeGift)
    {

    try
    {
    if(typeGift != null)
    {
    if(typeGift.TypeGiftID != 0)
    {

    TypeGiftXml typeGiftXml = XmlDeserialize<TypeGiftXml>(xmlTypeGift);

    if (typeGiftXml.TypeGiftLists == null)
    {
    typeGiftXml.TypeGiftLists = new List<TypeGift>();
    }

    typeGiftXml.TypeGiftLists.Sort((u1, u2) => u1.TypeGiftID.CompareTo(u2.TypeGiftID));
    typeGift.TypeGiftID = typeGiftXml.TypeGiftLists.Count == 0 ? 1 : typeGiftXml.TypeGiftLists.Max(x => x.TypeGiftID) + 1;
    typeGiftXml.TypeGiftLists.Add(typeGift);
    XmlSerialize(typeGiftXml, xmlTypeGift);

    }
    else
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "TypeGiftID cannot be zero.";
    }

    }
    else
    {
    typeGift = new TypeGift(){
    ErrID = 1,
    ErrText = "TypeGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(typeGift);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return typeGift;
    }

    public TypeGift UpdateTypeGift(TypeGift typeGift)
    {

    try
    {
    if(typeGift != null)
    {
    if(typeGift.TypeGiftID != 0)
    {

    TypeGiftXml typeGiftXml = XmlDeserialize<TypeGiftXml>(xmlTypeGift);

    if (typeGiftXml.TypeGiftLists == null)
    {
    typeGiftXml.TypeGiftLists = new List<TypeGift>();
    }

    foreach (TypeGift _typeGift in typeGiftXml.TypeGiftLists)
    {
    if (_typeGift.TypeGiftID == typeGift.TypeGiftID)
    {
    _typeGift.TypeGiftName = typeGift.TypeGiftName;
_typeGift.TypeGiftActiveYesNo = typeGift.TypeGiftActiveYesNo;

    _typeGift.UpdateUserName = typeGift.UpdateUserName;
    _typeGift.UpdateFullName = typeGift.UpdateFullName;
    _typeGift.UpdateDate = typeGift.UpdateDate;
    XmlSerialize(typeGiftXml, xmlTypeGift);
    break;
    }
    }

    }
    else
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "TypeGiftID cannot be zero.";
    }

    }
    else
    {
    typeGift = new TypeGift(){
    ErrID = 1,
    ErrText = "TypeGift cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(typeGift);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return typeGift;
    }

    public TypeGift DeleteTypeGift(int typeGiftID, TypeGift typeGift)
    {

    try
    {

    if(typeGift != null)
    {
    if(typeGiftID != 0)
    {

    TypeGiftXml typeGiftXml = XmlDeserialize<TypeGiftXml>(xmlTypeGift);

    if (typeGiftXml.TypeGiftLists == null)
    {
    typeGiftXml.TypeGiftLists = new List<TypeGift>();
    }

    typeGiftXml.TypeGiftLists.RemoveAll(x => x.TypeGiftID == typeGiftID);
    XmlSerialize(typeGiftXml, xmlTypeGift);

    typeGift.DeleteTrueFalse = true;

    }
    else
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "typeGiftID cannot be zero.";
    }
    }
    else
    {
    typeGift = new TypeGift(){
    ErrID = 1,
    ErrText = "TypeGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(typeGift);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return typeGift;
    }

    private void XmlErrors(TypeGift typeGift)
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  