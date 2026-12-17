
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    [XmlRoot("MatchingGiftXml")]
    public partial class MatchingGiftXml
    {

    #region MatchingGiftsXml

    [XmlArray("MatchingGiftLists")]
    [XmlArrayItem("MatchingGift")]
    public List<MatchingGift> MatchingGiftLists;

    public MatchingGiftXml()
    {
    MatchingGiftLists = new List<MatchingGift>();
    }
    #endregion
    }
    }
  