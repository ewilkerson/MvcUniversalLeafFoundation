
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    public partial class TypeGift : BaseObject
    {
    #region Properties
    private int _typeGiftID;
/// <summary>
///TypeGiftID
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Type Gift ID")]

public int TypeGiftID {
get {return _typeGiftID;}
set{ _typeGiftID = value;}
}

private string _typeGiftName;
/// <summary>
///TypeGiftName
/// </summary>
[Required(ErrorMessage = "This Type Gift Name is required.")]
[DisplayName("Type Gift Name")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 0, ErrorMessage="Type Gift Name cannot be 50 characters maximum.")]
public string TypeGiftName {
get {return _typeGiftName;}
set{ _typeGiftName = value;}
}

private bool _typeGiftActiveYesNo;
/// <summary>
///TypeGiftActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Type Gift Active Yes No is required.")]
[DisplayName("Type Gift Active Yes No")]

public bool TypeGiftActiveYesNo {
get {return _typeGiftActiveYesNo;}
set{ _typeGiftActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public TypeGift():base()
    {
    _typeGiftID = 0;
_typeGiftName = string.Empty;
_typeGiftActiveYesNo = false;

    }
    #endregion

    }
    }
  