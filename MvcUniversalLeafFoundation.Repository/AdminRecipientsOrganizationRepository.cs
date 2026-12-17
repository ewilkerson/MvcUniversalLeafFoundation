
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

    
    public partial class AdminRecipientsOrganizationRepository : IRecipientsOrganizationRepository
    {

    #region AdminRecipientsOrganizationRepository

    public IEnumerable<RecipientsOrganization> GetRecipientsOrganizations()
    {
    List <RecipientsOrganization> recipientsOrganizationLists = new List<RecipientsOrganization>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRecipientsOrganizations]"))
    {

    while (reader.Read())
    {
    RecipientsOrganization recipientsOrganization = new RecipientsOrganization();
    			if(reader["RecipientsOrganizationId"] != DBNull.Value)
				recipientsOrganization.RecipientsOrganizationId = int.Parse(reader["RecipientsOrganizationId"].ToString());
			if(reader["RecipientsCategoryId"] != DBNull.Value)
				recipientsOrganization.RecipientsCategoryId = int.Parse(reader["RecipientsCategoryId"].ToString());
			recipientsOrganization.RecipientsEIN = reader["RecipientsEIN"].ToString();
			recipientsOrganization.RecipientsOrganizationName = reader["RecipientsOrganizationName"].ToString();
			recipientsOrganization.RecipientsAddress1 = reader["RecipientsAddress1"].ToString();
			recipientsOrganization.RecipientsAddress2 = reader["RecipientsAddress2"].ToString();
			recipientsOrganization.RecipientsCityStateZip = reader["RecipientsCityStateZip"].ToString();
			recipientsOrganization.RecipientsTelephone = reader["RecipientsTelephone"].ToString();
			recipientsOrganization.RecipientsEmailAddress = reader["RecipientsEmailAddress"].ToString();
			recipientsOrganization.RecipientsWebsiteAddress = reader["RecipientsWebsiteAddress"].ToString();
			if(reader["RecipientsOrganizationActiveYesNo"] != DBNull.Value)
				recipientsOrganization.RecipientsOrganizationActiveYesNo = bool.Parse(reader["RecipientsOrganizationActiveYesNo"].ToString());

    recipientsOrganizationLists.Add(recipientsOrganization);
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

    return recipientsOrganizationLists;

    }

    public RecipientsOrganization GetRecipientsOrganizationById(int recipientsOrganizationId)
    {

    RecipientsOrganization recipientsOrganization = new RecipientsOrganization();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (recipientsOrganizationId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RecipientsOrganizationId", recipientsOrganizationId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRecipientsOrganizationById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["RecipientsOrganizationId"] != DBNull.Value)
				recipientsOrganization.RecipientsOrganizationId = int.Parse(reader["RecipientsOrganizationId"].ToString());
			if(reader["RecipientsCategoryId"] != DBNull.Value)
				recipientsOrganization.RecipientsCategoryId = int.Parse(reader["RecipientsCategoryId"].ToString());
			recipientsOrganization.RecipientsEIN = reader["RecipientsEIN"].ToString();
			recipientsOrganization.RecipientsOrganizationName = reader["RecipientsOrganizationName"].ToString();
			recipientsOrganization.RecipientsAddress1 = reader["RecipientsAddress1"].ToString();
			recipientsOrganization.RecipientsAddress2 = reader["RecipientsAddress2"].ToString();
			recipientsOrganization.RecipientsCityStateZip = reader["RecipientsCityStateZip"].ToString();
			recipientsOrganization.RecipientsTelephone = reader["RecipientsTelephone"].ToString();
			recipientsOrganization.RecipientsEmailAddress = reader["RecipientsEmailAddress"].ToString();
			recipientsOrganization.RecipientsWebsiteAddress = reader["RecipientsWebsiteAddress"].ToString();
			if(reader["RecipientsOrganizationActiveYesNo"] != DBNull.Value)
				recipientsOrganization.RecipientsOrganizationActiveYesNo = bool.Parse(reader["RecipientsOrganizationActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "recipientsOrganizationId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(recipientsOrganization);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return recipientsOrganization;

    }

    public RecipientsOrganization InsertRecipientsOrganization(RecipientsOrganization recipientsOrganization)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(recipientsOrganization != null)
    {
    if(recipientsOrganization.RecipientsOrganizationId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RecipientsOrganizationId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@RecipientsCategoryId", recipientsOrganization.RecipientsCategoryId);
parameters.Add(name:"@RecipientsEIN", recipientsOrganization.RecipientsEIN);
parameters.Add(name:"@RecipientsOrganizationName", recipientsOrganization.RecipientsOrganizationName);
parameters.Add(name:"@RecipientsAddress1", recipientsOrganization.RecipientsAddress1);
parameters.Add(name:"@RecipientsAddress2", recipientsOrganization.RecipientsAddress2);
parameters.Add(name:"@RecipientsCityStateZip", recipientsOrganization.RecipientsCityStateZip);
parameters.Add(name:"@RecipientsTelephone", recipientsOrganization.RecipientsTelephone);
parameters.Add(name:"@RecipientsEmailAddress", recipientsOrganization.RecipientsEmailAddress);
parameters.Add(name:"@RecipientsWebsiteAddress", recipientsOrganization.RecipientsWebsiteAddress);
parameters.Add(name:"@RecipientsOrganizationActiveYesNo", recipientsOrganization.RecipientsOrganizationActiveYesNo);

    parameters.Add(name: "@UpdateUserName", recipientsOrganization.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",recipientsOrganization.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertRecipientsOrganizationById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    recipientsOrganization.ErrID = errID;
    recipientsOrganization.ErrText = errText;

    }
    else
    {
    			int recipientsOrganizationId = parameters.Get<int>("@RecipientsOrganizationId");
recipientsOrganization.RecipientsOrganizationId = recipientsOrganizationId;
    }

    }
    else
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "RecipientsOrganizationId cannot be zero.";
    }

    }
    else
    {
    recipientsOrganization = new RecipientsOrganization(){
    ErrID = 1,
    ErrText = "RecipientsOrganization cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(recipientsOrganization);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return recipientsOrganization;
    }

    public RecipientsOrganization UpdateRecipientsOrganization(RecipientsOrganization recipientsOrganization)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(recipientsOrganization != null)
    {

    if(recipientsOrganization.RecipientsOrganizationId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RecipientsOrganizationId", recipientsOrganization.RecipientsOrganizationId);
parameters.Add(name:"@RecipientsCategoryId", recipientsOrganization.RecipientsCategoryId);
parameters.Add(name:"@RecipientsEIN", recipientsOrganization.RecipientsEIN);
parameters.Add(name:"@RecipientsOrganizationName", recipientsOrganization.RecipientsOrganizationName);
parameters.Add(name:"@RecipientsAddress1", recipientsOrganization.RecipientsAddress1);
parameters.Add(name:"@RecipientsAddress2", recipientsOrganization.RecipientsAddress2);
parameters.Add(name:"@RecipientsCityStateZip", recipientsOrganization.RecipientsCityStateZip);
parameters.Add(name:"@RecipientsTelephone", recipientsOrganization.RecipientsTelephone);
parameters.Add(name:"@RecipientsEmailAddress", recipientsOrganization.RecipientsEmailAddress);
parameters.Add(name:"@RecipientsWebsiteAddress", recipientsOrganization.RecipientsWebsiteAddress);
parameters.Add(name:"@RecipientsOrganizationActiveYesNo", recipientsOrganization.RecipientsOrganizationActiveYesNo);

    parameters.Add(name: "@UpdateUserName", recipientsOrganization.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",recipientsOrganization.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateRecipientsOrganizationById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    recipientsOrganization.ErrID = errID;
    recipientsOrganization.ErrText = errText;

    }

    }
    else
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "RecipientsOrganizationId cannot be zero.";
    }

    }
    else
    {
    recipientsOrganization = new RecipientsOrganization(){
    ErrID = 1,
    ErrText = "RecipientsOrganization cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(recipientsOrganization);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return recipientsOrganization;
    }

    public RecipientsOrganization DeleteRecipientsOrganization(int recipientsOrganizationId,RecipientsOrganization recipientsOrganization)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(recipientsOrganization != null)
    {

    if(recipientsOrganizationId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RecipientsOrganizationId", recipientsOrganizationId);

    parameters.Add(name: "@UpdateUserName", recipientsOrganization.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",recipientsOrganization.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteRecipientsOrganizationById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    recipientsOrganization.ErrID = errID;
    recipientsOrganization.ErrText = errText;
    }
    else
    {
    recipientsOrganization.DeleteTrueFalse = true;
    }

    }
    else
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "recipientsOrganizationId cannot be zero.";
    }
    }
    else
    {
    recipientsOrganization = new RecipientsOrganization(){
    ErrID = 1,
    ErrText = "RecipientsOrganization cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(recipientsOrganization);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return recipientsOrganization;
    }

    private void Errors(RecipientsOrganization recipientsOrganization)
    {
    recipientsOrganization.ErrID = 1;
    recipientsOrganization.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  