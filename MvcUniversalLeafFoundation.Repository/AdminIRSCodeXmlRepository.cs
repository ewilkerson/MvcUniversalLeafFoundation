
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

    
    public partial class AdminIRSCodeXmlRepository : SerializeDeserializeXmlRepository, IIRSCodeRepository
    {

    #region AdminIRSCodeXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlIRSCode;

    public AdminIRSCodeXmlRepository()
    {

    string xmlFolder = urlMapPath + "\\Xml";
    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    xmlIRSCode = xmlFolder + "\\IRSCodeXml.xml";
    if (!File.Exists(xmlIRSCode))
    {
    File.WriteAllText(xmlIRSCode, "<?xml version=\"1.0\" encoding=\"utf-8\"?><IRSCodeXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><IRSCodeLists></IRSCodeLists></IRSCodeXml>");
    }


    }

    public IEnumerable<IRSCode> GetIRSCodes()
    {
    List<IRSCode> iRSCodeLists = new List<IRSCode>();

    try
    {
    IRSCodeXml iRSCodeXml = XmlDeserialize<IRSCodeXml>(xmlIRSCode);
    iRSCodeLists = iRSCodeXml.IRSCodeLists;
    iRSCodeLists.Sort((u1, u2) => u1.IRSCodeID.CompareTo(u2.IRSCodeID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return iRSCodeLists;
    }

    public IRSCode GetIRSCodeById(int iRSCodeID)
    {
    IRSCode iRSCode = new IRSCode();

    try
    {

    if(iRSCodeID != 0)
    {

    List<IRSCode> iRSCodeLists = new List<IRSCode>();

    IRSCodeXml iRSCodeXml = XmlDeserialize<IRSCodeXml>(xmlIRSCode);
    iRSCodeLists = iRSCodeXml.IRSCodeLists.Where(a => a.IRSCodeID == iRSCodeID).ToList();
    iRSCodeLists.Sort((u1, u2) => u1.IRSCodeID.CompareTo(u2.IRSCodeID));
    iRSCode = iRSCodeLists.FirstOrDefault();

    }
    else
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "iRSCodeID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(iRSCode);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return iRSCode;
    }

    public IRSCode InsertIRSCode(IRSCode iRSCode)
    {

    try
    {
    if(iRSCode != null)
    {
    if(iRSCode.IRSCodeID != 0)
    {

    IRSCodeXml iRSCodeXml = XmlDeserialize<IRSCodeXml>(xmlIRSCode);

    if (iRSCodeXml.IRSCodeLists == null)
    {
    iRSCodeXml.IRSCodeLists = new List<IRSCode>();
    }

    iRSCodeXml.IRSCodeLists.Sort((u1, u2) => u1.IRSCodeID.CompareTo(u2.IRSCodeID));
    iRSCode.IRSCodeID = iRSCodeXml.IRSCodeLists.Count == 0 ? 1 : iRSCodeXml.IRSCodeLists.Max(x => x.IRSCodeID) + 1;
    iRSCodeXml.IRSCodeLists.Add(iRSCode);
    XmlSerialize(iRSCodeXml, xmlIRSCode);

    }
    else
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "IRSCodeID cannot be zero.";
    }

    }
    else
    {
    iRSCode = new IRSCode(){
    ErrID = 1,
    ErrText = "IRSCode cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(iRSCode);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return iRSCode;
    }

    public IRSCode UpdateIRSCode(IRSCode iRSCode)
    {

    try
    {
    if(iRSCode != null)
    {
    if(iRSCode.IRSCodeID != 0)
    {

    IRSCodeXml iRSCodeXml = XmlDeserialize<IRSCodeXml>(xmlIRSCode);

    if (iRSCodeXml.IRSCodeLists == null)
    {
    iRSCodeXml.IRSCodeLists = new List<IRSCode>();
    }

    foreach (IRSCode _iRSCode in iRSCodeXml.IRSCodeLists)
    {
    if (_iRSCode.IRSCodeID == iRSCode.IRSCodeID)
    {
    _iRSCode.IRSCodeName = iRSCode.IRSCodeName;
_iRSCode.IRSCodeActiveYesNo = iRSCode.IRSCodeActiveYesNo;

    _iRSCode.UpdateUserName = iRSCode.UpdateUserName;
    _iRSCode.UpdateFullName = iRSCode.UpdateFullName;
    _iRSCode.UpdateDate = iRSCode.UpdateDate;
    XmlSerialize(iRSCodeXml, xmlIRSCode);
    break;
    }
    }

    }
    else
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "IRSCodeID cannot be zero.";
    }

    }
    else
    {
    iRSCode = new IRSCode(){
    ErrID = 1,
    ErrText = "IRSCode cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(iRSCode);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return iRSCode;
    }

    public IRSCode DeleteIRSCode(int iRSCodeID, IRSCode iRSCode)
    {

    try
    {

    if(iRSCode != null)
    {
    if(iRSCodeID != 0)
    {

    IRSCodeXml iRSCodeXml = XmlDeserialize<IRSCodeXml>(xmlIRSCode);

    if (iRSCodeXml.IRSCodeLists == null)
    {
    iRSCodeXml.IRSCodeLists = new List<IRSCode>();
    }

    iRSCodeXml.IRSCodeLists.RemoveAll(x => x.IRSCodeID == iRSCodeID);
    XmlSerialize(iRSCodeXml, xmlIRSCode);

    iRSCode.DeleteTrueFalse = true;

    }
    else
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "iRSCodeID cannot be zero.";
    }
    }
    else
    {
    iRSCode = new IRSCode(){
    ErrID = 1,
    ErrText = "IRSCode cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(iRSCode);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return iRSCode;
    }

    private void XmlErrors(IRSCode iRSCode)
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  