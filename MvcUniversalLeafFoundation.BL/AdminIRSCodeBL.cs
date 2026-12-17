
    using System;
    using System.Collections.Generic;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.BL
    {

    
    public partial class AdminIRSCodeBL:IIRSCodeBL
    {

    #region AdminIRSCodeBL

    private readonly IIRSCodeRepository _context;

    public AdminIRSCodeBL(IIRSCodeRepository context)
    {
    this._context = context;
    }

    public IEnumerable<IRSCode>
    GetIRSCodes()
    {
    return this._context.GetIRSCodes();
    }

    public IRSCode GetIRSCodeById(int iRSCodeID)
    {
    return this._context.GetIRSCodeById(iRSCodeID);
    }

    public bool InsertIRSCode(IRSCode iRSCode)
    {

    Dictionary<string, string> isVal = IRSCodeIsValid(iRSCode);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertIRSCode(iRSCode);
    }
    return val;
    }

    public bool UpdateIRSCode(IRSCode iRSCode)
    {
    Dictionary<string, string> isVal = IRSCodeIsValid(iRSCode);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateIRSCode(iRSCode);
    }
    return val;
    }

    public bool DeleteIRSCode(int iRSCodeID, IRSCode iRSCode)
    {

    bool val = iRSCodeID != 0;

    if(val)
    {
    this._context.DeleteIRSCode(iRSCodeID, iRSCode);
    }
    return val;
    }

    public Dictionary<string,string>IRSCodeIsValid(IRSCode iRSCode)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (iRSCode != null){
    
    if (iRSCode.IRSCodeID == 0)
    {
    isVal.Add("IRSCodeID", "IRS Code ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(iRSCode.IRSCodeName))
    {
    isVal.Add("IRSCodeName", "IRS Code Name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("iRSCode", "iRSCode cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  