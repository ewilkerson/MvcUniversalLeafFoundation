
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

    
    public partial class AdminMatchingGiftLogRepository : IMatchingGiftLogRepository
    {

    #region AdminMatchingGiftLogRepository

    public IEnumerable<MatchingGiftLog> GetMatchingGiftLogs()
    {
    List <MatchingGiftLog> matchingGiftLogLists = new List<MatchingGiftLog>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetMatchingGiftLogs]"))
    {

    while (reader.Read())
    {
    MatchingGiftLog matchingGiftLog = new MatchingGiftLog();
    			if(reader["MatchingGiftLogID"] != DBNull.Value)
				matchingGiftLog.MatchingGiftLogID = int.Parse(reader["MatchingGiftLogID"].ToString());
			if(reader["MatchingGiftID"] != DBNull.Value)
				matchingGiftLog.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());
			matchingGiftLog.LogMessage = reader["LogMessage"].ToString();

    matchingGiftLogLists.Add(matchingGiftLog);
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

    return matchingGiftLogLists;

    }

    public MatchingGiftLog GetMatchingGiftLogById(int matchingGiftLogID)
    {

    MatchingGiftLog matchingGiftLog = new MatchingGiftLog();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (matchingGiftLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftLogID", matchingGiftLogID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetMatchingGiftLogById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["MatchingGiftLogID"] != DBNull.Value)
				matchingGiftLog.MatchingGiftLogID = int.Parse(reader["MatchingGiftLogID"].ToString());
			if(reader["MatchingGiftID"] != DBNull.Value)
				matchingGiftLog.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());
			matchingGiftLog.LogMessage = reader["LogMessage"].ToString();

    }
    }
    }
    else
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "matchingGiftLogID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGiftLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return matchingGiftLog;

    }

    public MatchingGiftLog InsertMatchingGiftLog(MatchingGiftLog matchingGiftLog)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(matchingGiftLog != null)
    {
    if(matchingGiftLog.MatchingGiftLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftLogID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@MatchingGiftID", matchingGiftLog.MatchingGiftID);
parameters.Add(name:"@LogMessage", matchingGiftLog.LogMessage);

    parameters.Add(name: "@UpdateUserName", matchingGiftLog.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",matchingGiftLog.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertMatchingGiftLogById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    matchingGiftLog.ErrID = errID;
    matchingGiftLog.ErrText = errText;

    }
    else
    {
    			int matchingGiftLogID = parameters.Get<int>("@MatchingGiftLogID");
matchingGiftLog.MatchingGiftLogID = matchingGiftLogID;
    }

    }
    else
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "MatchingGiftLogID cannot be zero.";
    }

    }
    else
    {
    matchingGiftLog = new MatchingGiftLog(){
    ErrID = 1,
    ErrText = "MatchingGiftLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGiftLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return matchingGiftLog;
    }

    public MatchingGiftLog UpdateMatchingGiftLog(MatchingGiftLog matchingGiftLog)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(matchingGiftLog != null)
    {

    if(matchingGiftLog.MatchingGiftLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftLogID", matchingGiftLog.MatchingGiftLogID);
parameters.Add(name:"@MatchingGiftID", matchingGiftLog.MatchingGiftID);
parameters.Add(name:"@LogMessage", matchingGiftLog.LogMessage);

    parameters.Add(name: "@UpdateUserName", matchingGiftLog.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",matchingGiftLog.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateMatchingGiftLogById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    matchingGiftLog.ErrID = errID;
    matchingGiftLog.ErrText = errText;

    }

    }
    else
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "MatchingGiftLogID cannot be zero.";
    }

    }
    else
    {
    matchingGiftLog = new MatchingGiftLog(){
    ErrID = 1,
    ErrText = "MatchingGiftLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGiftLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return matchingGiftLog;
    }

    public MatchingGiftLog DeleteMatchingGiftLog(int matchingGiftLogID,MatchingGiftLog matchingGiftLog)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(matchingGiftLog != null)
    {

    if(matchingGiftLogID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftLogID", matchingGiftLogID);

    parameters.Add(name: "@UpdateUserName", matchingGiftLog.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",matchingGiftLog.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteMatchingGiftLogById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    matchingGiftLog.ErrID = errID;
    matchingGiftLog.ErrText = errText;
    }
    else
    {
    matchingGiftLog.DeleteTrueFalse = true;
    }

    }
    else
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "matchingGiftLogID cannot be zero.";
    }
    }
    else
    {
    matchingGiftLog = new MatchingGiftLog(){
    ErrID = 1,
    ErrText = "MatchingGiftLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGiftLog);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return matchingGiftLog;
    }

    private void Errors(MatchingGiftLog matchingGiftLog)
    {
    matchingGiftLog.ErrID = 1;
    matchingGiftLog.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  