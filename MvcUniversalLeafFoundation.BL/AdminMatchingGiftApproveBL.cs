
    using System;
    using System.Collections.Generic;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.BL
    {

    
    public partial class AdminMatchingGiftApproveBL:IMatchingGiftApproveBL
    {

    #region AdminMatchingGiftApproveBL

    private readonly IMatchingGiftApproveRepository _context;

    public AdminMatchingGiftApproveBL(IMatchingGiftApproveRepository context)
    {
    this._context = context;
    }

    public IEnumerable<MatchingGiftApprove>
    GetMatchingGiftApproves()
    {
    return this._context.GetMatchingGiftApproves();
    }

    public MatchingGiftApprove GetMatchingGiftApproveById(int matchingGiftApproveID)
    {
    return this._context.GetMatchingGiftApproveById(matchingGiftApproveID);
    }

    public bool InsertMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove)
    {

    Dictionary<string, string> isVal = MatchingGiftApproveIsValid(matchingGiftApprove);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertMatchingGiftApprove(matchingGiftApprove);
    }
    return val;
    }

    public bool UpdateMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove)
    {
    Dictionary<string, string> isVal = MatchingGiftApproveIsValid(matchingGiftApprove);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateMatchingGiftApprove(matchingGiftApprove);
    }
    return val;
    }

    public bool DeleteMatchingGiftApprove(int matchingGiftApproveID, MatchingGiftApprove matchingGiftApprove)
    {

    bool val = matchingGiftApproveID != 0;

    if(val)
    {
    this._context.DeleteMatchingGiftApprove(matchingGiftApproveID, matchingGiftApprove);
    }
    return val;
    }

    public Dictionary<string,string>MatchingGiftApproveIsValid(MatchingGiftApprove matchingGiftApprove)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (matchingGiftApprove != null){
    
    if (matchingGiftApprove.MatchingGiftApproveID == 0)
    {
    isVal.Add("MatchingGiftApproveID", "Matching Gift Approve ID cannot be zero.");
    }
  

    if (matchingGiftApprove.MatchingGiftID == 0)
    {
    isVal.Add("MatchingGiftID", "Matching Gift ID cannot be zero.");
    }
  

    if (matchingGiftApprove.UserInfoID == 0)
    {
    isVal.Add("UserInfoID", "User Info ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(matchingGiftApprove.UserInfoJobTitle))
    {
    isVal.Add("UserInfoJobTitle", "User Info Job Title cannot be null or empty or only have white space.");
    }
  

    } else
    {
    isVal.Add("matchingGiftApprove", "matchingGiftApprove cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  