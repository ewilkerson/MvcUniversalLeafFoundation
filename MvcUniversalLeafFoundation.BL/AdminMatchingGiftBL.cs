
    using System;
    using System.Collections.Generic;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.BL
    {

    
    public partial class AdminMatchingGiftBL:IMatchingGiftBL
    {

    #region AdminMatchingGiftBL

    private readonly IMatchingGiftRepository _context;

    public AdminMatchingGiftBL(IMatchingGiftRepository context)
    {
    this._context = context;
    }

    public IEnumerable<MatchingGift>
    GetMatchingGifts()
    {
    return this._context.GetMatchingGifts();
    }

    public MatchingGift GetMatchingGiftById(int matchingGiftID)
    {
    return this._context.GetMatchingGiftById(matchingGiftID);
    }

    public bool InsertMatchingGift(MatchingGift matchingGift)
    {

    Dictionary<string, string> isVal = MatchingGiftIsValid(matchingGift);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertMatchingGift(matchingGift);
    }
    return val;
    }

    public bool UpdateMatchingGift(MatchingGift matchingGift)
    {
    Dictionary<string, string> isVal = MatchingGiftIsValid(matchingGift);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateMatchingGift(matchingGift);
    }
    return val;
    }

    public bool DeleteMatchingGift(int matchingGiftID, MatchingGift matchingGift)
    {

    bool val = matchingGiftID != 0;

    if(val)
    {
    this._context.DeleteMatchingGift(matchingGiftID, matchingGift);
    }
    return val;
    }

    public Dictionary<string,string>MatchingGiftIsValid(MatchingGift matchingGift)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (matchingGift != null){
    
    if (matchingGift.MatchingGiftID == 0)
    {
    isVal.Add("MatchingGiftID", "Matching Gift ID cannot be zero.");
    }
  

    if (matchingGift.MatchingGiftUserInfoStatusID == 0)
    {
    isVal.Add("MatchingGiftUserInfoStatusID", "Matching Gift User Info Status ID cannot be zero.");
    }
  

    if (matchingGift.MatchingGiftUserInfoCompanyID == 0)
    {
    isVal.Add("MatchingGiftUserInfoCompanyID", "Matching Gift User Info Company ID cannot be zero.");
    }
  

    if (matchingGift.DonorEmployeeID == 0)
    {
    isVal.Add("DonorEmployeeID", "Donor Employee ID cannot be zero.");
    }
  


    if (matchingGift.DonorAmountGift == 0)
    {
    isVal.Add("DonorAmountGift", "Donor Amount Gift cannot be zero.");
    }
  

    if (matchingGift.DonorAmountMatched == 0)
    {
    isVal.Add("DonorAmountMatched", "Donor Amount Matched cannot be zero.");
    }
  

    if (matchingGift.DonorTypeGiftID == 0)
    {
    isVal.Add("DonorTypeGiftID", "Donor Type Gift ID cannot be zero.");
    }
  

    if (matchingGift.DonorOrganizationID == 0)
    {
    isVal.Add("DonorOrganizationID", "Donor Organization ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(matchingGift.DonorRestrictionPurpose))
    {
    isVal.Add("DonorRestrictionPurpose", "Donor Restriction Purpose cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(matchingGift.DonorStock))
    {
    isVal.Add("DonorStock", "Donor Stock cannot be null or empty or only have white space.");
    }
  


    if (string.IsNullOrWhiteSpace(matchingGift.DonorFamilyRelationship))
    {
    isVal.Add("DonorFamilyRelationship", "Donor Family Relationship cannot be null or empty or only have white space.");
    }
  

    if (matchingGift.RecipientsOrganizationID == 0)
    {
    isVal.Add("RecipientsOrganizationID", "Recipients Organization ID cannot be zero.");
    }
  

    if (matchingGift.RecipientsIRSCodeID == 0)
    {
    isVal.Add("RecipientsIRSCodeID", "Recipients IRS Code ID cannot be zero.");
    }
  


    if (matchingGift.RecipientsAmountGift == 0)
    {
    isVal.Add("RecipientsAmountGift", "Recipients Amount Gift cannot be zero.");
    }
  

    if (matchingGift.RecipientsAmountTaxDeductible == 0)
    {
    isVal.Add("RecipientsAmountTaxDeductible", "Recipients Amount Tax Deductible cannot be zero.");
    }
  




    } else
    {
    isVal.Add("matchingGift", "matchingGift cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  