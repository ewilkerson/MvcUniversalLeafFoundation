
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    public partial class RecipientsOrganization : BaseObject
    {
    #region Properties
    private int _recipientsOrganizationId;
/// <summary>
///RecipientsOrganizationId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Recipients Organization Id")]

public int RecipientsOrganizationId {
get {return _recipientsOrganizationId;}
set{ _recipientsOrganizationId = value;}
}

private int _recipientsCategoryId;
/// <summary>
///RecipientsCategoryId
/// </summary>
[Required(ErrorMessage = "This Recipients Category Id is required.")]
[DisplayName("Recipients Category Id")]
[Range(1, int.MaxValue, ErrorMessage="Recipients Category Id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int RecipientsCategoryId {
get {return _recipientsCategoryId;}
set{ _recipientsCategoryId = value;}
}

private string _recipientsEIN;
/// <summary>
///RecipientsEIN
/// </summary>
[Required(ErrorMessage = "This Recipients EIN is required.")]
[DisplayName("Recipients EIN")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Recipients EIN cannot be null or empty or only have white space or 50 characters maximum.")]
public string RecipientsEIN {
get {return _recipientsEIN;}
set{ _recipientsEIN = value;}
}

private string _recipientsOrganizationName;
/// <summary>
///RecipientsOrganizationName
/// </summary>
[Required(ErrorMessage = "This Recipients Organization Name is required.")]
[DisplayName("Recipients Organization Name")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Recipients Organization Name cannot be null or empty or only have white space or 50 characters maximum.")]
public string RecipientsOrganizationName {
get {return _recipientsOrganizationName;}
set{ _recipientsOrganizationName = value;}
}

private string _recipientsAddress1;
/// <summary>
///RecipientsAddress1
/// </summary>
[Required(ErrorMessage = "This Recipients Address1 is required.")]
[DisplayName("Recipients Address1")]
[DataType(DataType.Text)]
[StringLength(60, MinimumLength = 1, ErrorMessage="Recipients Address1 cannot be null or empty or only have white space or 60 characters maximum.")]
public string RecipientsAddress1 {
get {return _recipientsAddress1;}
set{ _recipientsAddress1 = value;}
}

private string _recipientsAddress2;
/// <summary>
///RecipientsAddress2
/// </summary>
[Required(ErrorMessage = "This Recipients Address2 is required.")]
[DisplayName("Recipients Address2")]
[DataType(DataType.Text)]
[StringLength(60, MinimumLength = 1, ErrorMessage="Recipients Address2 cannot be null or empty or only have white space or 60 characters maximum.")]
public string RecipientsAddress2 {
get {return _recipientsAddress2;}
set{ _recipientsAddress2 = value;}
}

private string _recipientsCityStateZip;
/// <summary>
///RecipientsCityStateZip
/// </summary>
[Required(ErrorMessage = "This Recipients City State Zip is required.")]
[DisplayName("Recipients City State Zip")]
[DataType(DataType.Text)]
[StringLength(60, MinimumLength = 1, ErrorMessage="Recipients City State Zip cannot be null or empty or only have white space or 60 characters maximum.")]
public string RecipientsCityStateZip {
get {return _recipientsCityStateZip;}
set{ _recipientsCityStateZip = value;}
}

private string _recipientsTelephone;
/// <summary>
///RecipientsTelephone
/// </summary>
[Required(ErrorMessage = "This Recipients Telephone is required.")]
[DisplayName("Recipients Telephone")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="Recipients Telephone cannot be null or empty or only have white space or 50 characters maximum.")]
public string RecipientsTelephone {
get {return _recipientsTelephone;}
set{ _recipientsTelephone = value;}
}

private string _recipientsEmailAddress;
/// <summary>
///RecipientsEmailAddress
/// </summary>
[Required(ErrorMessage = "This Recipients Email Address is required.")]
[DisplayName("Recipients Email Address")]
[DataType(DataType.EmailAddress)]
[EmailAddress]
[RegularExpression(@"^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{{|}}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$", ErrorMessage="Recipients Email Address cannot be 50 characters maximum.")]
[StringLength(50, MinimumLength = 1, ErrorMessage="Recipients Email Address cannot be null or empty or only have white space or 50 characters maximum.")]
public string RecipientsEmailAddress {
get {return _recipientsEmailAddress;}
set{ _recipientsEmailAddress = value;}
}

private string _recipientsWebsiteAddress;
/// <summary>
///RecipientsWebsiteAddress
/// </summary>
[Required(ErrorMessage = "This Recipients Website Address is required.")]
[DisplayName("Recipients Website Address")]
[DataType(DataType.Url)]
[Url]
[RegularExpression(@"^(http|ftp|https)://[\w-]+(\.[\w-]+)+([\w.,@?^=%&:/~+#-]*[\w@?^=%&/~+#-])?$", ErrorMessage="Recipients Website Address cannot be 50 characters maximum.")]
[StringLength(50, MinimumLength = 1, ErrorMessage="Recipients Website Address cannot be null or empty or only have white space or 50 characters maximum.")]
public string RecipientsWebsiteAddress {
get {return _recipientsWebsiteAddress;}
set{ _recipientsWebsiteAddress = value;}
}

private bool _recipientsOrganizationActiveYesNo;
/// <summary>
///RecipientsOrganizationActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Recipients Organization Active Yes No is required.")]
[DisplayName("Recipients Organization Active Yes No")]

public bool RecipientsOrganizationActiveYesNo {
get {return _recipientsOrganizationActiveYesNo;}
set{ _recipientsOrganizationActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public RecipientsOrganization():base()
    {
    _recipientsOrganizationId = 0;
_recipientsCategoryId = 0;
_recipientsEIN = string.Empty;
_recipientsOrganizationName = string.Empty;
_recipientsAddress1 = string.Empty;
_recipientsAddress2 = string.Empty;
_recipientsCityStateZip = string.Empty;
_recipientsTelephone = string.Empty;
_recipientsEmailAddress = string.Empty;
_recipientsWebsiteAddress = string.Empty;
_recipientsOrganizationActiveYesNo = false;

    }
    #endregion

    }
    }
  