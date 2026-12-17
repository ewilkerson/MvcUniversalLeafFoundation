
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    [XmlRoot("RecipientsOrganizationXml")]
    public partial class RecipientsOrganizationXml
    {

    #region RecipientsOrganizationsXml

    [XmlArray("RecipientsOrganizationLists")]
    [XmlArrayItem("RecipientsOrganization")]
    public List<RecipientsOrganization> RecipientsOrganizationLists;

    public RecipientsOrganizationXml()
    {
    RecipientsOrganizationLists = new List<RecipientsOrganization>();
    }
    #endregion
    }
    }
  