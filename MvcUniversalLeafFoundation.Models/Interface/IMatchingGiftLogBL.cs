
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IMatchingGiftLogBL
    {

    #region IMatchingGiftLogBL

    IEnumerable<MatchingGiftLog>GetMatchingGiftLogs();

    MatchingGiftLog GetMatchingGiftLogById(int matchingGiftLogID);

    bool InsertMatchingGiftLog(MatchingGiftLog matchingGiftLog);

    bool UpdateMatchingGiftLog(MatchingGiftLog matchingGiftLog);

    bool DeleteMatchingGiftLog(int matchingGiftLogID,MatchingGiftLog matchingGiftLog);

    Dictionary<string,string> MatchingGiftLogIsValid(MatchingGiftLog matchingGiftLog);

    #endregion
    }
  

    }
  