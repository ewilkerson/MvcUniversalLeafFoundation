
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcUniversalLeafFoundation.Models;

    namespace MvcUniversalLeafFoundation.Web.Areas.Admin.Models
    {
    public partial class TypeGiftViewModel
    {
    #region Properties
    private int _typeGiftID;
/// <summary>
///TypeGiftID
/// </summary>
[HiddenInput(DisplayValue = false)]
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

    }
    }
  