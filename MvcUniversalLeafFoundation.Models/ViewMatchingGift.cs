
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace MvcUniversalLeafFoundation.Models
{
    public partial class ViewMatchingGift : BaseObject
    {
        #region Properties
        private int _matchingGiftID;
        /// <summary>
        ///MatchingGiftID
        /// </summary>
        [ScaffoldColumn(false)]
        [DisplayName("Matching Gift ID")]

        public int MatchingGiftID
        {
            get { return _matchingGiftID; }
            set { _matchingGiftID = value; }
        }

        private int _matchingGiftUserInfoStatusID;
        /// <summary>
        ///MatchingGiftUserInfoStatusID
        /// </summary>
        [Required(ErrorMessage = "This Matching Gift User Info Status ID is required.")]
        [DisplayName("Matching Gift User Info Status ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Matching Gift User Info Status ID cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int MatchingGiftUserInfoStatusID
        {
            get { return _matchingGiftUserInfoStatusID; }
            set { _matchingGiftUserInfoStatusID = value; }
        }

        private int _matchingGiftUserInfoCompanyID;
        /// <summary>
        ///MatchingGiftUserInfoCompanyID
        /// </summary>
        [Required(ErrorMessage = "This Matching Gift User Info Company ID is required.")]
        [DisplayName("Matching Gift User Info Company ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Matching Gift User Info Company ID cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int MatchingGiftUserInfoCompanyID
        {
            get { return _matchingGiftUserInfoCompanyID; }
            set { _matchingGiftUserInfoCompanyID = value; }
        }

        private int _donorEmployeeID;
        /// <summary>
        ///DonorEmployeeID
        /// </summary>
        [Required(ErrorMessage = "This Donor Employee ID is required.")]
        [DisplayName("Donor Employee ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Donor Employee ID cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int DonorEmployeeID
        {
            get { return _donorEmployeeID; }
            set { _donorEmployeeID = value; }
        }

        private DateTime _donorDateGift;
        /// <summary>
        ///DonorDateGift
        /// </summary>
        [Required(ErrorMessage = "This Donor Date Gift is required.")]
        [DisplayName("Donor Date Gift")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:M/d/yyyy}")]
        public DateTime DonorDateGift
        {
            get { return _donorDateGift; }
            set { _donorDateGift = value; }
        }

        private decimal _donorAmountGift;
        /// <summary>
        ///DonorAmountGift
        /// </summary>
        [Required(ErrorMessage = "This Donor Amount Gift is required.")]
        [DisplayName("Donor Amount Gift")]
        [Range(.01, double.MaxValue, ErrorMessage = "Donor Amount Gift cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:f}")]
        public decimal DonorAmountGift
        {
            get { return _donorAmountGift; }
            set { _donorAmountGift = value; }
        }

        private decimal _donorAmountMatched;
        /// <summary>
        ///DonorAmountMatched
        /// </summary>
        [Required(ErrorMessage = "This Donor Amount Matched is required.")]
        [DisplayName("Donor Amount Matched")]
        [Range(.01, double.MaxValue, ErrorMessage = "Donor Amount Matched cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:f}")]
        public decimal DonorAmountMatched
        {
            get { return _donorAmountMatched; }
            set { _donorAmountMatched = value; }
        }

        private int _donorTypeGiftID;
        /// <summary>
        ///DonorTypeGiftID
        /// </summary>
        [Required(ErrorMessage = "This Donor Type Gift ID is required.")]
        [DisplayName("Donor Type Gift ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Donor Type Gift ID cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int DonorTypeGiftID
        {
            get { return _donorTypeGiftID; }
            set { _donorTypeGiftID = value; }
        }

        private int _donorOrganizationID;
        /// <summary>
        ///DonorOrganizationID
        /// </summary>
        [Required(ErrorMessage = "This Donor Organization ID is required.")]
        [DisplayName("Donor Organization ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Donor Organization ID cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int DonorOrganizationID
        {
            get { return _donorOrganizationID; }
            set { _donorOrganizationID = value; }
        }

        private string _donorRestrictionPurpose;
        /// <summary>
        ///DonorRestrictionPurpose
        /// </summary>
        [Required(ErrorMessage = "This Donor Restriction Purpose is required.")]
        [DisplayName("Donor Restriction Purpose")]
        [DataType(DataType.Text)]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Donor Restriction Purpose cannot be null or empty or only have white space or 50 characters maximum.")]
        public string DonorRestrictionPurpose
        {
            get { return _donorRestrictionPurpose; }
            set { _donorRestrictionPurpose = value; }
        }

        private string _donorStock;
        /// <summary>
        ///DonorStock
        /// </summary>
        [Required(ErrorMessage = "This Donor Stock is required.")]
        [DisplayName("Donor Stock")]
        [DataType(DataType.Text)]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Donor Stock cannot be null or empty or only have white space or 50 characters maximum.")]
        public string DonorStock
        {
            get { return _donorStock; }
            set { _donorStock = value; }
        }

        private bool _donorFamilyRelationshipYesNo;
        /// <summary>
        ///DonorFamilyRelationshipYesNo
        /// </summary>
        [Required(ErrorMessage = "This Donor Family Relationship Yes No is required.")]
        [DisplayName("Donor Family Relationship Yes No")]

        public bool DonorFamilyRelationshipYesNo
        {
            get { return _donorFamilyRelationshipYesNo; }
            set { _donorFamilyRelationshipYesNo = value; }
        }

        private string _donorFamilyRelationship;
        /// <summary>
        ///DonorFamilyRelationship
        /// </summary>
        [Required(ErrorMessage = "This Donor Family Relationship is required.")]
        [DisplayName("Donor Family Relationship")]
        [DataType(DataType.Text)]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Donor Family Relationship cannot be null or empty or only have white space or 50 characters maximum.")]
        public string DonorFamilyRelationship
        {
            get { return _donorFamilyRelationship; }
            set { _donorFamilyRelationship = value; }
        }

        private int _recipientsOrganizationID;
        /// <summary>
        ///RecipientsOrganizationID
        /// </summary>
        [Required(ErrorMessage = "This Recipients Organization ID is required.")]
        [DisplayName("Recipients Organization ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Recipients Organization ID cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int RecipientsOrganizationID
        {
            get { return _recipientsOrganizationID; }
            set { _recipientsOrganizationID = value; }
        }

        private int _recipientsIRSCodeID;
        /// <summary>
        ///RecipientsIRSCodeID
        /// </summary>
        [Required(ErrorMessage = "This Recipients IRS Code ID is required.")]
        [DisplayName("Recipients IRS Code ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Recipients IRS Code ID cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public int RecipientsIRSCodeID
        {
            get { return _recipientsIRSCodeID; }
            set { _recipientsIRSCodeID = value; }
        }

        private DateTime _recipientsDateGift;
        /// <summary>
        ///RecipientsDateGift
        /// </summary>
        [Required(ErrorMessage = "This Recipients Date Gift is required.")]
        [DisplayName("Recipients Date Gift")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:M/d/yyyy}")]
        public DateTime RecipientsDateGift
        {
            get { return _recipientsDateGift; }
            set { _recipientsDateGift = value; }
        }

        private decimal _recipientsAmountGift;
        /// <summary>
        ///RecipientsAmountGift
        /// </summary>
        [Required(ErrorMessage = "This Recipients Amount Gift is required.")]
        [DisplayName("Recipients Amount Gift")]
        [Range(.01, double.MaxValue, ErrorMessage = "Recipients Amount Gift cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:f}")]
        public decimal RecipientsAmountGift
        {
            get { return _recipientsAmountGift; }
            set { _recipientsAmountGift = value; }
        }

        private decimal _recipientsAmountTaxDeductible;
        /// <summary>
        ///RecipientsAmountTaxDeductible
        /// </summary>
        [Required(ErrorMessage = "This Recipients Amount Tax Deductible is required.")]
        [DisplayName("Recipients Amount Tax Deductible")]
        [Range(.01, double.MaxValue, ErrorMessage = "Recipients Amount Tax Deductible cannot be zero.")]
        [DisplayFormat(DataFormatString = "{0:f}")]
        public decimal RecipientsAmountTaxDeductible
        {
            get { return _recipientsAmountTaxDeductible; }
            set { _recipientsAmountTaxDeductible = value; }
        }

        private bool _recipientsCopyDonorReceiptYesNo;
        /// <summary>
        ///RecipientsCopyDonorReceiptYesNo
        /// </summary>
        [Required(ErrorMessage = "This Recipients Copy Donor Receipt Yes No is required.")]
        [DisplayName("Recipients Copy Donor Receipt Yes No")]

        public bool RecipientsCopyDonorReceiptYesNo
        {
            get { return _recipientsCopyDonorReceiptYesNo; }
            set { _recipientsCopyDonorReceiptYesNo = value; }
        }

        private bool _recipientsFamilyRelationshipYesNo;
        /// <summary>
        ///RecipientsFamilyRelationshipYesNo
        /// </summary>
        [Required(ErrorMessage = "This Recipients Family Relationship Yes No is required.")]
        [DisplayName("Recipients Family Relationship Yes No")]

        public bool RecipientsFamilyRelationshipYesNo
        {
            get { return _recipientsFamilyRelationshipYesNo; }
            set { _recipientsFamilyRelationshipYesNo = value; }
        }

        private bool _matchingGiftActiveYesNo;
        /// <summary>
        ///MatchingGiftActiveYesNo
        /// </summary>
        [Required(ErrorMessage = "This Matching Gift Active Yes No is required.")]
        [DisplayName("Matching Gift Active Yes No")]

        public bool MatchingGiftActiveYesNo
        {
            get { return _matchingGiftActiveYesNo; }
            set { _matchingGiftActiveYesNo = value; }
        }

        private string _iRSCodeName;
        /// <summary>
        ///IRSCodeName
        /// </summary>
        //[Required(ErrorMessage = "This IRS Code Name is required.")]
        [DisplayName("IRS Code Name")]
        [DataType(DataType.Text)]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "IRS Code Name cannot be null or empty or only have white space or 50 characters maximum.")]
        public string IRSCodeName
        {
            get { return _iRSCodeName; }
            set { _iRSCodeName = value; }
        }

        private string _typeGiftName;
        /// <summary>
        ///TypeGiftName
        /// </summary>
        //[Required(ErrorMessage = "This Type Gift Name is required.")]
        [DisplayName("Type Gift Name")]
        [DataType(DataType.Text)]
        [StringLength(50, MinimumLength = 0, ErrorMessage = "Type Gift Name cannot be 50 characters maximum.")]
        public string TypeGiftName
        {
            get { return _typeGiftName; }
            set { _typeGiftName = value; }
        }

        private string _recipientsOrganizationName;
        /// <summary>
        ///RecipientsOrganizationName
        /// </summary>
        //[Required(ErrorMessage = "This Recipients Organization Name is required.")]
        [DisplayName("Recipients Organization Name")]
        [DataType(DataType.Text)]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Recipients Organization Name cannot be null or empty or only have white space or 50 characters maximum.")]
        public string RecipientsOrganizationName
        {
            get { return _recipientsOrganizationName; }
            set { _recipientsOrganizationName = value; }
        }

        private string _userInfoCompanyName;
        /// <summary>
        ///UserInfoCompanyName
        /// </summary>

        [DisplayName("User Info Company Name")]
        [DataType(DataType.MultilineText)]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "User Info Company Name cannot be null or empty or only have white space or 200 characters maximum.")]
        public string UserInfoCompanyName
        {
            get { return _userInfoCompanyName; }
            set { _userInfoCompanyName = value; }
        }

        private string _userInfoStatusName;
        /// <summary>
        ///UserInfoStatusName
        /// </summary>

        [DisplayName("User Info Status Name")]
        [DataType(DataType.Text)]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "User Info Status Name cannot be null or empty or only have white space or 50 characters maximum.")]
        public string UserInfoStatusName
        {
            get { return _userInfoStatusName; }
            set { _userInfoStatusName = value; }
        }

        private string _donorOrganizationName;
        /// <summary>
        ///DonorOrganizationName
        /// </summary>
        //[Required(ErrorMessage = "This Donor Organization Name is required.")]
        [DisplayName("Donor Organization Name")]
        [DataType(DataType.MultilineText)]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Donor Organization Name cannot be null or empty or only have white space or 200 characters maximum.")]
        public string DonorOrganizationName
        {
            get { return _donorOrganizationName; }
            set { _donorOrganizationName = value; }
        }

        private string _employeeFullName;
        /// <summary>
        ///EmployeeFullName
        /// </summary>
        //[Required(ErrorMessage = "This Employee Full Name is required.")]
        [DisplayName("Employee Full Name")]
        [DataType(DataType.Text)]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Employee Full Name cannot be null or empty or only have white space or 50 characters maximum.")]
        public string EmployeeFullName
        {
            get { return _employeeFullName; }
            set { _employeeFullName = value; }
        }


        #endregion

        #region Constants

        #endregion

        #region Instance Methods
        public ViewMatchingGift() : base()
        {
            _matchingGiftID = 0;
            _matchingGiftUserInfoStatusID = 0;
            _matchingGiftUserInfoCompanyID = 0;
            _donorEmployeeID = 0;
            _donorDateGift = DateTime.Now.Date;
            _donorAmountGift = 0.0M;
            _donorAmountMatched = 0.0M;
            _donorTypeGiftID = 0;
            _donorOrganizationID = 0;
            _donorRestrictionPurpose = string.Empty;
            _donorStock = string.Empty;
            _donorFamilyRelationshipYesNo = false;
            _donorFamilyRelationship = string.Empty;
            _recipientsOrganizationID = 0;
            _recipientsIRSCodeID = 0;
            _recipientsDateGift = DateTime.Now.Date;
            _recipientsAmountGift = 0.0M;
            _recipientsAmountTaxDeductible = 0.0M;
            _recipientsCopyDonorReceiptYesNo = false;
            _recipientsFamilyRelationshipYesNo = false;
            _matchingGiftActiveYesNo = false;
            _iRSCodeName = string.Empty;
            _typeGiftName = string.Empty;
            _recipientsOrganizationName = string.Empty;
            _userInfoCompanyName = string.Empty;
            _userInfoStatusName = string.Empty;
            _donorOrganizationName = string.Empty;
            _employeeFullName = string.Empty;

        }
        #endregion

    }
}
