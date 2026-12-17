
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IMatchingGiftRepository
    {

    #region IMatchingGiftRepository

    IEnumerable<MatchingGift>GetMatchingGifts();

    MatchingGift GetMatchingGiftById(int matchingGiftID);

    MatchingGift InsertMatchingGift(MatchingGift matchingGift);

    MatchingGift UpdateMatchingGift(MatchingGift matchingGift);

    MatchingGift DeleteMatchingGift(int matchingGiftID,MatchingGift matchingGift);

    #endregion
    }
  

    }
  