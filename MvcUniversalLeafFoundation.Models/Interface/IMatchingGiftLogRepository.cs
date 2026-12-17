
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IMatchingGiftLogRepository
    {

    #region IMatchingGiftLogRepository

    IEnumerable<MatchingGiftLog>GetMatchingGiftLogs();

    MatchingGiftLog GetMatchingGiftLogById(int matchingGiftLogID);

    MatchingGiftLog InsertMatchingGiftLog(MatchingGiftLog matchingGiftLog);

    MatchingGiftLog UpdateMatchingGiftLog(MatchingGiftLog matchingGiftLog);

    MatchingGiftLog DeleteMatchingGiftLog(int matchingGiftLogID,MatchingGiftLog matchingGiftLog);

    #endregion
    }
  

    }
  