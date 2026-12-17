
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

    
    public partial class AdminMatchingGiftApproveXmlRepository : SerializeDeserializeXmlRepository, IMatchingGiftApproveRepository
    {

    #region AdminMatchingGiftApproveXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlMatchingGiftApprove;

    public AdminMatchingGiftApproveXmlRepository()
    {

    string xmlFolder = urlMapPath + "\\Xml";
    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    xmlMatchingGiftApprove = xmlFolder + "\\MatchingGiftApproveXml.xml";
    if (!File.Exists(xmlMatchingGiftApprove))
    {
    File.WriteAllText(xmlMatchingGiftApprove, "<?xml version=\"1.0\" encoding=\"utf-8\"?><MatchingGiftApproveXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><MatchingGiftApproveLists></MatchingGiftApproveLists></MatchingGiftApproveXml>");
    }


    }

    public IEnumerable<MatchingGiftApprove> GetMatchingGiftApproves()
    {
    List<MatchingGiftApprove> matchingGiftApproveLists = new List<MatchingGiftApprove>();

    try
    {
    MatchingGiftApproveXml matchingGiftApproveXml = XmlDeserialize<MatchingGiftApproveXml>(xmlMatchingGiftApprove);
    matchingGiftApproveLists = matchingGiftApproveXml.MatchingGiftApproveLists;
    matchingGiftApproveLists.Sort((u1, u2) => u1.MatchingGiftApproveID.CompareTo(u2.MatchingGiftApproveID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftApproveLists;
    }

    public MatchingGiftApprove GetMatchingGiftApproveById(int matchingGiftApproveID)
    {
    MatchingGiftApprove matchingGiftApprove = new MatchingGiftApprove();

    try
    {

    if(matchingGiftApproveID != 0)
    {

    List<MatchingGiftApprove> matchingGiftApproveLists = new List<MatchingGiftApprove>();

    MatchingGiftApproveXml matchingGiftApproveXml = XmlDeserialize<MatchingGiftApproveXml>(xmlMatchingGiftApprove);
    matchingGiftApproveLists = matchingGiftApproveXml.MatchingGiftApproveLists.Where(a => a.MatchingGiftApproveID == matchingGiftApproveID).ToList();
    matchingGiftApproveLists.Sort((u1, u2) => u1.MatchingGiftApproveID.CompareTo(u2.MatchingGiftApproveID));
    matchingGiftApprove = matchingGiftApproveLists.FirstOrDefault();

    }
    else
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "matchingGiftApproveID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(matchingGiftApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftApprove;
    }

    public MatchingGiftApprove InsertMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove)
    {

    try
    {
    if(matchingGiftApprove != null)
    {
    if(matchingGiftApprove.MatchingGiftApproveID != 0)
    {

    MatchingGiftApproveXml matchingGiftApproveXml = XmlDeserialize<MatchingGiftApproveXml>(xmlMatchingGiftApprove);

    if (matchingGiftApproveXml.MatchingGiftApproveLists == null)
    {
    matchingGiftApproveXml.MatchingGiftApproveLists = new List<MatchingGiftApprove>();
    }

    matchingGiftApproveXml.MatchingGiftApproveLists.Sort((u1, u2) => u1.MatchingGiftApproveID.CompareTo(u2.MatchingGiftApproveID));
    matchingGiftApprove.MatchingGiftApproveID = matchingGiftApproveXml.MatchingGiftApproveLists.Count == 0 ? 1 : matchingGiftApproveXml.MatchingGiftApproveLists.Max(x => x.MatchingGiftApproveID) + 1;
    matchingGiftApproveXml.MatchingGiftApproveLists.Add(matchingGiftApprove);
    XmlSerialize(matchingGiftApproveXml, xmlMatchingGiftApprove);

    }
    else
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "MatchingGiftApproveID cannot be zero.";
    }

    }
    else
    {
    matchingGiftApprove = new MatchingGiftApprove(){
    ErrID = 1,
    ErrText = "MatchingGiftApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(matchingGiftApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftApprove;
    }

    public MatchingGiftApprove UpdateMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove)
    {

    try
    {
    if(matchingGiftApprove != null)
    {
    if(matchingGiftApprove.MatchingGiftApproveID != 0)
    {

    MatchingGiftApproveXml matchingGiftApproveXml = XmlDeserialize<MatchingGiftApproveXml>(xmlMatchingGiftApprove);

    if (matchingGiftApproveXml.MatchingGiftApproveLists == null)
    {
    matchingGiftApproveXml.MatchingGiftApproveLists = new List<MatchingGiftApprove>();
    }

    foreach (MatchingGiftApprove _matchingGiftApprove in matchingGiftApproveXml.MatchingGiftApproveLists)
    {
    if (_matchingGiftApprove.MatchingGiftApproveID == matchingGiftApprove.MatchingGiftApproveID)
    {
    _matchingGiftApprove.MatchingGiftID = matchingGiftApprove.MatchingGiftID;
_matchingGiftApprove.UserInfoID = matchingGiftApprove.UserInfoID;
_matchingGiftApprove.UserInfoJobTitle = matchingGiftApprove.UserInfoJobTitle;

    _matchingGiftApprove.UpdateUserName = matchingGiftApprove.UpdateUserName;
    _matchingGiftApprove.UpdateFullName = matchingGiftApprove.UpdateFullName;
    _matchingGiftApprove.UpdateDate = matchingGiftApprove.UpdateDate;
    XmlSerialize(matchingGiftApproveXml, xmlMatchingGiftApprove);
    break;
    }
    }

    }
    else
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "MatchingGiftApproveID cannot be zero.";
    }

    }
    else
    {
    matchingGiftApprove = new MatchingGiftApprove(){
    ErrID = 1,
    ErrText = "MatchingGiftApprove cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(matchingGiftApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftApprove;
    }

    public MatchingGiftApprove DeleteMatchingGiftApprove(int matchingGiftApproveID, MatchingGiftApprove matchingGiftApprove)
    {

    try
    {

    if(matchingGiftApprove != null)
    {
    if(matchingGiftApproveID != 0)
    {

    MatchingGiftApproveXml matchingGiftApproveXml = XmlDeserialize<MatchingGiftApproveXml>(xmlMatchingGiftApprove);

    if (matchingGiftApproveXml.MatchingGiftApproveLists == null)
    {
    matchingGiftApproveXml.MatchingGiftApproveLists = new List<MatchingGiftApprove>();
    }

    matchingGiftApproveXml.MatchingGiftApproveLists.RemoveAll(x => x.MatchingGiftApproveID == matchingGiftApproveID);
    XmlSerialize(matchingGiftApproveXml, xmlMatchingGiftApprove);

    matchingGiftApprove.DeleteTrueFalse = true;

    }
    else
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "matchingGiftApproveID cannot be zero.";
    }
    }
    else
    {
    matchingGiftApprove = new MatchingGiftApprove(){
    ErrID = 1,
    ErrText = "MatchingGiftApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(matchingGiftApprove);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return matchingGiftApprove;
    }

    private void XmlErrors(MatchingGiftApprove matchingGiftApprove)
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  