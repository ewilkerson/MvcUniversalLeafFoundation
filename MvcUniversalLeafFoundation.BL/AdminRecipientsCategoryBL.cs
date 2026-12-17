
    using System;
    using System.Collections.Generic;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.BL
    {

    
    public partial class AdminRecipientsCategoryBL:IRecipientsCategoryBL
    {

    #region AdminRecipientsCategoryBL

    private readonly IRecipientsCategoryRepository _context;

    public AdminRecipientsCategoryBL(IRecipientsCategoryRepository context)
    {
    this._context = context;
    }

    public IEnumerable<RecipientsCategory>
    GetRecipientsCategorys()
    {
    return this._context.GetRecipientsCategorys();
    }

    public RecipientsCategory GetRecipientsCategoryById(int recipientsCategoryId)
    {
    return this._context.GetRecipientsCategoryById(recipientsCategoryId);
    }

    public bool InsertRecipientsCategory(RecipientsCategory recipientsCategory)
    {

    Dictionary<string, string> isVal = RecipientsCategoryIsValid(recipientsCategory);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertRecipientsCategory(recipientsCategory);
    }
    return val;
    }

    public bool UpdateRecipientsCategory(RecipientsCategory recipientsCategory)
    {
    Dictionary<string, string> isVal = RecipientsCategoryIsValid(recipientsCategory);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateRecipientsCategory(recipientsCategory);
    }
    return val;
    }

    public bool DeleteRecipientsCategory(int recipientsCategoryId, RecipientsCategory recipientsCategory)
    {

    bool val = recipientsCategoryId != 0;

    if(val)
    {
    this._context.DeleteRecipientsCategory(recipientsCategoryId, recipientsCategory);
    }
    return val;
    }

    public Dictionary<string,string>RecipientsCategoryIsValid(RecipientsCategory recipientsCategory)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (recipientsCategory != null){
    
    if (recipientsCategory.RecipientsCategoryId == 0)
    {
    isVal.Add("RecipientsCategoryId", "Recipients Category Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsCategory.RecipientsCategoryNumber))
    {
    isVal.Add("RecipientsCategoryNumber", "Recipients Category Number cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsCategory.RecipientsCategoryName))
    {
    isVal.Add("RecipientsCategoryName", "Recipients Category Name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("recipientsCategory", "recipientsCategory cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  