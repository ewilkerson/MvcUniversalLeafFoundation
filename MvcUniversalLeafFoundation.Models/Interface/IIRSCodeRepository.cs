
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IIRSCodeRepository
    {

    #region IIRSCodeRepository

    IEnumerable<IRSCode>GetIRSCodes();

    IRSCode GetIRSCodeById(int iRSCodeID);

    IRSCode InsertIRSCode(IRSCode iRSCode);

    IRSCode UpdateIRSCode(IRSCode iRSCode);

    IRSCode DeleteIRSCode(int iRSCodeID,IRSCode iRSCode);

    #endregion
    }
  

    }
  