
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

    
    public partial class AdminMatchingGiftLogXmlRepository : SerializeDeserializeXmlRepository, IMatchingGiftLogRepository
    {

    #region AdminMatchingGiftLogXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlMatchingGiftLog;

    public AdminMatchingGiftLogXmlRepository()
    {

    string xmlFolder = urlMapPath + "\\Xml";
    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    xmlMatchingGiftLog = xmlFolder + "\\MatchingGiftLogXml.xml";
    if (!File.Exists(xmlMatchingGiftLog))
    {
    File.WriteAllText(xmlMatchingGiftLog, "<?xml version=\"1.0\" encoding=\"utf-8\"?><MatchingGiftLogXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><MatchingGiftLogLists></MatchingGiftLogLists></MatchingGiftLogXml>");
    }


    }

    public IEnumerable<MatchingGiftLog> GetMatchingGiftLogs()
    {
    List<MatchingGiftLog> matchingGiftLogLists = new List<MatchingGiftLog>();

    try
    {
    MatchingGiftLogXml matchingGiftLogXml = XmlDeserialize<MatchingGiftLogXml>(xmlMatchingGiftLog);
    matchingGiftLogLists = matchingGiftLogXml.MatchingGiftLogLists;
    matchingGiftLogLists.Sort((u1, u2) => u1.MatchingGiftLogID.CompareTo(u2.MatchingGiftLogID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftLogLists;
    }

    public MatchingGiftLog GetMatchingGiftLogById(int matchingGiftLogID)
    {
    MatchingGiftLog matchingGiftLog = new MatchingGiftLog();

    try
    {

    if(matchingGiftLogID != 0)
    {

    List<MatchingGiftLog> matchingGiftLogLists = new List<MatchingGiftLog>();

    MatchingGiftLogXml matchingGiftLogXml = XmlDeserialize<MatchingGiftLogXml>(xmlMatchingGiftLog);
    matchingGiftLogLists = matchingGiftLogXml.MatchingGiftLogLists.Where(a => a.MatchingGiftLogID == matchingGiftLogID).ToList();
    matchingGiftLogLists.Sort((u1, u2) => u1.MatchingGiftLogID.CompareTo(u2.MatchingGiftLogID));
    matchingGiftLog = matchingGiftLogLists.FirstOrDefault();

    }
    else
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "matchingGiftLogID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(matchingGiftLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftLog;
    }

    public MatchingGiftLog InsertMatchingGiftLog(MatchingGiftLog matchingGiftLog)
    {

    try
    {
    if(matchingGiftLog != null)
    {
    if(matchingGiftLog.MatchingGiftLogID != 0)
    {

    MatchingGiftLogXml matchingGiftLogXml = XmlDeserialize<MatchingGiftLogXml>(xmlMatchingGiftLog);

    if (matchingGiftLogXml.MatchingGiftLogLists == null)
    {
    matchingGiftLogXml.MatchingGiftLogLists = new List<MatchingGiftLog>();
    }

    matchingGiftLogXml.MatchingGiftLogLists.Sort((u1, u2) => u1.MatchingGiftLogID.CompareTo(u2.MatchingGiftLogID));
    matchingGiftLog.MatchingGiftLogID = matchingGiftLogXml.MatchingGiftLogLists.Count == 0 ? 1 : matchingGiftLogXml.MatchingGiftLogLists.Max(x => x.MatchingGiftLogID) + 1;
    matchingGiftLogXml.MatchingGiftLogLists.Add(matchingGiftLog);
    XmlSerialize(matchingGiftLogXml, xmlMatchingGiftLog);

    }
    else
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "MatchingGiftLogID cannot be zero.";
    }

    }
    else
    {
    matchingGiftLog = new MatchingGiftLog(){
    ErrID = 1,
    ErrText = "MatchingGiftLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(matchingGiftLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftLog;
    }

    public MatchingGiftLog UpdateMatchingGiftLog(MatchingGiftLog matchingGiftLog)
    {

    try
    {
    if(matchingGiftLog != null)
    {
    if(matchingGiftLog.MatchingGiftLogID != 0)
    {

    MatchingGiftLogXml matchingGiftLogXml = XmlDeserialize<MatchingGiftLogXml>(xmlMatchingGiftLog);

    if (matchingGiftLogXml.MatchingGiftLogLists == null)
    {
    matchingGiftLogXml.MatchingGiftLogLists = new List<MatchingGiftLog>();
    }

    foreach (MatchingGiftLog _matchingGiftLog in matchingGiftLogXml.MatchingGiftLogLists)
    {
    if (_matchingGiftLog.MatchingGiftLogID == matchingGiftLog.MatchingGiftLogID)
    {
    _matchingGiftLog.MatchingGiftID = matchingGiftLog.MatchingGiftID;
_matchingGiftLog.LogMessage = matchingGiftLog.LogMessage;

    _matchingGiftLog.UpdateUserName = matchingGiftLog.UpdateUserName;
    _matchingGiftLog.UpdateFullName = matchingGiftLog.UpdateFullName;
    _matchingGiftLog.UpdateDate = matchingGiftLog.UpdateDate;
    XmlSerialize(matchingGiftLogXml, xmlMatchingGiftLog);
    break;
    }
    }

    }
    else
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "MatchingGiftLogID cannot be zero.";
    }

    }
    else
    {
    matchingGiftLog = new MatchingGiftLog(){
    ErrID = 1,
    ErrText = "MatchingGiftLog cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(matchingGiftLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftLog;
    }

    public MatchingGiftLog DeleteMatchingGiftLog(int matchingGiftLogID, MatchingGiftLog matchingGiftLog)
    {

    try
    {

    if(matchingGiftLog != null)
    {
    if(matchingGiftLogID != 0)
    {

    MatchingGiftLogXml matchingGiftLogXml = XmlDeserialize<MatchingGiftLogXml>(xmlMatchingGiftLog);

    if (matchingGiftLogXml.MatchingGiftLogLists == null)
    {
    matchingGiftLogXml.MatchingGiftLogLists = new List<MatchingGiftLog>();
    }

    matchingGiftLogXml.MatchingGiftLogLists.RemoveAll(x => x.MatchingGiftLogID == matchingGiftLogID);
    XmlSerialize(matchingGiftLogXml, xmlMatchingGiftLog);

    matchingGiftLog.DeleteTrueFalse = true;

    }
    else
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "matchingGiftLogID cannot be zero.";
    }
    }
    else
    {
    matchingGiftLog = new MatchingGiftLog(){
    ErrID = 1,
    ErrText = "MatchingGiftLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(matchingGiftLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftLog;
    }

    private void XmlErrors(MatchingGiftLog matchingGiftLog)
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  