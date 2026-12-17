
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

    
    public partial class AdminMatchingGiftRepository : IMatchingGiftRepository
    {

    #region AdminMatchingGiftRepository

    public IEnumerable<MatchingGift> GetMatchingGifts()
    {
    List <MatchingGift> matchingGiftLists = new List<MatchingGift>();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {
    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetMatchingGifts]"))
    {

    while (reader.Read())
    {
    MatchingGift matchingGift = new MatchingGift();
    			if(reader["MatchingGiftID"] != DBNull.Value)
				matchingGift.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());
			if(reader["MatchingGiftUserInfoStatusID"] != DBNull.Value)
				matchingGift.MatchingGiftUserInfoStatusID = int.Parse(reader["MatchingGiftUserInfoStatusID"].ToString());
			if(reader["MatchingGiftUserInfoCompanyID"] != DBNull.Value)
				matchingGift.MatchingGiftUserInfoCompanyID = int.Parse(reader["MatchingGiftUserInfoCompanyID"].ToString());
			if(reader["DonorEmployeeID"] != DBNull.Value)
				matchingGift.DonorEmployeeID = int.Parse(reader["DonorEmployeeID"].ToString());
			if(reader["DonorDateGift"] != DBNull.Value)
				matchingGift.DonorDateGift = DateTime.Parse(reader["DonorDateGift"].ToString());
			if(reader["DonorAmountGift"] != DBNull.Value)
				matchingGift.DonorAmountGift = decimal.Parse(reader["DonorAmountGift"].ToString());
			if(reader["DonorAmountMatched"] != DBNull.Value)
				matchingGift.DonorAmountMatched = decimal.Parse(reader["DonorAmountMatched"].ToString());
			if(reader["DonorTypeGiftID"] != DBNull.Value)
				matchingGift.DonorTypeGiftID = int.Parse(reader["DonorTypeGiftID"].ToString());
			if(reader["DonorOrganizationID"] != DBNull.Value)
				matchingGift.DonorOrganizationID = int.Parse(reader["DonorOrganizationID"].ToString());
			matchingGift.DonorRestrictionPurpose = reader["DonorRestrictionPurpose"].ToString();
			matchingGift.DonorStock = reader["DonorStock"].ToString();
			if(reader["DonorFamilyRelationshipYesNo"] != DBNull.Value)
				matchingGift.DonorFamilyRelationshipYesNo = bool.Parse(reader["DonorFamilyRelationshipYesNo"].ToString());
			matchingGift.DonorFamilyRelationship = reader["DonorFamilyRelationship"].ToString();
			if(reader["RecipientsOrganizationID"] != DBNull.Value)
				matchingGift.RecipientsOrganizationID = int.Parse(reader["RecipientsOrganizationID"].ToString());
			if(reader["RecipientsIRSCodeID"] != DBNull.Value)
				matchingGift.RecipientsIRSCodeID = int.Parse(reader["RecipientsIRSCodeID"].ToString());
			if(reader["RecipientsDateGift"] != DBNull.Value)
				matchingGift.RecipientsDateGift = DateTime.Parse(reader["RecipientsDateGift"].ToString());
			if(reader["RecipientsAmountGift"] != DBNull.Value)
				matchingGift.RecipientsAmountGift = decimal.Parse(reader["RecipientsAmountGift"].ToString());
			if(reader["RecipientsAmountTaxDeductible"] != DBNull.Value)
				matchingGift.RecipientsAmountTaxDeductible = decimal.Parse(reader["RecipientsAmountTaxDeductible"].ToString());
			if(reader["RecipientsCopyDonorReceiptYesNo"] != DBNull.Value)
				matchingGift.RecipientsCopyDonorReceiptYesNo = bool.Parse(reader["RecipientsCopyDonorReceiptYesNo"].ToString());
			if(reader["RecipientsFamilyRelationshipYesNo"] != DBNull.Value)
				matchingGift.RecipientsFamilyRelationshipYesNo = bool.Parse(reader["RecipientsFamilyRelationshipYesNo"].ToString());
			if(reader["MatchingGiftActiveYesNo"] != DBNull.Value)
				matchingGift.MatchingGiftActiveYesNo = bool.Parse(reader["MatchingGiftActiveYesNo"].ToString());

    matchingGiftLists.Add(matchingGift);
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

    return matchingGiftLists;

    }

    public MatchingGift GetMatchingGiftById(int matchingGiftID)
    {

    MatchingGift matchingGift = new MatchingGift();

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if (matchingGiftID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftID", matchingGiftID);


    using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetMatchingGiftById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
    {
    if (reader.Read())
    {
    			if(reader["MatchingGiftID"] != DBNull.Value)
				matchingGift.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());
			if(reader["MatchingGiftUserInfoStatusID"] != DBNull.Value)
				matchingGift.MatchingGiftUserInfoStatusID = int.Parse(reader["MatchingGiftUserInfoStatusID"].ToString());
			if(reader["MatchingGiftUserInfoCompanyID"] != DBNull.Value)
				matchingGift.MatchingGiftUserInfoCompanyID = int.Parse(reader["MatchingGiftUserInfoCompanyID"].ToString());
			if(reader["DonorEmployeeID"] != DBNull.Value)
				matchingGift.DonorEmployeeID = int.Parse(reader["DonorEmployeeID"].ToString());
			if(reader["DonorDateGift"] != DBNull.Value)
				matchingGift.DonorDateGift = DateTime.Parse(reader["DonorDateGift"].ToString());
			if(reader["DonorAmountGift"] != DBNull.Value)
				matchingGift.DonorAmountGift = decimal.Parse(reader["DonorAmountGift"].ToString());
			if(reader["DonorAmountMatched"] != DBNull.Value)
				matchingGift.DonorAmountMatched = decimal.Parse(reader["DonorAmountMatched"].ToString());
			if(reader["DonorTypeGiftID"] != DBNull.Value)
				matchingGift.DonorTypeGiftID = int.Parse(reader["DonorTypeGiftID"].ToString());
			if(reader["DonorOrganizationID"] != DBNull.Value)
				matchingGift.DonorOrganizationID = int.Parse(reader["DonorOrganizationID"].ToString());
			matchingGift.DonorRestrictionPurpose = reader["DonorRestrictionPurpose"].ToString();
			matchingGift.DonorStock = reader["DonorStock"].ToString();
			if(reader["DonorFamilyRelationshipYesNo"] != DBNull.Value)
				matchingGift.DonorFamilyRelationshipYesNo = bool.Parse(reader["DonorFamilyRelationshipYesNo"].ToString());
			matchingGift.DonorFamilyRelationship = reader["DonorFamilyRelationship"].ToString();
			if(reader["RecipientsOrganizationID"] != DBNull.Value)
				matchingGift.RecipientsOrganizationID = int.Parse(reader["RecipientsOrganizationID"].ToString());
			if(reader["RecipientsIRSCodeID"] != DBNull.Value)
				matchingGift.RecipientsIRSCodeID = int.Parse(reader["RecipientsIRSCodeID"].ToString());
			if(reader["RecipientsDateGift"] != DBNull.Value)
				matchingGift.RecipientsDateGift = DateTime.Parse(reader["RecipientsDateGift"].ToString());
			if(reader["RecipientsAmountGift"] != DBNull.Value)
				matchingGift.RecipientsAmountGift = decimal.Parse(reader["RecipientsAmountGift"].ToString());
			if(reader["RecipientsAmountTaxDeductible"] != DBNull.Value)
				matchingGift.RecipientsAmountTaxDeductible = decimal.Parse(reader["RecipientsAmountTaxDeductible"].ToString());
			if(reader["RecipientsCopyDonorReceiptYesNo"] != DBNull.Value)
				matchingGift.RecipientsCopyDonorReceiptYesNo = bool.Parse(reader["RecipientsCopyDonorReceiptYesNo"].ToString());
			if(reader["RecipientsFamilyRelationshipYesNo"] != DBNull.Value)
				matchingGift.RecipientsFamilyRelationshipYesNo = bool.Parse(reader["RecipientsFamilyRelationshipYesNo"].ToString());
			if(reader["MatchingGiftActiveYesNo"] != DBNull.Value)
				matchingGift.MatchingGiftActiveYesNo = bool.Parse(reader["MatchingGiftActiveYesNo"].ToString());

    }
    }
    }
    else
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "matchingGiftID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGift);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return matchingGift;

    }

    public MatchingGift InsertMatchingGift(MatchingGift matchingGift)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(matchingGift != null)
    {
    if(matchingGift.MatchingGiftID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftID", dbType: DbType.Int32, direction: ParameterDirection.Output);
parameters.Add(name:"@MatchingGiftUserInfoStatusID", matchingGift.MatchingGiftUserInfoStatusID);
parameters.Add(name:"@MatchingGiftUserInfoCompanyID", matchingGift.MatchingGiftUserInfoCompanyID);
parameters.Add(name:"@DonorEmployeeID", matchingGift.DonorEmployeeID);
parameters.Add(name:"@DonorDateGift", matchingGift.DonorDateGift);
parameters.Add(name:"@DonorAmountGift", matchingGift.DonorAmountGift);
parameters.Add(name:"@DonorAmountMatched", matchingGift.DonorAmountMatched);
parameters.Add(name:"@DonorTypeGiftID", matchingGift.DonorTypeGiftID);
parameters.Add(name:"@DonorOrganizationID", matchingGift.DonorOrganizationID);
parameters.Add(name:"@DonorRestrictionPurpose", matchingGift.DonorRestrictionPurpose);
parameters.Add(name:"@DonorStock", matchingGift.DonorStock);
parameters.Add(name:"@DonorFamilyRelationshipYesNo", matchingGift.DonorFamilyRelationshipYesNo);
parameters.Add(name:"@DonorFamilyRelationship", matchingGift.DonorFamilyRelationship);
parameters.Add(name:"@RecipientsOrganizationID", matchingGift.RecipientsOrganizationID);
parameters.Add(name:"@RecipientsIRSCodeID", matchingGift.RecipientsIRSCodeID);
parameters.Add(name:"@RecipientsDateGift", matchingGift.RecipientsDateGift);
parameters.Add(name:"@RecipientsAmountGift", matchingGift.RecipientsAmountGift);
parameters.Add(name:"@RecipientsAmountTaxDeductible", matchingGift.RecipientsAmountTaxDeductible);
parameters.Add(name:"@RecipientsCopyDonorReceiptYesNo", matchingGift.RecipientsCopyDonorReceiptYesNo);
parameters.Add(name:"@RecipientsFamilyRelationshipYesNo", matchingGift.RecipientsFamilyRelationshipYesNo);
parameters.Add(name:"@MatchingGiftActiveYesNo", matchingGift.MatchingGiftActiveYesNo);

    parameters.Add(name: "@UpdateUserName", matchingGift.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",matchingGift.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminInsertMatchingGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    matchingGift.ErrID = errID;
    matchingGift.ErrText = errText;

    }
    else
    {
    			int matchingGiftID = parameters.Get<int>("@MatchingGiftID");
matchingGift.MatchingGiftID = matchingGiftID;
    }

    }
    else
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "MatchingGiftID cannot be zero.";
    }

    }
    else
    {
    matchingGift = new MatchingGift(){
    ErrID = 1,
    ErrText = "MatchingGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGift);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }
    return matchingGift;
    }

    public MatchingGift UpdateMatchingGift(MatchingGift matchingGift)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(matchingGift != null)
    {

    if(matchingGift.MatchingGiftID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftID", matchingGift.MatchingGiftID);
parameters.Add(name:"@MatchingGiftUserInfoStatusID", matchingGift.MatchingGiftUserInfoStatusID);
parameters.Add(name:"@MatchingGiftUserInfoCompanyID", matchingGift.MatchingGiftUserInfoCompanyID);
parameters.Add(name:"@DonorEmployeeID", matchingGift.DonorEmployeeID);
parameters.Add(name:"@DonorDateGift", matchingGift.DonorDateGift);
parameters.Add(name:"@DonorAmountGift", matchingGift.DonorAmountGift);
parameters.Add(name:"@DonorAmountMatched", matchingGift.DonorAmountMatched);
parameters.Add(name:"@DonorTypeGiftID", matchingGift.DonorTypeGiftID);
parameters.Add(name:"@DonorOrganizationID", matchingGift.DonorOrganizationID);
parameters.Add(name:"@DonorRestrictionPurpose", matchingGift.DonorRestrictionPurpose);
parameters.Add(name:"@DonorStock", matchingGift.DonorStock);
parameters.Add(name:"@DonorFamilyRelationshipYesNo", matchingGift.DonorFamilyRelationshipYesNo);
parameters.Add(name:"@DonorFamilyRelationship", matchingGift.DonorFamilyRelationship);
parameters.Add(name:"@RecipientsOrganizationID", matchingGift.RecipientsOrganizationID);
parameters.Add(name:"@RecipientsIRSCodeID", matchingGift.RecipientsIRSCodeID);
parameters.Add(name:"@RecipientsDateGift", matchingGift.RecipientsDateGift);
parameters.Add(name:"@RecipientsAmountGift", matchingGift.RecipientsAmountGift);
parameters.Add(name:"@RecipientsAmountTaxDeductible", matchingGift.RecipientsAmountTaxDeductible);
parameters.Add(name:"@RecipientsCopyDonorReceiptYesNo", matchingGift.RecipientsCopyDonorReceiptYesNo);
parameters.Add(name:"@RecipientsFamilyRelationshipYesNo", matchingGift.RecipientsFamilyRelationshipYesNo);
parameters.Add(name:"@MatchingGiftActiveYesNo", matchingGift.MatchingGiftActiveYesNo);

    parameters.Add(name: "@UpdateUserName", matchingGift.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",matchingGift.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminUpdateMatchingGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    matchingGift.ErrID = errID;
    matchingGift.ErrText = errText;

    }

    }
    else
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "MatchingGiftID cannot be zero.";
    }

    }
    else
    {
    matchingGift = new MatchingGift(){
    ErrID = 1,
    ErrText = "MatchingGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGift);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return matchingGift;
    }

    public MatchingGift DeleteMatchingGift(int matchingGiftID,MatchingGift matchingGift)
    {

    using (var connection = ConnectionDb.LiveConnection())
    {
    try
    {

    if(matchingGift != null)
    {

    if(matchingGiftID != 0)
    {

    DynamicParameters parameters = new DynamicParameters();
    parameters.Add(name:"@MatchingGiftID", matchingGiftID);

    parameters.Add(name: "@UpdateUserName", matchingGift.UpdateUserName);
    parameters.Add(name: "@UpdateFullName",matchingGift.UpdateFullName);
    parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
    parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size:2047);

    connection.Execute(sql: "[dbo].[usp_AdminDeleteMatchingGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

    if (parameters.Get<int?>(name: "@errID") != null)
    {
    int errID = parameters.Get<int>(name: "@errID");
    string errText = parameters.Get<string>(name: "@errText");
    matchingGift.ErrID = errID;
    matchingGift.ErrText = errText;
    }
    else
    {
    matchingGift.DeleteTrueFalse = true;
    }

    }
    else
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "matchingGiftID cannot be zero.";
    }
    }
    else
    {
    matchingGift = new MatchingGift(){
    ErrID = 1,
    ErrText = "MatchingGift cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    Errors(matchingGift);
    Log4ExceptionConnDb.Ex(exception);
    }
    finally
    {
    ConnectionDb.CloseConnection(connection);
    }
    }

    return matchingGift;
    }

    private void Errors(MatchingGift matchingGift)
    {
    matchingGift.ErrID = 1;
    matchingGift.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion

    }
  

    }
  