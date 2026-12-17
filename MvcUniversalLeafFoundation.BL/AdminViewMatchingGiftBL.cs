
    using System;
    using System.Collections.Generic;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.BL
    {

    
    public partial class AdminViewMatchingGiftBL:IViewMatchingGiftBL
    {

    #region AdminViewMatchingGiftBL

    private readonly IViewMatchingGiftRepository _context;

    public AdminViewMatchingGiftBL(IViewMatchingGiftRepository context)
    {
    this._context = context;
    }

    public IEnumerable<ViewMatchingGift>
    GetViewMatchingGifts(int userInfoID)
    {
    return this._context.GetViewMatchingGifts(userInfoID);
    }

    public IEnumerable<MatchingGiftApprove> GetViewMatchingGiftApprovesById(int matchingGiftID)
    {
    return this._context.GetViewMatchingGiftApprovesById(matchingGiftID);
    }

    public  IEnumerable<MatchingGiftLog> GetViewMatchingGiftLogsById(int matchingGiftID)
    {
    return this._context.GetViewMatchingGiftLogsById(matchingGiftID);
    }

    public IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID)
    {
    return this._context.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
    }

    public ViewMatchingGift GetViewMatchingGiftById(int matchingGiftID)
    {
    return this._context.GetViewMatchingGiftById(matchingGiftID);
    }

    public bool InsertViewMatchingGift(ViewMatchingGift viewMatchingGift)
    {

    bool val = true;
    if(val)
    {
    this._context.InsertViewMatchingGift(viewMatchingGift);
    }
    return val;
    }

    public bool UpdateViewMatchingGift(ViewMatchingGift viewMatchingGift)
    {

    bool val = true;
    if(val)
    {
    this._context.UpdateViewMatchingGift(viewMatchingGift);
    }
    return val;
    }

    public  bool SignedUnsignedUpdateViewMatchingGift(ViewMatchingGift viewMatchingGift)
    {
    Dictionary<string, string> isVal = ViewMatchingGiftIsValid(viewMatchingGift);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.SignedUnsignedUpdateViewMatchingGift(viewMatchingGift);
    }
    return val;
    }

    public  bool ApproveCompeteRejectRevokeViewMatchingGift(ViewMatchingGift viewMatchingGift, string noteMessage)
    {
    Dictionary<string, string> isVal = ViewMatchingGiftIsValid(viewMatchingGift);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.ApproveCompeteRejectRevokeViewMatchingGift(viewMatchingGift, noteMessage);
    }
    return val;
    }


    public bool DeleteViewMatchingGift(int matchingGiftID, ViewMatchingGift viewMatchingGift)
    {
    bool val = matchingGiftID != 0;

    if(val)
    {
    this._context.DeleteViewMatchingGift(matchingGiftID, viewMatchingGift);
    }
    return val;
    }

    public Dictionary<string,string>ViewMatchingGiftIsValid(ViewMatchingGift viewMatchingGift)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (viewMatchingGift != null){
    
    if (viewMatchingGift.MatchingGiftID == 0)
    {
    isVal.Add("MatchingGiftID", "Matching Gift ID cannot be zero.");
    }
  

    if (viewMatchingGift.MatchingGiftUserInfoStatusID == 0)
    {
    isVal.Add("MatchingGiftUserInfoStatusID", "Matching Gift User Info Status ID cannot be zero.");
    }
  

    if (viewMatchingGift.MatchingGiftUserInfoCompanyID == 0)
    {
    isVal.Add("MatchingGiftUserInfoCompanyID", "Matching Gift User Info Company ID cannot be zero.");
    }
  

    if (viewMatchingGift.DonorEmployeeID == 0)
    {
    isVal.Add("DonorEmployeeID", "Donor Employee ID cannot be zero.");
    }
  


    if (viewMatchingGift.DonorAmountGift == 0)
    {
    isVal.Add("DonorAmountGift", "Donor Amount Gift cannot be zero.");
    }
  

    if (viewMatchingGift.DonorAmountMatched == 0)
    {
    isVal.Add("DonorAmountMatched", "Donor Amount Matched cannot be zero.");
    }
  

    if (viewMatchingGift.DonorTypeGiftID == 0)
    {
    isVal.Add("DonorTypeGiftID", "Donor Type Gift ID cannot be zero.");
    }
  

    if (viewMatchingGift.DonorOrganizationID == 0)
    {
    isVal.Add("DonorOrganizationID", "Donor Organization ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(viewMatchingGift.DonorRestrictionPurpose))
    {
    isVal.Add("DonorRestrictionPurpose", "Donor Restriction Purpose cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(viewMatchingGift.DonorStock))
    {
    isVal.Add("DonorStock", "Donor Stock cannot be null or empty or only have white space.");
    }
  


    if (string.IsNullOrWhiteSpace(viewMatchingGift.DonorFamilyRelationship))
    {
    isVal.Add("DonorFamilyRelationship", "Donor Family Relationship cannot be null or empty or only have white space.");
    }
  

    if (viewMatchingGift.RecipientsOrganizationID == 0)
    {
    isVal.Add("RecipientsOrganizationID", "Recipients Organization ID cannot be zero.");
    }
  

    if (viewMatchingGift.RecipientsIRSCodeID == 0)
    {
    isVal.Add("RecipientsIRSCodeID", "Recipients IRS Code ID cannot be zero.");
    }
  


    if (viewMatchingGift.RecipientsAmountGift == 0)
    {
    isVal.Add("RecipientsAmountGift", "Recipients Amount Gift cannot be zero.");
    }
  

    if (viewMatchingGift.RecipientsAmountTaxDeductible == 0)
    {
    isVal.Add("RecipientsAmountTaxDeductible", "Recipients Amount Tax Deductible cannot be zero.");
    }
  



    } else
    {
    isVal.Add("viewMatchingGift", "viewMatchingGift cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  