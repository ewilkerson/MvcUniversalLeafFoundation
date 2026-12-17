
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    public partial class RecipientsCategory : BaseObject
    {
    #region Properties
    private int _recipientsCategoryId;
/// <summary>
///RecipientsCategoryId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Recipients Category Id")]

public int RecipientsCategoryId {
get {return _recipientsCategoryId;}
set{ _recipientsCategoryId = value;}
}

private string _recipientsCategoryNumber;
/// <summary>
///RecipientsCategoryNumber
/// </summary>
[Required(ErrorMessage = "This Recipients Category Number is required.")]
[DisplayName("Recipients Category Number")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Recipients Category Number cannot be null or empty or only have white space or 50 characters maximum.")]
public string RecipientsCategoryNumber {
get {return _recipientsCategoryNumber;}
set{ _recipientsCategoryNumber = value;}
}

private string _recipientsCategoryName;
/// <summary>
///RecipientsCategoryName
/// </summary>
[Required(ErrorMessage = "This Recipients Category Name is required.")]
[DisplayName("Recipients Category Name")]
[DataType(DataType.MultilineText)]
[StringLength(100, MinimumLength = 1, ErrorMessage="Recipients Category Name cannot be null or empty or only have white space or 100 characters maximum.")]
public string RecipientsCategoryName {
get {return _recipientsCategoryName;}
set{ _recipientsCategoryName = value;}
}

private bool _recipientsCategoryActiveYesNo;
/// <summary>
///RecipientsCategoryActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Recipients Category Active Yes No is required.")]
[DisplayName("Recipients Category Active Yes No")]

public bool RecipientsCategoryActiveYesNo {
get {return _recipientsCategoryActiveYesNo;}
set{ _recipientsCategoryActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public RecipientsCategory():base()
    {
    _recipientsCategoryId = 0;
_recipientsCategoryNumber = string.Empty;
_recipientsCategoryName = string.Empty;
_recipientsCategoryActiveYesNo = false;

    }
    #endregion

    }
    }
  