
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

    
    public partial class AdminMatchingGiftApproveRepository : IMatchingGiftApproveRepository
    {

    #region AdminMatchingGiftApproveRepository

    public IEnumerable<MatchingGiftApprove> GetMatchingGiftApproves()
    {
    List <MatchingGiftApprove> matchingGiftApproveLists = new List<MatchingGiftApprove>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetMatchingGiftApproves]"))
    {

    while (reader.Read())
    {
    MatchingGiftApprove matchingGiftApprove = new MatchingGiftApprove();
    			if(reader["MatchingGiftApproveID"] != DBNull.Value)
				matchingGiftApprove.MatchingGiftApproveID = int.Parse(reader["MatchingGiftApproveID"].ToString());
			if(reader["MatchingGiftID"] != DBNull.Value)
				matchingGiftApprove.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());
			if(reader["UserInfoID"] != DBNull.Value)
				matchingGiftApprove.UserInfoID = int.Parse(reader["UserInfoID"].ToString());
			matchingGiftApprove.UserInfoJobTitle = reader["UserInfoJobTitle"].ToString();

    matchingGiftApproveLists.Add(matchingGiftApprove);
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

    return matchingGiftApproveLists;

    }

    public MatchingGiftApprove GetMatchingGiftApproveById(int matchingGiftApproveID)
    {

    MatchingGiftApprove matchingGiftApprove = new MatchingGiftApprove();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (matchingGiftApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftApproveID", matchingGiftApproveID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetMatchingGiftApproveById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["MatchingGiftApproveID"] != DBNull.Value)
				matchingGiftApprove.MatchingGiftApproveID = int.Parse(reader["MatchingGiftApproveID"].ToString());
			if(reader["MatchingGiftID"] != DBNull.Value)
				matchingGiftApprove.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());
			if(reader["UserInfoID"] != DBNull.Value)
				matchingGiftApprove.UserInfoID = int.Parse(reader["UserInfoID"].ToString());
			matchingGiftApprove.UserInfoJobTitle = reader["UserInfoJobTitle"].ToString();

    }
    }
    }
    else
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "matchingGiftApproveID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGiftApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return matchingGiftApprove;

    }

    public MatchingGiftApprove InsertMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(matchingGiftApprove != null)
    {
    if(matchingGiftApprove.MatchingGiftApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftApproveID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@MatchingGiftID", matchingGiftApprove.MatchingGiftID);
parameters.Add(name:"@UserInfoID", matchingGiftApprove.UserInfoID);
parameters.Add(name:"@UserInfoJobTitle", matchingGiftApprove.UserInfoJobTitle);

    parameters.Add(name: "@UpdateUserName", matchingGiftApprove.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",matchingGiftApprove.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertMatchingGiftApproveById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    matchingGiftApprove.ErrID = errID;
    matchingGiftApprove.ErrText = errText;

    }
    else
    {
    			int matchingGiftApproveID = parameters.Get<int>("@MatchingGiftApproveID");
matchingGiftApprove.MatchingGiftApproveID = matchingGiftApproveID;
    }

    }
    else
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "MatchingGiftApproveID cannot be zero.";
    }

    }
    else
    {
    matchingGiftApprove = new MatchingGiftApprove(){
    ErrID = 1,
    ErrText = "MatchingGiftApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGiftApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return matchingGiftApprove;
    }

    public MatchingGiftApprove UpdateMatchingGiftApprove(MatchingGiftApprove matchingGiftApprove)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(matchingGiftApprove != null)
    {

    if(matchingGiftApprove.MatchingGiftApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftApproveID", matchingGiftApprove.MatchingGiftApproveID);
parameters.Add(name:"@MatchingGiftID", matchingGiftApprove.MatchingGiftID);
parameters.Add(name:"@UserInfoID", matchingGiftApprove.UserInfoID);
parameters.Add(name:"@UserInfoJobTitle", matchingGiftApprove.UserInfoJobTitle);

    parameters.Add(name: "@UpdateUserName", matchingGiftApprove.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",matchingGiftApprove.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateMatchingGiftApproveById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    matchingGiftApprove.ErrID = errID;
    matchingGiftApprove.ErrText = errText;

    }

    }
    else
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "MatchingGiftApproveID cannot be zero.";
    }

    }
    else
    {
    matchingGiftApprove = new MatchingGiftApprove(){
    ErrID = 1,
    ErrText = "MatchingGiftApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGiftApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return matchingGiftApprove;
    }

    public MatchingGiftApprove DeleteMatchingGiftApprove(int matchingGiftApproveID,MatchingGiftApprove matchingGiftApprove)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(matchingGiftApprove != null)
    {

    if(matchingGiftApproveID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftApproveID", matchingGiftApproveID);

    parameters.Add(name: "@UpdateUserName", matchingGiftApprove.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",matchingGiftApprove.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteMatchingGiftApproveById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    matchingGiftApprove.ErrID = errID;
    matchingGiftApprove.ErrText = errText;
    }
    else
    {
    matchingGiftApprove.DeleteTrueFalse = true;
    }

    }
    else
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "matchingGiftApproveID cannot be zero.";
    }
    }
    else
    {
    matchingGiftApprove = new MatchingGiftApprove(){
    ErrID = 1,
    ErrText = "MatchingGiftApprove cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGiftApprove);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return matchingGiftApprove;
    }

    private void Errors(MatchingGiftApprove matchingGiftApprove)
    {
    matchingGiftApprove.ErrID = 1;
    matchingGiftApprove.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  