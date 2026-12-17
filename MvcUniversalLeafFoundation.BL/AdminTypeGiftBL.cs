
    using System;
    using System.Collections.Generic;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.BL
    {

    
    public partial class AdminTypeGiftBL:ITypeGiftBL
    {

    #region AdminTypeGiftBL

    private readonly ITypeGiftRepository _context;

    public AdminTypeGiftBL(ITypeGiftRepository context)
    {
    this._context = context;
    }

    public IEnumerable<TypeGift>
    GetTypeGifts()
    {
    return this._context.GetTypeGifts();
    }

    public TypeGift GetTypeGiftById(int typeGiftID)
    {
    return this._context.GetTypeGiftById(typeGiftID);
    }

    public bool InsertTypeGift(TypeGift typeGift)
    {

    Dictionary<string, string> isVal = TypeGiftIsValid(typeGift);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertTypeGift(typeGift);
    }
    return val;
    }

    public bool UpdateTypeGift(TypeGift typeGift)
    {
    Dictionary<string, string> isVal = TypeGiftIsValid(typeGift);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateTypeGift(typeGift);
    }
    return val;
    }

    public bool DeleteTypeGift(int typeGiftID, TypeGift typeGift)
    {

    bool val = typeGiftID != 0;

    if(val)
    {
    this._context.DeleteTypeGift(typeGiftID, typeGift);
    }
    return val;
    }

    public Dictionary<string,string>TypeGiftIsValid(TypeGift typeGift)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (typeGift != null){
    
    if (typeGift.TypeGiftID == 0)
    {
    isVal.Add("TypeGiftID", "Type Gift ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(typeGift.TypeGiftName))
    {
    isVal.Add("TypeGiftName", "Type Gift Name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("typeGift", "typeGift cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  