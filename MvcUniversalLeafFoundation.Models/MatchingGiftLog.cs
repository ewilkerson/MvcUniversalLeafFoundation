
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    public partial class MatchingGiftLog : BaseObject
    {
    #region Properties
    private int _matchingGiftLogID;
/// <summary>
///MatchingGiftLogID
/// </summary>
[ScaffoldColumn(false)]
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

    #region Constants
    
    #endregion

    #region Instance Methods
    public MatchingGiftLog():base()
    {
    _matchingGiftLogID = 0;
_matchingGiftID = 0;
_logMessage = string.Empty;

    }
    #endregion

    }
    }
  