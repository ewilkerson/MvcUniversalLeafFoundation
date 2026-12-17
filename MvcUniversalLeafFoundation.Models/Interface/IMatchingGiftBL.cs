
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IMatchingGiftBL
    {

    #region IMatchingGiftBL

    IEnumerable<MatchingGift>GetMatchingGifts();

    MatchingGift GetMatchingGiftById(int matchingGiftID);

    bool InsertMatchingGift(MatchingGift matchingGift);

    bool UpdateMatchingGift(MatchingGift matchingGift);

    bool DeleteMatchingGift(int matchingGiftID,MatchingGift matchingGift);

    Dictionary<string,string> MatchingGiftIsValid(MatchingGift matchingGift);

    #endregion
    }
  

    }
  