
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IIRSCodeBL
    {

    #region IIRSCodeBL

    IEnumerable<IRSCode>GetIRSCodes();

    IRSCode GetIRSCodeById(int iRSCodeID);

    bool InsertIRSCode(IRSCode iRSCode);

    bool UpdateIRSCode(IRSCode iRSCode);

    bool DeleteIRSCode(int iRSCodeID,IRSCode iRSCode);

    Dictionary<string,string> IRSCodeIsValid(IRSCode iRSCode);

    #endregion
    }
  

    }
  