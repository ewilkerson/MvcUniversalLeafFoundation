
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcUniversalLeafFoundation.Models
    {
    [XmlRoot("EmployeeXml")]
    public partial class EmployeeXml
    {

    #region EmployeesXml

    [XmlArray("EmployeeLists")]
    [XmlArrayItem("Employee")]
    public List<Employee> EmployeeLists;

    public EmployeeXml()
    {
    EmployeeLists = new List<Employee>();
    }
    #endregion
    }
    }
  