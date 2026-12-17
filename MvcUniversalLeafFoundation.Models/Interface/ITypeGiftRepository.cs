
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface ITypeGiftRepository
    {

    #region ITypeGiftRepository

    IEnumerable<TypeGift>GetTypeGifts();

    TypeGift GetTypeGiftById(int typeGiftID);

    TypeGift InsertTypeGift(TypeGift typeGift);

    TypeGift UpdateTypeGift(TypeGift typeGift);

    TypeGift DeleteTypeGift(int typeGiftID,TypeGift typeGift);

    #endregion
    }
  

    }
  