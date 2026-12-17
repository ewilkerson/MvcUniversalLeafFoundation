
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    public partial class IRSCode : BaseObject
    {
    #region Properties
    private int _iRSCodeID;
/// <summary>
///IRSCodeID
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("IRS Code ID")]

public int IRSCodeID {
get {return _iRSCodeID;}
set{ _iRSCodeID = value;}
}

private string _iRSCodeName;
/// <summary>
///IRSCodeName
/// </summary>
[Required(ErrorMessage = "This IRS Code Name is required.")]
[DisplayName("IRS Code Name")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="IRS Code Name cannot be null or empty or only have white space or 50 characters maximum.")]
public string IRSCodeName {
get {return _iRSCodeName;}
set{ _iRSCodeName = value;}
}

private bool _iRSCodeActiveYesNo;
/// <summary>
///IRSCodeActiveYesNo
/// </summary>
[Required(ErrorMessage = "This IRS Code Active Yes No is required.")]
[DisplayName("IRS Code Active Yes No")]

public bool IRSCodeActiveYesNo {
get {return _iRSCodeActiveYesNo;}
set{ _iRSCodeActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public IRSCode():base()
    {
    _iRSCodeID = 0;
_iRSCodeName = string.Empty;
_iRSCodeActiveYesNo = false;

    }
    #endregion

    }
    }
  