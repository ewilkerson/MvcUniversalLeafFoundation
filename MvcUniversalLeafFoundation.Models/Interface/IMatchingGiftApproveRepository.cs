
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IMatchingGiftApproveRepository
    {

    #region IMatchingGiftApproveRepository

    IEnumerable<MatchingGiftApprove>GetMatchingGiftApproves();

    MatchingGiftApprove GetMatchingGiftApproveById(int matchingGiftApproveID);

    MatchingGiftApprove InsertMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove);

    MatchingGiftApprove UpdateMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove);

    MatchingGiftApprove DeleteMatchingGiftApprove(int matchingGiftApproveID,MatchingGiftApprove matchingGiftApprove);

    #endregion
    }
  

    }
  