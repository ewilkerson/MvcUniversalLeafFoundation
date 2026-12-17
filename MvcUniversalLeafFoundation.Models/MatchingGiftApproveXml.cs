
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    [XmlRoot("MatchingGiftApproveXml")]
    public partial class MatchingGiftApproveXml
    {

    #region MatchingGiftApprovesXml

    [XmlArray("MatchingGiftApproveLists")]
    [XmlArrayItem("MatchingGiftApprove")]
    public List<MatchingGiftApprove> MatchingGiftApproveLists;

    public MatchingGiftApproveXml()
    {
    MatchingGiftApproveLists = new List<MatchingGiftApprove>();
    }
    #endregion
    }
    }
  