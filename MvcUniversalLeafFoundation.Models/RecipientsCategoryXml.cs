
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    [XmlRoot("RecipientsCategoryXml")]
    public partial class RecipientsCategoryXml
    {

    #region RecipientsCategorysXml

    [XmlArray("RecipientsCategoryLists")]
    [XmlArrayItem("RecipientsCategory")]
    public List<RecipientsCategory> RecipientsCategoryLists;

    public RecipientsCategoryXml()
    {
    RecipientsCategoryLists = new List<RecipientsCategory>();
    }
    #endregion
    }
    }
  