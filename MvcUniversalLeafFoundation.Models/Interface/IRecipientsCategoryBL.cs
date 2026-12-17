
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IRecipientsCategoryBL
    {

    #region IRecipientsCategoryBL

    IEnumerable<RecipientsCategory>GetRecipientsCategorys();

    RecipientsCategory GetRecipientsCategoryById(int recipientsCategoryId);

    bool InsertRecipientsCategory(RecipientsCategory recipientsCategory);

    bool UpdateRecipientsCategory(RecipientsCategory recipientsCategory);

    bool DeleteRecipientsCategory(int recipientsCategoryId,RecipientsCategory recipientsCategory);

    Dictionary<string,string> RecipientsCategoryIsValid(RecipientsCategory recipientsCategory);

    #endregion
    }
  

    }
  