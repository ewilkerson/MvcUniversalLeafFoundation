
    using System;
    using System.Collections.Generic;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.BL
    {

    
    public partial class AdminRecipientsOrganizationBL:IRecipientsOrganizationBL
    {

    #region AdminRecipientsOrganizationBL

    private readonly IRecipientsOrganizationRepository _context;

    public AdminRecipientsOrganizationBL(IRecipientsOrganizationRepository context)
    {
    this._context = context;
    }

    public IEnumerable<RecipientsOrganization>
    GetRecipientsOrganizations()
    {
    return this._context.GetRecipientsOrganizations();
    }

    public RecipientsOrganization GetRecipientsOrganizationById(int recipientsOrganizationId)
    {
    return this._context.GetRecipientsOrganizationById(recipientsOrganizationId);
    }

    public bool InsertRecipientsOrganization(RecipientsOrganization recipientsOrganization)
    {

    Dictionary<string, string> isVal = RecipientsOrganizationIsValid(recipientsOrganization);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertRecipientsOrganization(recipientsOrganization);
    }
    return val;
    }

    public bool UpdateRecipientsOrganization(RecipientsOrganization recipientsOrganization)
    {
    Dictionary<string, string> isVal = RecipientsOrganizationIsValid(recipientsOrganization);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateRecipientsOrganization(recipientsOrganization);
    }
    return val;
    }

    public bool DeleteRecipientsOrganization(int recipientsOrganizationId, RecipientsOrganization recipientsOrganization)
    {

    bool val = recipientsOrganizationId != 0;

    if(val)
    {
    this._context.DeleteRecipientsOrganization(recipientsOrganizationId, recipientsOrganization);
    }
    return val;
    }

    public Dictionary<string,string>RecipientsOrganizationIsValid(RecipientsOrganization recipientsOrganization)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (recipientsOrganization != null){
    
    if (recipientsOrganization.RecipientsOrganizationId == 0)
    {
    isVal.Add("RecipientsOrganizationId", "Recipients Organization Id cannot be zero.");
    }
  

    if (recipientsOrganization.RecipientsCategoryId == 0)
    {
    isVal.Add("RecipientsCategoryId", "Recipients Category Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsOrganization.RecipientsEIN))
    {
    isVal.Add("RecipientsEIN", "Recipients EIN cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsOrganization.RecipientsOrganizationName))
    {
    isVal.Add("RecipientsOrganizationName", "Recipients Organization Name cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsOrganization.RecipientsAddress1))
    {
    isVal.Add("RecipientsAddress1", "Recipients Address1 cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsOrganization.RecipientsAddress2))
    {
    isVal.Add("RecipientsAddress2", "Recipients Address2 cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsOrganization.RecipientsCityStateZip))
    {
    isVal.Add("RecipientsCityStateZip", "Recipients City State Zip cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsOrganization.RecipientsTelephone))
    {
    isVal.Add("RecipientsTelephone", "Recipients Telephone cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsOrganization.RecipientsEmailAddress))
    {
    isVal.Add("RecipientsEmailAddress", "Recipients Email Address cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(recipientsOrganization.RecipientsWebsiteAddress))
    {
    isVal.Add("RecipientsWebsiteAddress", "Recipients Website Address cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("recipientsOrganization", "recipientsOrganization cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  