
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

    
    public partial class AdminRecipientsCategoryRepository : IRecipientsCategoryRepository
    {

    #region AdminRecipientsCategoryRepository

    public IEnumerable<RecipientsCategory> GetRecipientsCategorys()
    {
    List <RecipientsCategory> recipientsCategoryLists = new List<RecipientsCategory>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRecipientsCategorys]"))
    {

    while (reader.Read())
    {
    RecipientsCategory recipientsCategory = new RecipientsCategory();
    			if(reader["RecipientsCategoryId"] != DBNull.Value)
				recipientsCategory.RecipientsCategoryId = int.Parse(reader["RecipientsCategoryId"].ToString());
			recipientsCategory.RecipientsCategoryNumber = reader["RecipientsCategoryNumber"].ToString();
			recipientsCategory.RecipientsCategoryName = reader["RecipientsCategoryName"].ToString();
			if(reader["RecipientsCategoryActiveYesNo"] != DBNull.Value)
				recipientsCategory.RecipientsCategoryActiveYesNo = bool.Parse(reader["RecipientsCategoryActiveYesNo"].ToString());

    recipientsCategoryLists.Add(recipientsCategory);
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

    return recipientsCategoryLists;

    }

    public RecipientsCategory GetRecipientsCategoryById(int recipientsCategoryId)
    {

    RecipientsCategory recipientsCategory = new RecipientsCategory();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (recipientsCategoryId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RecipientsCategoryId", recipientsCategoryId);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetRecipientsCategoryById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["RecipientsCategoryId"] != DBNull.Value)
				recipientsCategory.RecipientsCategoryId = int.Parse(reader["RecipientsCategoryId"].ToString());
			recipientsCategory.RecipientsCategoryNumber = reader["RecipientsCategoryNumber"].ToString();
			recipientsCategory.RecipientsCategoryName = reader["RecipientsCategoryName"].ToString();
			if(reader["RecipientsCategoryActiveYesNo"] != DBNull.Value)
				recipientsCategory.RecipientsCategoryActiveYesNo = bool.Parse(reader["RecipientsCategoryActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "recipientsCategoryId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(recipientsCategory);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return recipientsCategory;

    }

    public RecipientsCategory InsertRecipientsCategory(RecipientsCategory recipientsCategory)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(recipientsCategory != null)
    {
    if(recipientsCategory.RecipientsCategoryId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RecipientsCategoryId", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@RecipientsCategoryNumber", recipientsCategory.RecipientsCategoryNumber);
parameters.Add(name:"@RecipientsCategoryName", recipientsCategory.RecipientsCategoryName);
parameters.Add(name:"@RecipientsCategoryActiveYesNo", recipientsCategory.RecipientsCategoryActiveYesNo);

    parameters.Add(name: "@UpdateUserName", recipientsCategory.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",recipientsCategory.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertRecipientsCategoryById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    recipientsCategory.ErrID = errID;
    recipientsCategory.ErrText = errText;

    }
    else
    {
    			int recipientsCategoryId = parameters.Get<int>("@RecipientsCategoryId");
recipientsCategory.RecipientsCategoryId = recipientsCategoryId;
    }

    }
    else
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "RecipientsCategoryId cannot be zero.";
    }

    }
    else
    {
    recipientsCategory = new RecipientsCategory(){
    ErrID = 1,
    ErrText = "RecipientsCategory cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(recipientsCategory);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return recipientsCategory;
    }

    public RecipientsCategory UpdateRecipientsCategory(RecipientsCategory recipientsCategory)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(recipientsCategory != null)
    {

    if(recipientsCategory.RecipientsCategoryId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RecipientsCategoryId", recipientsCategory.RecipientsCategoryId);
parameters.Add(name:"@RecipientsCategoryNumber", recipientsCategory.RecipientsCategoryNumber);
parameters.Add(name:"@RecipientsCategoryName", recipientsCategory.RecipientsCategoryName);
parameters.Add(name:"@RecipientsCategoryActiveYesNo", recipientsCategory.RecipientsCategoryActiveYesNo);

    parameters.Add(name: "@UpdateUserName", recipientsCategory.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",recipientsCategory.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateRecipientsCategoryById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    recipientsCategory.ErrID = errID;
    recipientsCategory.ErrText = errText;

    }

    }
    else
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "RecipientsCategoryId cannot be zero.";
    }

    }
    else
    {
    recipientsCategory = new RecipientsCategory(){
    ErrID = 1,
    ErrText = "RecipientsCategory cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(recipientsCategory);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return recipientsCategory;
    }

    public RecipientsCategory DeleteRecipientsCategory(int recipientsCategoryId,RecipientsCategory recipientsCategory)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(recipientsCategory != null)
    {

    if(recipientsCategoryId != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@RecipientsCategoryId", recipientsCategoryId);

    parameters.Add(name: "@UpdateUserName", recipientsCategory.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",recipientsCategory.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteRecipientsCategoryById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    recipientsCategory.ErrID = errID;
    recipientsCategory.ErrText = errText;
    }
    else
    {
    recipientsCategory.DeleteTrueFalse = true;
    }

    }
    else
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "recipientsCategoryId cannot be zero.";
    }
    }
    else
    {
    recipientsCategory = new RecipientsCategory(){
    ErrID = 1,
    ErrText = "RecipientsCategory cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(recipientsCategory);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return recipientsCategory;
    }

    private void Errors(RecipientsCategory recipientsCategory)
    {
    recipientsCategory.ErrID = 1;
    recipientsCategory.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  