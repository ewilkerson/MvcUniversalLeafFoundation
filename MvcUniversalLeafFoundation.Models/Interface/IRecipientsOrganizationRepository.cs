
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IRecipientsOrganizationRepository
    {

    #region IRecipientsOrganizationRepository

    IEnumerable<RecipientsOrganization>GetRecipientsOrganizations();

    RecipientsOrganization GetRecipientsOrganizationById(int recipientsOrganizationId);

    RecipientsOrganization InsertRecipientsOrganization(RecipientsOrganization recipientsOrganization);

    RecipientsOrganization UpdateRecipientsOrganization(RecipientsOrganization recipientsOrganization);

    RecipientsOrganization DeleteRecipientsOrganization(int recipientsOrganizationId,RecipientsOrganization recipientsOrganization);

    #endregion
    }
  

    }
  