
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    [XmlRoot("MatchingGiftLogXml")]
    public partial class MatchingGiftLogXml
    {

    #region MatchingGiftLogsXml

    [XmlArray("MatchingGiftLogLists")]
    [XmlArrayItem("MatchingGiftLog")]
    public List<MatchingGiftLog> MatchingGiftLogLists;

    public MatchingGiftLogXml()
    {
    MatchingGiftLogLists = new List<MatchingGiftLog>();
    }
    #endregion
    }
    }
  