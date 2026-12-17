
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcUniversalLeafFoundation.Models;

    namespace MvcUniversalLeafFoundation.Web.Areas.Admin.Models
    {
    public partial class MatchingGiftLogViewModel
    {
    #region Properties
    private int _matchingGiftLogID;
/// <summary>
///MatchingGiftLogID
/// </summary>
[HiddenInput(DisplayValue = false)]
[DisplayName("Matching Gift Log ID")]

public int MatchingGiftLogID {
get {return _matchingGiftLogID;}
set{ _matchingGiftLogID = value;}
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

private string _logMessage;
/// <summary>
///LogMessage
/// </summary>
[Required(ErrorMessage = "This Log Message is required.")]
[DisplayName("Log Message")]
[DataType(DataType.MultilineText)]
[StringLength(2000, MinimumLength = 1, ErrorMessage="Log Message cannot be null or empty or only have white space or 2000 characters maximum.")]
public string LogMessage {
get {return _logMessage;}
set{ _logMessage = value;}
}



    #endregion

    }
    }
  