
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    [XmlRoot("TypeGiftXml")]
    public partial class TypeGiftXml
    {

    #region TypeGiftsXml

    [XmlArray("TypeGiftLists")]
    [XmlArrayItem("TypeGift")]
    public List<TypeGift> TypeGiftLists;

    public TypeGiftXml()
    {
    TypeGiftLists = new List<TypeGift>();
    }
    #endregion
    }
    }
  