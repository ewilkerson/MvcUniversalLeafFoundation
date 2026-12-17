
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    [XmlRoot("IRSCodeXml")]
    public partial class IRSCodeXml
    {

    #region IRSCodesXml

    [XmlArray("IRSCodeLists")]
    [XmlArrayItem("IRSCode")]
    public List<IRSCode> IRSCodeLists;

    public IRSCodeXml()
    {
    IRSCodeLists = new List<IRSCode>();
    }
    #endregion
    }
    }
  