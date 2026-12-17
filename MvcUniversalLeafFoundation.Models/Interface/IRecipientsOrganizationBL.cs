
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IRecipientsOrganizationBL
    {

    #region IRecipientsOrganizationBL

    IEnumerable<RecipientsOrganization>GetRecipientsOrganizations();

    RecipientsOrganization GetRecipientsOrganizationById(int recipientsOrganizationId);

    bool InsertRecipientsOrganization(RecipientsOrganization recipientsOrganization);

    bool UpdateRecipientsOrganization(RecipientsOrganization recipientsOrganization);

    bool DeleteRecipientsOrganization(int recipientsOrganizationId,RecipientsOrganization recipientsOrganization);

    Dictionary<string,string> RecipientsOrganizationIsValid(RecipientsOrganization recipientsOrganization);

    #endregion
    }
  

    }
  