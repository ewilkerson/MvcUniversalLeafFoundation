
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IMatchingGiftApproveBL
    {

    #region IMatchingGiftApproveBL

    IEnumerable<MatchingGiftApprove>GetMatchingGiftApproves();

    MatchingGiftApprove GetMatchingGiftApproveById(int matchingGiftApproveID);

    bool InsertMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove);

    bool UpdateMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove);

    bool DeleteMatchingGiftApprove(int matchingGiftApproveID,MatchingGiftApprove matchingGiftApprove);

    Dictionary<string,string> MatchingGiftApproveIsValid(MatchingGiftApprove matchingGiftApprove);

    #endregion
    }
  

    }
  