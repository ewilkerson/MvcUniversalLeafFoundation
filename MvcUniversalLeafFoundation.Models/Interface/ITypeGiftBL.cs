
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface ITypeGiftBL
    {

    #region ITypeGiftBL

    IEnumerable<TypeGift>GetTypeGifts();

    TypeGift GetTypeGiftById(int typeGiftID);

    bool InsertTypeGift(TypeGift typeGift);

    bool UpdateTypeGift(TypeGift typeGift);

    bool DeleteTypeGift(int typeGiftID,TypeGift typeGift);

    Dictionary<string,string> TypeGiftIsValid(TypeGift typeGift);

    #endregion
    }
  

    }
  