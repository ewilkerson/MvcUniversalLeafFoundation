
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    public partial class MatchingGiftApprove : BaseObject
    {
    #region Properties
    private int _matchingGiftApproveID;
/// <summary>
///MatchingGiftApproveID
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Matching Gift Approve ID")]

public int MatchingGiftApproveID {
get {return _matchingGiftApproveID;}
set{ _matchingGiftApproveID = value;}
}

private int _matchingGiftID;
/// <summary>
///MatchingGiftID
/// </summary>
[Required(ErrorMessage = "This Matching Gift ID is required.")]
[DisplayName("Matching Gift ID")]
[Range(1, int.MaxValue, ErrorMessage="Matching Gift ID cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int MatchingGiftID {
get {return _matchingGiftID;}
set{ _matchingGiftID = value;}
}

private int _userInfoID;
/// <summary>
///UserInfoID
/// </summary>
[Required(ErrorMessage = "This User Info ID is required.")]
[DisplayName("User Info ID")]
[Range(1, int.MaxValue, ErrorMessage="User Info ID cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int UserInfoID {
get {return _userInfoID;}
set{ _userInfoID = value;}
}

private string _userInfoJobTitle;
/// <summary>
///UserInfoJobTitle
/// </summary>
[Required(ErrorMessage = "This User Info Job Title is required.")]
[DisplayName("User Info Job Title")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="User Info Job Title cannot be null or empty or only have white space or 50 characters maximum.")]
public string UserInfoJobTitle {
get {return _userInfoJobTitle;}
set{ _userInfoJobTitle = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public MatchingGiftApprove():base()
    {
    _matchingGiftApproveID = 0;
_matchingGiftID = 0;
_userInfoID = 0;
_userInfoJobTitle = string.Empty;

    }
    #endregion

    }
    }
  