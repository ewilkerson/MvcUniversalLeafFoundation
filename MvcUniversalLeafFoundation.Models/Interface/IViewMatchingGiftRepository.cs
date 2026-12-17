
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IViewMatchingGiftRepository
    {

    #region IViewMatchingGiftRepository

    IEnumerable<ViewMatchingGift>GetViewMatchingGifts(int userInfoID);

    IEnumerable<MatchingGiftApprove> GetViewMatchingGiftApprovesById(int matchingGiftID);

    IEnumerable<MatchingGiftLog> GetViewMatchingGiftLogsById(int matchingGiftID);

    IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID);

    ViewMatchingGift GetViewMatchingGiftById(int matchingGiftID);

    ViewMatchingGift InsertViewMatchingGift(ViewMatchingGift viewMatchingGift);

    ViewMatchingGift UpdateViewMatchingGift(ViewMatchingGift viewMatchingGift);

    ViewMatchingGift SignedUnsignedUpdateViewMatchingGift(ViewMatchingGift viewMatchingGift);

    ViewMatchingGift ApproveCompeteRejectRevokeViewMatchingGift(ViewMatchingGift viewMatchingGift, string noteMessage);

    ViewMatchingGift DeleteViewMatchingGift(int matchingGiftID,ViewMatchingGift viewMatchingGift);

    #endregion
    }
  

    }
  