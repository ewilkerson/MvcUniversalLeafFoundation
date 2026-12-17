
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IViewMatchingGiftBL
    {

    #region IViewMatchingGiftBL

    IEnumerable<ViewMatchingGift>GetViewMatchingGifts(int userInfoID);

    IEnumerable<MatchingGiftApprove> GetViewMatchingGiftApprovesById(int matchingGiftID);

    IEnumerable<MatchingGiftLog> GetViewMatchingGiftLogsById(int matchingGiftID);

    IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID);

    ViewMatchingGift GetViewMatchingGiftById(int matchingGiftID);

    bool InsertViewMatchingGift(ViewMatchingGift viewMatchingGift);

    bool UpdateViewMatchingGift(ViewMatchingGift viewMatchingGift);

    bool SignedUnsignedUpdateViewMatchingGift(ViewMatchingGift viewMatchingGift);

    bool ApproveCompeteRejectRevokeViewMatchingGift(ViewMatchingGift viewMatchingGift, string noteMessage);

    bool DeleteViewMatchingGift(int matchingGiftID,ViewMatchingGift viewMatchingGift);

    Dictionary<string,string> ViewMatchingGiftIsValid(ViewMatchingGift viewMatchingGift);

    #endregion
    }
  

    }
  