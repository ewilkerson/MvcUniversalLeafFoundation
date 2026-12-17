
    using System;
    using System.Collections.Generic;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.BL
    {

    
    public partial class AdminMatchingGiftLogBL:IMatchingGiftLogBL
    {

    #region AdminMatchingGiftLogBL

    private readonly IMatchingGiftLogRepository _context;

    public AdminMatchingGiftLogBL(IMatchingGiftLogRepository context)
    {
    this._context = context;
    }

    public IEnumerable<MatchingGiftLog>
    GetMatchingGiftLogs()
    {
    return this._context.GetMatchingGiftLogs();
    }

    public MatchingGiftLog GetMatchingGiftLogById(int matchingGiftLogID)
    {
    return this._context.GetMatchingGiftLogById(matchingGiftLogID);
    }

    public bool InsertMatchingGiftLog(MatchingGiftLog matchingGiftLog)
    {

    Dictionary<string, string> isVal = MatchingGiftLogIsValid(matchingGiftLog);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertMatchingGiftLog(matchingGiftLog);
    }
    return val;
    }

    public bool UpdateMatchingGiftLog(MatchingGiftLog matchingGiftLog)
    {
    Dictionary<string, string> isVal = MatchingGiftLogIsValid(matchingGiftLog);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateMatchingGiftLog(matchingGiftLog);
    }
    return val;
    }

    public bool DeleteMatchingGiftLog(int matchingGiftLogID, MatchingGiftLog matchingGiftLog)
    {

    bool val = matchingGiftLogID != 0;

    if(val)
    {
    this._context.DeleteMatchingGiftLog(matchingGiftLogID, matchingGiftLog);
    }
    return val;
    }

    public Dictionary<string,string>MatchingGiftLogIsValid(MatchingGiftLog matchingGiftLog)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (matchingGiftLog != null){
    
    if (matchingGiftLog.MatchingGiftLogID == 0)
    {
    isVal.Add("MatchingGiftLogID", "Matching Gift Log ID cannot be zero.");
    }
  

    if (matchingGiftLog.MatchingGiftID == 0)
    {
    isVal.Add("MatchingGiftID", "Matching Gift ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(matchingGiftLog.LogMessage))
    {
    isVal.Add("LogMessage", "Log Message cannot be null or empty or only have white space.");
    }
  

    } else
    {
    isVal.Add("matchingGiftLog", "matchingGiftLog cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  