
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IRecipientsCategoryRepository
    {

    #region IRecipientsCategoryRepository

    IEnumerable<RecipientsCategory>GetRecipientsCategorys();

    RecipientsCategory GetRecipientsCategoryById(int recipientsCategoryId);

    RecipientsCategory InsertRecipientsCategory(RecipientsCategory recipientsCategory);

    RecipientsCategory UpdateRecipientsCategory(RecipientsCategory recipientsCategory);

    RecipientsCategory DeleteRecipientsCategory(int recipientsCategoryId,RecipientsCategory recipientsCategory);

    #endregion
    }
  

    }
  