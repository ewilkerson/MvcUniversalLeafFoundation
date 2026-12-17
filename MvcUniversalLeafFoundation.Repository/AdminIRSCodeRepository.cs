
    using System;
    using System.Collections.Generic;
    using System.Data;
    using Dapper;
    using System.IO;
    using System.Web;
    using System.Xml.Serialization;
    using System.Linq;
    using MvcUniversalLeafFoundation.Models;
    using MvcUniversalLeafFoundation.Models.Interface;

    namespace MvcUniversalLeafFoundation.Repository
    {

    
    public partial class AdminIRSCodeRepository : IIRSCodeRepository
    {

    #region AdminIRSCodeRepository

    public IEnumerable<IRSCode> GetIRSCodes()
    {
    List <IRSCode> iRSCodeLists = new List<IRSCode>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetIRSCodes]"))
    {

    while (reader.Read())
    {
    IRSCode iRSCode = new IRSCode();
    			if(reader["IRSCodeID"] != DBNull.Value)
				iRSCode.IRSCodeID = int.Parse(reader["IRSCodeID"].ToString());
			iRSCode.IRSCodeName = reader["IRSCodeName"].ToString();
			if(reader["IRSCodeActiveYesNo"] != DBNull.Value)
				iRSCode.IRSCodeActiveYesNo = bool.Parse(reader["IRSCodeActiveYesNo"].ToString());

    iRSCodeLists.Add(iRSCode);
    }
    }
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return iRSCodeLists;

    }

    public IRSCode GetIRSCodeById(int iRSCodeID)
    {

    IRSCode iRSCode = new IRSCode();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (iRSCodeID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@IRSCodeID", iRSCodeID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetIRSCodeById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["IRSCodeID"] != DBNull.Value)
				iRSCode.IRSCodeID = int.Parse(reader["IRSCodeID"].ToString());
			iRSCode.IRSCodeName = reader["IRSCodeName"].ToString();
			if(reader["IRSCodeActiveYesNo"] != DBNull.Value)
				iRSCode.IRSCodeActiveYesNo = bool.Parse(reader["IRSCodeActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "iRSCodeID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(iRSCode);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return iRSCode;

    }

    public IRSCode InsertIRSCode(IRSCode iRSCode)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(iRSCode != null)
    {
    if(iRSCode.IRSCodeID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@IRSCodeID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@IRSCodeName", iRSCode.IRSCodeName);
parameters.Add(name:"@IRSCodeActiveYesNo", iRSCode.IRSCodeActiveYesNo);

    parameters.Add(name: "@UpdateUserName", iRSCode.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",iRSCode.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertIRSCodeById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    iRSCode.ErrID = errID;
    iRSCode.ErrText = errText;

    }
    else
    {
    			int iRSCodeID = parameters.Get<int>("@IRSCodeID");
iRSCode.IRSCodeID = iRSCodeID;
    }

    }
    else
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "IRSCodeID cannot be zero.";
    }

    }
    else
    {
    iRSCode = new IRSCode(){
    ErrID = 1,
    ErrText = "IRSCode cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(iRSCode);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return iRSCode;
    }

    public IRSCode UpdateIRSCode(IRSCode iRSCode)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(iRSCode != null)
    {

    if(iRSCode.IRSCodeID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@IRSCodeID", iRSCode.IRSCodeID);
parameters.Add(name:"@IRSCodeName", iRSCode.IRSCodeName);
parameters.Add(name:"@IRSCodeActiveYesNo", iRSCode.IRSCodeActiveYesNo);

    parameters.Add(name: "@UpdateUserName", iRSCode.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",iRSCode.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateIRSCodeById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    iRSCode.ErrID = errID;
    iRSCode.ErrText = errText;

    }

    }
    else
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "IRSCodeID cannot be zero.";
    }

    }
    else
    {
    iRSCode = new IRSCode(){
    ErrID = 1,
    ErrText = "IRSCode cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(iRSCode);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return iRSCode;
    }

    public IRSCode DeleteIRSCode(int iRSCodeID,IRSCode iRSCode)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(iRSCode != null)
    {

    if(iRSCodeID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@IRSCodeID", iRSCodeID);

    parameters.Add(name: "@UpdateUserName", iRSCode.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",iRSCode.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteIRSCodeById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    iRSCode.ErrID = errID;
    iRSCode.ErrText = errText;
    }
    else
    {
    iRSCode.DeleteTrueFalse = true;
    }

    }
    else
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "iRSCodeID cannot be zero.";
    }
    }
    else
    {
    iRSCode = new IRSCode(){
    ErrID = 1,
    ErrText = "IRSCode cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(iRSCode);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return iRSCode;
    }

    private void Errors(IRSCode iRSCode)
    {
    iRSCode.ErrID = 1;
    iRSCode.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  