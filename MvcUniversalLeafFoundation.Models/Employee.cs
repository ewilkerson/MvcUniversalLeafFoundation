
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    public partial class Employee : BaseObject
    {
    #region Properties
    private int _employeeID;
/// <summary>
///EmployeeID
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Employee ID")]

public int EmployeeID {
get {return _employeeID;}
set{ _employeeID = value;}
}

private string _employeeFullName;
/// <summary>
///EmployeeFullName
/// </summary>
[Required(ErrorMessage = "This Employee Full Name is required.")]
[DisplayName("Employee Full Name")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Employee Full Name cannot be null or empty or only have white space or 50 characters maximum.")]
public string EmployeeFullName {
get {return _employeeFullName;}
set{ _employeeFullName = value;}
}

private string _employeeHomeAddress;
/// <summary>
///EmployeeHomeAddress
/// </summary>
[Required(ErrorMessage = "This Employee Home Address is required.")]
[DisplayName("Employee Home Address")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Employee Home Address cannot be null or empty or only have white space or 50 characters maximum.")]
public string EmployeeHomeAddress {
get {return _employeeHomeAddress;}
set{ _employeeHomeAddress = value;}
}

private string _employeeCityStateZip;
/// <summary>
///EmployeeCityStateZip
/// </summary>
[Required(ErrorMessage = "This Employee City State Zip is required.")]
[DisplayName("Employee City State Zip")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Employee City State Zip cannot be null or empty or only have white space or 50 characters maximum.")]
public string EmployeeCityStateZip {
get {return _employeeCityStateZip;}
set{ _employeeCityStateZip = value;}
}

private string _employeeEmailAddress;
/// <summary>
///EmployeeEmailAddress
/// </summary>
[Required(ErrorMessage = "This Employee Email Address is required.")]
[DisplayName("Employee Email Address")]
[DataType(DataType.EmailAddress)]
[EmailAddress]
[RegularExpression(@"^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{{|}}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$", ErrorMessage="Employee Email Address cannot be 50 characters maximum.")]
[StringLength(50, MinimumLength = 1, ErrorMessage="Employee Email Address cannot be null or empty or only have white space or 50 characters maximum.")]
public string EmployeeEmailAddress {
get {return _employeeEmailAddress;}
set{ _employeeEmailAddress = value;}
}

private bool _employeeActiveYesNo;
/// <summary>
///EmployeeActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Employee Active Yes No is required.")]
[DisplayName("Employee Active Yes No")]

public bool EmployeeActiveYesNo {
get {return _employeeActiveYesNo;}
set{ _employeeActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public Employee():base()
    {
    _employeeID = 0;
_employeeFullName = string.Empty;
_employeeHomeAddress = string.Empty;
_employeeCityStateZip = string.Empty;
_employeeEmailAddress = string.Empty;
_employeeActiveYesNo = false;

    }
    #endregion

    }
    }
  