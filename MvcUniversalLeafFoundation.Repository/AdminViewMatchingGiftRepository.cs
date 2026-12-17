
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


    public partial class AdminViewMatchingGiftRepository : IViewMatchingGiftRepository
    {

        #region AdminViewMatchingGiftRepository

        public IEnumerable<ViewMatchingGift> GetViewMatchingGifts(int userInfoID)
        {
            List<ViewMatchingGift> viewMatchingGiftLists = new List<ViewMatchingGift>();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (userInfoID != 0)
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@UserInfoID", userInfoID);

                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewMatchingGiftsById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {

                            while (reader.Read())
                            {
                                ViewMatchingGift viewMatchingGift = new ViewMatchingGift();
                                if (reader["MatchingGiftID"] != DBNull.Value)
                                    viewMatchingGift.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());
                                if (reader["MatchingGiftUserInfoStatusID"] != DBNull.Value)
                                    viewMatchingGift.MatchingGiftUserInfoStatusID = int.Parse(reader["MatchingGiftUserInfoStatusID"].ToString());
                                if (reader["MatchingGiftUserInfoCompanyID"] != DBNull.Value)
                                    viewMatchingGift.MatchingGiftUserInfoCompanyID = int.Parse(reader["MatchingGiftUserInfoCompanyID"].ToString());
                                if (reader["DonorEmployeeID"] != DBNull.Value)
                                    viewMatchingGift.DonorEmployeeID = int.Parse(reader["DonorEmployeeID"].ToString());
                                if (reader["DonorDateGift"] != DBNull.Value)
                                    viewMatchingGift.DonorDateGift = DateTime.Parse(reader["DonorDateGift"].ToString());
                                if (reader["DonorAmountGift"] != DBNull.Value)
                                    viewMatchingGift.DonorAmountGift = decimal.Parse(reader["DonorAmountGift"].ToString());
                                if (reader["DonorAmountMatched"] != DBNull.Value)
                                    viewMatchingGift.DonorAmountMatched = decimal.Parse(reader["DonorAmountMatched"].ToString());
                                if (reader["DonorTypeGiftID"] != DBNull.Value)
                                    viewMatchingGift.DonorTypeGiftID = int.Parse(reader["DonorTypeGiftID"].ToString());
                                if (reader["DonorOrganizationID"] != DBNull.Value)
                                    viewMatchingGift.DonorOrganizationID = int.Parse(reader["DonorOrganizationID"].ToString());
                                viewMatchingGift.DonorRestrictionPurpose = reader["DonorRestrictionPurpose"].ToString();
                                viewMatchingGift.DonorStock = reader["DonorStock"].ToString();
                                if (reader["DonorFamilyRelationshipYesNo"] != DBNull.Value)
                                    viewMatchingGift.DonorFamilyRelationshipYesNo = bool.Parse(reader["DonorFamilyRelationshipYesNo"].ToString());
                                viewMatchingGift.DonorFamilyRelationship = reader["DonorFamilyRelationship"].ToString();
                                if (reader["RecipientsOrganizationID"] != DBNull.Value)
                                    viewMatchingGift.RecipientsOrganizationID = int.Parse(reader["RecipientsOrganizationID"].ToString());
                                if (reader["RecipientsIRSCodeID"] != DBNull.Value)
                                    viewMatchingGift.RecipientsIRSCodeID = int.Parse(reader["RecipientsIRSCodeID"].ToString());
                                if (reader["RecipientsDateGift"] != DBNull.Value)
                                    viewMatchingGift.RecipientsDateGift = DateTime.Parse(reader["RecipientsDateGift"].ToString());
                                if (reader["RecipientsAmountGift"] != DBNull.Value)
                                    viewMatchingGift.RecipientsAmountGift = decimal.Parse(reader["RecipientsAmountGift"].ToString());
                                if (reader["RecipientsAmountTaxDeductible"] != DBNull.Value)
                                    viewMatchingGift.RecipientsAmountTaxDeductible = decimal.Parse(reader["RecipientsAmountTaxDeductible"].ToString());
                                if (reader["RecipientsCopyDonorReceiptYesNo"] != DBNull.Value)
                                    viewMatchingGift.RecipientsCopyDonorReceiptYesNo = bool.Parse(reader["RecipientsCopyDonorReceiptYesNo"].ToString());
                                if (reader["RecipientsFamilyRelationshipYesNo"] != DBNull.Value)
                                    viewMatchingGift.RecipientsFamilyRelationshipYesNo = bool.Parse(reader["RecipientsFamilyRelationshipYesNo"].ToString());
                                if (reader["MatchingGiftActiveYesNo"] != DBNull.Value)
                                    viewMatchingGift.MatchingGiftActiveYesNo = bool.Parse(reader["MatchingGiftActiveYesNo"].ToString());
                                viewMatchingGift.IRSCodeName = reader["IRSCodeName"].ToString();
                                viewMatchingGift.TypeGiftName = reader["TypeGiftName"].ToString();
                                viewMatchingGift.RecipientsOrganizationName = reader["RecipientsOrganizationName"].ToString();
                                viewMatchingGift.UserInfoCompanyName = reader["UserInfoCompanyName"].ToString();
                                viewMatchingGift.UserInfoStatusName = reader["UserInfoStatusName"].ToString();
                                viewMatchingGift.DonorOrganizationName = reader["DonorOrganizationName"].ToString();
                                viewMatchingGift.EmployeeFullName = reader["EmployeeFullName"].ToString();

                                viewMatchingGiftLists.Add(viewMatchingGift);
                            }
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

            return viewMatchingGiftLists;

        }

        public IEnumerable<MatchingGiftApprove> GetViewMatchingGiftApprovesById(int matchingGiftID)
        {

            List<MatchingGiftApprove> matchinggiftApproveLists = new List<MatchingGiftApprove>();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (matchingGiftID != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@MatchingGiftID", matchingGiftID);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewMatchingGiftApprovesById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {

                            while (reader.Read())
                            {
                                MatchingGiftApprove matchinggiftApprove = new MatchingGiftApprove();
                                if (reader["MatchingGiftApproveID"] != DBNull.Value)
                                    matchinggiftApprove.MatchingGiftApproveID = int.Parse(reader["MatchingGiftApproveID"].ToString());
                                if (reader["MatchingGiftID"] != DBNull.Value)
                                    matchinggiftApprove.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());

                                if (reader["UserInfoID"] != DBNull.Value)
                                    matchinggiftApprove.UserInfoID = int.Parse(reader["UserInfoID"].ToString());

                                matchinggiftApprove.UserInfoJobTitle = reader["UserInfoJobTitle"].ToString();

                                matchinggiftApprove.CreateFullName = reader["CreateFullName"].ToString();

                                if (reader["CreateDate"] != DBNull.Value)
                                    matchinggiftApprove.CreateDate = DateTime.Parse(reader["CreateDate"].ToString());

                                matchinggiftApproveLists.Add(matchinggiftApprove);
                            }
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

            return matchinggiftApproveLists;

        }

        public IEnumerable<MatchingGiftLog> GetViewMatchingGiftLogsById(int matchingGiftID)
        {

            List<MatchingGiftLog> matchinggiftLogLists = new List<MatchingGiftLog>();
            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (matchingGiftID != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@MatchingGiftID", matchingGiftID);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewMatchingGiftLogsById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {

                            while (reader.Read())
                            {
                                MatchingGiftLog matchinggiftLog = new MatchingGiftLog();
                                if (reader["MatchingGiftLogID"] != DBNull.Value)
                                    matchinggiftLog.MatchingGiftLogID = int.Parse(reader["MatchingGiftLogID"].ToString());
                                if (reader["MatchingGiftID"] != DBNull.Value)
                                    matchinggiftLog.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());
                                matchinggiftLog.LogMessage = reader["LogMessage"].ToString();
                                matchinggiftLog.CreateFullName = reader["CreateFullName"].ToString();
                                if (reader["CreateDate"] != DBNull.Value)
                                    matchinggiftLog.CreateDate = DateTime.Parse(reader["CreateDate"].ToString());

                                matchinggiftLogLists.Add(matchinggiftLog);
                            }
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

            return matchinggiftLogLists;

        }

        public IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID)
        {
            IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = new List<UserInfoUserInfoCompanyXref>();

            if (userInfoID != 0)
            {
                LoadUserInfoStringRepository loadUserInfoStringRepository = new LoadUserInfoStringRepository();
                userInfoUserInfoCompanyXrefLists = loadUserInfoStringRepository.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
            }

            return userInfoUserInfoCompanyXrefLists;

        }


        public ViewMatchingGift GetViewMatchingGiftById(int matchingGiftID)
        {

            ViewMatchingGift viewMatchingGift = new ViewMatchingGift();

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (matchingGiftID != 0)
                    {

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add(name: "@MatchingGiftID", matchingGiftID);


                        using (var reader = connection.ExecuteReader(sql: "[dbo].[usp_AdminGetViewMatchingGiftById]", param: parameters, transaction: null, commandTimeout: null, CommandType.StoredProcedure))
                        {
                            if (reader.Read())
                            {
                                if (reader["MatchingGiftID"] != DBNull.Value)
                                    viewMatchingGift.MatchingGiftID = int.Parse(reader["MatchingGiftID"].ToString());
                                if (reader["MatchingGiftUserInfoStatusID"] != DBNull.Value)
                                    viewMatchingGift.MatchingGiftUserInfoStatusID = int.Parse(reader["MatchingGiftUserInfoStatusID"].ToString());
                                if (reader["MatchingGiftUserInfoCompanyID"] != DBNull.Value)
                                    viewMatchingGift.MatchingGiftUserInfoCompanyID = int.Parse(reader["MatchingGiftUserInfoCompanyID"].ToString());
                                if (reader["DonorEmployeeID"] != DBNull.Value)
                                    viewMatchingGift.DonorEmployeeID = int.Parse(reader["DonorEmployeeID"].ToString());
                                if (reader["DonorDateGift"] != DBNull.Value)
                                    viewMatchingGift.DonorDateGift = DateTime.Parse(reader["DonorDateGift"].ToString());
                                if (reader["DonorAmountGift"] != DBNull.Value)
                                    viewMatchingGift.DonorAmountGift = decimal.Parse(reader["DonorAmountGift"].ToString());
                                if (reader["DonorAmountMatched"] != DBNull.Value)
                                    viewMatchingGift.DonorAmountMatched = decimal.Parse(reader["DonorAmountMatched"].ToString());
                                if (reader["DonorTypeGiftID"] != DBNull.Value)
                                    viewMatchingGift.DonorTypeGiftID = int.Parse(reader["DonorTypeGiftID"].ToString());
                                if (reader["DonorOrganizationID"] != DBNull.Value)
                                    viewMatchingGift.DonorOrganizationID = int.Parse(reader["DonorOrganizationID"].ToString());
                                viewMatchingGift.DonorRestrictionPurpose = reader["DonorRestrictionPurpose"].ToString();
                                viewMatchingGift.DonorStock = reader["DonorStock"].ToString();
                                if (reader["DonorFamilyRelationshipYesNo"] != DBNull.Value)
                                    viewMatchingGift.DonorFamilyRelationshipYesNo = bool.Parse(reader["DonorFamilyRelationshipYesNo"].ToString());
                                viewMatchingGift.DonorFamilyRelationship = reader["DonorFamilyRelationship"].ToString();
                                if (reader["RecipientsOrganizationID"] != DBNull.Value)
                                    viewMatchingGift.RecipientsOrganizationID = int.Parse(reader["RecipientsOrganizationID"].ToString());
                                if (reader["RecipientsIRSCodeID"] != DBNull.Value)
                                    viewMatchingGift.RecipientsIRSCodeID = int.Parse(reader["RecipientsIRSCodeID"].ToString());
                                if (reader["RecipientsDateGift"] != DBNull.Value)
                                    viewMatchingGift.RecipientsDateGift = DateTime.Parse(reader["RecipientsDateGift"].ToString());
                                if (reader["RecipientsAmountGift"] != DBNull.Value)
                                    viewMatchingGift.RecipientsAmountGift = decimal.Parse(reader["RecipientsAmountGift"].ToString());
                                if (reader["RecipientsAmountTaxDeductible"] != DBNull.Value)
                                    viewMatchingGift.RecipientsAmountTaxDeductible = decimal.Parse(reader["RecipientsAmountTaxDeductible"].ToString());
                                if (reader["RecipientsCopyDonorReceiptYesNo"] != DBNull.Value)
                                    viewMatchingGift.RecipientsCopyDonorReceiptYesNo = bool.Parse(reader["RecipientsCopyDonorReceiptYesNo"].ToString());
                                if (reader["RecipientsFamilyRelationshipYesNo"] != DBNull.Value)
                                    viewMatchingGift.RecipientsFamilyRelationshipYesNo = bool.Parse(reader["RecipientsFamilyRelationshipYesNo"].ToString());
                                if (reader["MatchingGiftActiveYesNo"] != DBNull.Value)
                                    viewMatchingGift.MatchingGiftActiveYesNo = bool.Parse(reader["MatchingGiftActiveYesNo"].ToString());
                                viewMatchingGift.IRSCodeName = reader["IRSCodeName"].ToString();
                                viewMatchingGift.TypeGiftName = reader["TypeGiftName"].ToString();
                                viewMatchingGift.RecipientsOrganizationName = reader["RecipientsOrganizationName"].ToString();
                                viewMatchingGift.UserInfoCompanyName = reader["UserInfoCompanyName"].ToString();
                                viewMatchingGift.UserInfoStatusName = reader["UserInfoStatusName"].ToString();
                                viewMatchingGift.DonorOrganizationName = reader["DonorOrganizationName"].ToString();
                                viewMatchingGift.EmployeeFullName = reader["EmployeeFullName"].ToString();

                            }
                        }

                    }
                    else
                    {
                        viewMatchingGift.ErrID = 1;
                        viewMatchingGift.ErrText = "matchingGiftID cannot be zero.";
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewMatchingGift);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewMatchingGift;

        }

        public ViewMatchingGift InsertViewMatchingGift(ViewMatchingGift viewMatchingGift)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewMatchingGift != null)
                    {
                        if (viewMatchingGift.MatchingGiftID != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@MatchingGiftID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@MatchingGiftUserInfoStatusID", viewMatchingGift.MatchingGiftUserInfoStatusID);
                            parameters.Add(name: "@MatchingGiftUserInfoCompanyID", viewMatchingGift.MatchingGiftUserInfoCompanyID);
                            parameters.Add(name: "@DonorEmployeeID", viewMatchingGift.DonorEmployeeID);
                            parameters.Add(name: "@DonorDateGift", viewMatchingGift.DonorDateGift);
                            parameters.Add(name: "@DonorAmountGift", viewMatchingGift.DonorAmountGift);
                            parameters.Add(name: "@DonorAmountMatched", viewMatchingGift.DonorAmountMatched);
                            parameters.Add(name: "@DonorTypeGiftID", viewMatchingGift.DonorTypeGiftID);
                            parameters.Add(name: "@DonorOrganizationID", viewMatchingGift.DonorOrganizationID);
                            parameters.Add(name: "@DonorRestrictionPurpose", viewMatchingGift.DonorRestrictionPurpose);
                            parameters.Add(name: "@DonorStock", viewMatchingGift.DonorStock);
                            parameters.Add(name: "@DonorFamilyRelationshipYesNo", viewMatchingGift.DonorFamilyRelationshipYesNo);
                            parameters.Add(name: "@DonorFamilyRelationship", viewMatchingGift.DonorFamilyRelationship);
                            parameters.Add(name: "@RecipientsOrganizationID", viewMatchingGift.RecipientsOrganizationID);
                            parameters.Add(name: "@RecipientsIRSCodeID", viewMatchingGift.RecipientsIRSCodeID);
                            parameters.Add(name: "@RecipientsDateGift", viewMatchingGift.RecipientsDateGift);
                            parameters.Add(name: "@RecipientsAmountGift", viewMatchingGift.RecipientsAmountGift);
                            parameters.Add(name: "@RecipientsAmountTaxDeductible", viewMatchingGift.RecipientsAmountTaxDeductible);
                            parameters.Add(name: "@RecipientsCopyDonorReceiptYesNo", viewMatchingGift.RecipientsCopyDonorReceiptYesNo);
                            parameters.Add(name: "@RecipientsFamilyRelationshipYesNo", viewMatchingGift.RecipientsFamilyRelationshipYesNo);
                            parameters.Add(name: "@MatchingGiftActiveYesNo", viewMatchingGift.MatchingGiftActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", viewMatchingGift.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewMatchingGift.UpdateFullName);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminInsertViewMatchingGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewMatchingGift.ErrID = errID;
                                viewMatchingGift.ErrText = errText;

                            }
                            else
                            {
                                int matchingGiftID = parameters.Get<int>("@MatchingGiftID");
                                viewMatchingGift.MatchingGiftID = matchingGiftID;
                            }

                        }
                        else
                        {
                            viewMatchingGift.ErrID = 1;
                            viewMatchingGift.ErrText = "MatchingGiftID cannot be zero.";
                        }

                    }
                    else
                    {
                        viewMatchingGift = new ViewMatchingGift()
                        {
                            ErrID = 1,
                            ErrText = "ViewMatchingGift cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewMatchingGift);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewMatchingGift;
        }

        public ViewMatchingGift UpdateViewMatchingGift(ViewMatchingGift viewMatchingGift)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewMatchingGift != null)
                    {

                        if (viewMatchingGift.MatchingGiftID != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@MatchingGiftID", viewMatchingGift.MatchingGiftID);
                            parameters.Add(name: "@MatchingGiftUserInfoStatusID", viewMatchingGift.MatchingGiftUserInfoStatusID);
                            parameters.Add(name: "@MatchingGiftUserInfoCompanyID", viewMatchingGift.MatchingGiftUserInfoCompanyID);
                            parameters.Add(name: "@DonorEmployeeID", viewMatchingGift.DonorEmployeeID);
                            parameters.Add(name: "@DonorDateGift", viewMatchingGift.DonorDateGift);
                            parameters.Add(name: "@DonorAmountGift", viewMatchingGift.DonorAmountGift);
                            parameters.Add(name: "@DonorAmountMatched", viewMatchingGift.DonorAmountMatched);
                            parameters.Add(name: "@DonorTypeGiftID", viewMatchingGift.DonorTypeGiftID);
                            parameters.Add(name: "@DonorOrganizationID", viewMatchingGift.DonorOrganizationID);
                            parameters.Add(name: "@DonorRestrictionPurpose", viewMatchingGift.DonorRestrictionPurpose);
                            parameters.Add(name: "@DonorStock", viewMatchingGift.DonorStock);
                            parameters.Add(name: "@DonorFamilyRelationshipYesNo", viewMatchingGift.DonorFamilyRelationshipYesNo);
                            parameters.Add(name: "@DonorFamilyRelationship", viewMatchingGift.DonorFamilyRelationship);
                            parameters.Add(name: "@RecipientsOrganizationID", viewMatchingGift.RecipientsOrganizationID);
                            parameters.Add(name: "@RecipientsIRSCodeID", viewMatchingGift.RecipientsIRSCodeID);
                            parameters.Add(name: "@RecipientsDateGift", viewMatchingGift.RecipientsDateGift);
                            parameters.Add(name: "@RecipientsAmountGift", viewMatchingGift.RecipientsAmountGift);
                            parameters.Add(name: "@RecipientsAmountTaxDeductible", viewMatchingGift.RecipientsAmountTaxDeductible);
                            parameters.Add(name: "@RecipientsCopyDonorReceiptYesNo", viewMatchingGift.RecipientsCopyDonorReceiptYesNo);
                            parameters.Add(name: "@RecipientsFamilyRelationshipYesNo", viewMatchingGift.RecipientsFamilyRelationshipYesNo);
                            parameters.Add(name: "@MatchingGiftActiveYesNo", viewMatchingGift.MatchingGiftActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", viewMatchingGift.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewMatchingGift.UpdateFullName);
                            parameters.Add(name: "@NoteMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminUpdateViewMatchingGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewMatchingGift.ErrID = errID;
                                viewMatchingGift.ErrText = errText;

                            }

                        }
                        else
                        {
                            viewMatchingGift.ErrID = 1;
                            viewMatchingGift.ErrText = "MatchingGiftID cannot be zero.";
                        }

                    }
                    else
                    {
                        viewMatchingGift = new ViewMatchingGift()
                        {
                            ErrID = 1,
                            ErrText = "ViewMatchingGift cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewMatchingGift);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewMatchingGift;
        }

        public ViewMatchingGift SignedUnsignedUpdateViewMatchingGift(ViewMatchingGift viewMatchingGift)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewMatchingGift != null)
                    {

                        if (viewMatchingGift.MatchingGiftID != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@MatchingGiftID", viewMatchingGift.MatchingGiftID);
                            parameters.Add(name: "@MatchingGiftUserInfoStatusID", viewMatchingGift.MatchingGiftUserInfoStatusID);
                            parameters.Add(name: "@MatchingGiftUserInfoCompanyID", viewMatchingGift.MatchingGiftUserInfoCompanyID);
                            parameters.Add(name: "@DonorEmployeeID", viewMatchingGift.DonorEmployeeID);
                            parameters.Add(name: "@DonorDateGift", viewMatchingGift.DonorDateGift);
                            parameters.Add(name: "@DonorAmountGift", viewMatchingGift.DonorAmountGift);
                            parameters.Add(name: "@DonorAmountMatched", viewMatchingGift.DonorAmountMatched);
                            parameters.Add(name: "@DonorTypeGiftID", viewMatchingGift.DonorTypeGiftID);
                            parameters.Add(name: "@DonorOrganizationID", viewMatchingGift.DonorOrganizationID);
                            parameters.Add(name: "@DonorRestrictionPurpose", viewMatchingGift.DonorRestrictionPurpose);
                            parameters.Add(name: "@DonorStock", viewMatchingGift.DonorStock);
                            parameters.Add(name: "@DonorFamilyRelationshipYesNo", viewMatchingGift.DonorFamilyRelationshipYesNo);
                            parameters.Add(name: "@DonorFamilyRelationship", viewMatchingGift.DonorFamilyRelationship);
                            parameters.Add(name: "@RecipientsOrganizationID", viewMatchingGift.RecipientsOrganizationID);
                            parameters.Add(name: "@RecipientsIRSCodeID", viewMatchingGift.RecipientsIRSCodeID);
                            parameters.Add(name: "@RecipientsDateGift", viewMatchingGift.RecipientsDateGift);
                            parameters.Add(name: "@RecipientsAmountGift", viewMatchingGift.RecipientsAmountGift);
                            parameters.Add(name: "@RecipientsAmountTaxDeductible", viewMatchingGift.RecipientsAmountTaxDeductible);
                            parameters.Add(name: "@RecipientsCopyDonorReceiptYesNo", viewMatchingGift.RecipientsCopyDonorReceiptYesNo);
                            parameters.Add(name: "@RecipientsFamilyRelationshipYesNo", viewMatchingGift.RecipientsFamilyRelationshipYesNo);
                            parameters.Add(name: "@MatchingGiftActiveYesNo", viewMatchingGift.MatchingGiftActiveYesNo);

                            parameters.Add(name: "@UpdateUserName", viewMatchingGift.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewMatchingGift.UpdateFullName);
                            parameters.Add(name: "@NoteMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminUpdateViewMatchingGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewMatchingGift.ErrID = errID;
                                viewMatchingGift.ErrText = errText;

                            }
                            else
                            {
                                string memoMessage = parameters.Get<string>(name: "@NoteMessage");
                                viewMatchingGift.NoteMessage = memoMessage;
                            }

                        }
                        else
                        {
                            viewMatchingGift.ErrID = 1;
                            viewMatchingGift.ErrText = "MatchingGiftID cannot be zero.";
                        }

                    }
                    else
                    {
                        viewMatchingGift = new ViewMatchingGift()
                        {
                            ErrID = 1,
                            ErrText = "ViewMatchingGift cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewMatchingGift);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewMatchingGift;
        }

        public ViewMatchingGift ApproveCompeteRejectRevokeViewMatchingGift(ViewMatchingGift viewMatchingGift, string noteMessage)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewMatchingGift != null)
                    {

                        if (viewMatchingGift.MatchingGiftID != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@MatchingGiftID", viewMatchingGift.MatchingGiftID);

                            parameters.Add(name: "@UserInfoID", viewMatchingGift._UserInfoID);
                            parameters.Add(name: "@UserInfoJobTitle", viewMatchingGift._UserInfoJobTitle);
                            parameters.Add(name: "@MatchingGiftUserInfoStatusID", viewMatchingGift.MatchingGiftUserInfoStatusID);
                            parameters.Add(name: "@Message", noteMessage);
                            parameters.Add(name: "@UpdateUserName", viewMatchingGift.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewMatchingGift.UpdateFullName);
                            parameters.Add(name: "@NoteMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminApproveCompeteRejectRevokeViewMatchingGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewMatchingGift.ErrID = errID;
                                viewMatchingGift.ErrText = errText;

                            }
                            else
                            {
                                string memoMessage = parameters.Get<string>(name: "@NoteMessage");
                                viewMatchingGift.NoteMessage = memoMessage;

                            }

                        }
                        else
                        {
                            viewMatchingGift.ErrID = 1;
                            viewMatchingGift.ErrText = "MatchingGiftID cannot be zero.";
                        }

                    }
                    else
                    {
                        viewMatchingGift = new ViewMatchingGift()
                        {
                            ErrID = 1,
                            ErrText = "ViewMatchingGift cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewMatchingGift);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewMatchingGift;
        }


        public ViewMatchingGift DeleteViewMatchingGift(int matchingGiftID, ViewMatchingGift viewMatchingGift)
        {

            using (var connection = ConnectionDb.LiveConnection())
            {
                try
                {

                    if (viewMatchingGift != null)
                    {

                        if (matchingGiftID != 0)
                        {

                            DynamicParameters parameters = new DynamicParameters();
                            parameters.Add(name: "@MatchingGiftID", matchingGiftID);

                            parameters.Add(name: "@UpdateUserName", viewMatchingGift.UpdateUserName);
                            parameters.Add(name: "@UpdateFullName", viewMatchingGift.UpdateFullName);
                            parameters.Add(name: "@errID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            parameters.Add(name: "@errText", dbType: DbType.String, direction: ParameterDirection.Output, size: 2047);

                            connection.Execute(sql: "[dbo].[usp_AdminDeleteViewMatchingGiftById]", param: parameters, commandType: CommandType.StoredProcedure);

                            if (parameters.Get<int?>(name: "@errID") != null)
                            {
                                int errID = parameters.Get<int>(name: "@errID");
                                string errText = parameters.Get<string>(name: "@errText");
                                viewMatchingGift.ErrID = errID;
                                viewMatchingGift.ErrText = errText;
                            }
                            else
                            {
                                viewMatchingGift.DeleteTrueFalse = true;
                            }

                        }
                        else
                        {
                            viewMatchingGift.ErrID = 1;
                            viewMatchingGift.ErrText = "matchingGiftID cannot be zero.";
                        }
                    }
                    else
                    {
                        viewMatchingGift = new ViewMatchingGift()
                        {
                            ErrID = 1,
                            ErrText = "ViewMatchingGift cannot be null."
                        };
                    }

                }
                catch (Exception exception)
                {
                    Errors(viewMatchingGift);
                    Log4ExceptionConnDb.Ex(exception);
                }
                finally
                {
                    ConnectionDb.CloseConnection(connection);
                }
            }

            return viewMatchingGift;
        }

        private void Errors(ViewMatchingGift viewMatchingGift)
        {
            viewMatchingGift.ErrID = 1;
            viewMatchingGift.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
        }
        #endregion

    }


}
