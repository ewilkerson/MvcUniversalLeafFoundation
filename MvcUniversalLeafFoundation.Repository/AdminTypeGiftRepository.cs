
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

    
    public partial class AdminTypeGiftRepository : ITypeGiftRepository
    {

    #region AdminTypeGiftRepository

    public IEnumerable<TypeGift> GetTypeGifts()
    {
    List <TypeGift> typeGiftLists = new List<TypeGift>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetTypeGifts]"))
    {

    while (reader.Read())
    {
    TypeGift typeGift = new TypeGift();
    			if(reader["TypeGiftID"] != DBNull.Value)
				typeGift.TypeGiftID = int.Parse(reader["TypeGiftID"].ToString());
			typeGift.TypeGiftName = reader["TypeGiftName"].ToString();
			if(reader["TypeGiftActiveYesNo"] != DBNull.Value)
				typeGift.TypeGiftActiveYesNo = bool.Parse(reader["TypeGiftActiveYesNo"].ToString());

    typeGiftLists.Add(typeGift);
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

    return typeGiftLists;

    }

    public TypeGift GetTypeGiftById(int typeGiftID)
    {

    TypeGift typeGift = new TypeGift();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (typeGiftID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@TypeGiftID", typeGiftID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetTypeGiftById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["TypeGiftID"] != DBNull.Value)
				typeGift.TypeGiftID = int.Parse(reader["TypeGiftID"].ToString());
			typeGift.TypeGiftName = reader["TypeGiftName"].ToString();
			if(reader["TypeGiftActiveYesNo"] != DBNull.Value)
				typeGift.TypeGiftActiveYesNo = bool.Parse(reader["TypeGiftActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "typeGiftID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(typeGift);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return typeGift;

    }

    public TypeGift InsertTypeGift(TypeGift typeGift)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(typeGift != null)
    {
    if(typeGift.TypeGiftID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@TypeGiftID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@TypeGiftName", typeGift.TypeGiftName);
parameters.Add(name:"@TypeGiftActiveYesNo", typeGift.TypeGiftActiveYesNo);

    parameters.Add(name: "@UpdateUserName", typeGift.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",typeGift.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertTypeGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    typeGift.ErrID = errID;
    typeGift.ErrText = errText;

    }
    else
    {
    			int typeGiftID = parameters.Get<int>("@TypeGiftID");
typeGift.TypeGiftID = typeGiftID;
    }

    }
    else
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "TypeGiftID cannot be zero.";
    }

    }
    else
    {
    typeGift = new TypeGift(){
    ErrID = 1,
    ErrText = "TypeGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(typeGift);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return typeGift;
    }

    public TypeGift UpdateTypeGift(TypeGift typeGift)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(typeGift != null)
    {

    if(typeGift.TypeGiftID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@TypeGiftID", typeGift.TypeGiftID);
parameters.Add(name:"@TypeGiftName", typeGift.TypeGiftName);
parameters.Add(name:"@TypeGiftActiveYesNo", typeGift.TypeGiftActiveYesNo);

    parameters.Add(name: "@UpdateUserName", typeGift.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",typeGift.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateTypeGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    typeGift.ErrID = errID;
    typeGift.ErrText = errText;

    }

    }
    else
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "TypeGiftID cannot be zero.";
    }

    }
    else
    {
    typeGift = new TypeGift(){
    ErrID = 1,
    ErrText = "TypeGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(typeGift);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return typeGift;
    }

    public TypeGift DeleteTypeGift(int typeGiftID,TypeGift typeGift)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(typeGift != null)
    {

    if(typeGiftID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@TypeGiftID", typeGiftID);

    parameters.Add(name: "@UpdateUserName", typeGift.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",typeGift.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteTypeGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    typeGift.ErrID = errID;
    typeGift.ErrText = errText;
    }
    else
    {
    typeGift.DeleteTrueFalse = true;
    }

    }
    else
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "typeGiftID cannot be zero.";
    }
    }
    else
    {
    typeGift = new TypeGift(){
    ErrID = 1,
    ErrText = "TypeGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(typeGift);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return typeGift;
    }

    private void Errors(TypeGift typeGift)
    {
    typeGift.ErrID = 1;
    typeGift.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  