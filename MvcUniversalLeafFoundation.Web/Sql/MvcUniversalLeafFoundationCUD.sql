
    USE [UniversalLeafFoundationDb]
    GO

    SET ANSI_NULLS ON
    GO
    SET QUOTED_IDENTIFIER ON
    GO


    
    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertEmployeeById]
    @EmployeeID [int] OUTPUT,
@EmployeeFullName [nvarchar](50),
@EmployeeHomeAddress [nvarchar](50),
@EmployeeCityStateZip [nvarchar](50),
@EmployeeEmailAddress [nvarchar](50),
@EmployeeActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Employee] ([EmployeeFullName],[EmployeeHomeAddress],[EmployeeCityStateZip],[EmployeeEmailAddress],[EmployeeActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@EmployeeFullName,@EmployeeHomeAddress,@EmployeeCityStateZip,@EmployeeEmailAddress,@EmployeeActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @EmployeeID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateEmployeeById]
    @EmployeeID [int],
@EmployeeFullName [nvarchar](50),
@EmployeeHomeAddress [nvarchar](50),
@EmployeeCityStateZip [nvarchar](50),
@EmployeeEmailAddress [nvarchar](50),
@EmployeeActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Employee] SET
    [EmployeeFullName] = @EmployeeFullName,
[EmployeeHomeAddress] = @EmployeeHomeAddress,
[EmployeeCityStateZip] = @EmployeeCityStateZip,
[EmployeeEmailAddress] = @EmployeeEmailAddress,
[EmployeeActiveYesNo] = @EmployeeActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [EmployeeID] = @EmployeeID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteEmployeeById]
    @EmployeeID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Employee]
    WHERE [EmployeeID] = @EmployeeID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertIRSCodeById]
    @IRSCodeID [int] OUTPUT,
@IRSCodeName [nvarchar](50),
@IRSCodeActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[IRSCode] ([IRSCodeName],[IRSCodeActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@IRSCodeName,@IRSCodeActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @IRSCodeID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateIRSCodeById]
    @IRSCodeID [int],
@IRSCodeName [nvarchar](50),
@IRSCodeActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[IRSCode] SET
    [IRSCodeName] = @IRSCodeName,
[IRSCodeActiveYesNo] = @IRSCodeActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [IRSCodeID] = @IRSCodeID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteIRSCodeById]
    @IRSCodeID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[IRSCode]
    WHERE [IRSCodeID] = @IRSCodeID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertLoadUserInfoById]
    @UserInfoID [int] OUTPUT,
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],
@UserInfoAccessLevelID [int],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[LoadUserInfo] ([UserInfoUserIdentityName],[UserInfoUserName],[UserInfoFullName],[UserInfoEmailAddress],[UserInfoJobTitle],[UserInfoActiveYesNo],[UserInfoAccessLevelID], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoUserIdentityName,@UserInfoUserName,@UserInfoFullName,@UserInfoEmailAddress,@UserInfoJobTitle,@UserInfoActiveYesNo,@UserInfoAccessLevelID, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateLoadUserInfoById]
    @UserInfoID [int],
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],
@UserInfoAccessLevelID [int],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[LoadUserInfo] SET
    [UserInfoUserIdentityName] = @UserInfoUserIdentityName,
[UserInfoUserName] = @UserInfoUserName,
[UserInfoFullName] = @UserInfoFullName,
[UserInfoEmailAddress] = @UserInfoEmailAddress,
[UserInfoJobTitle] = @UserInfoJobTitle,
[UserInfoActiveYesNo] = @UserInfoActiveYesNo,
[UserInfoAccessLevelID] = @UserInfoAccessLevelID,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteLoadUserInfoById]
    @UserInfoID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[LoadUserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertMatchingGiftById]
    @MatchingGiftID [int] OUTPUT,
@MatchingGiftUserInfoStatusID [int],
@MatchingGiftUserInfoCompanyID [int],
@DonorEmployeeID [int],
@DonorDateGift [date],
@DonorAmountGift [decimal](18,2),
@DonorAmountMatched [decimal](18,2),
@DonorTypeGiftID [int],
@DonorOrganizationID [int],
@DonorRestrictionPurpose [nvarchar](50),
@DonorStock [nvarchar](50),
@DonorFamilyRelationshipYesNo [bit],
@DonorFamilyRelationship [nvarchar](50),
@RecipientsOrganizationID [int],
@RecipientsIRSCodeID [int],
@RecipientsDateGift [date],
@RecipientsAmountGift [decimal](18,2),
@RecipientsAmountTaxDeductible [decimal](18,2),
@RecipientsCopyDonorReceiptYesNo [bit],
@RecipientsFamilyRelationshipYesNo [bit],
@MatchingGiftActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[MatchingGift] ([MatchingGiftUserInfoStatusID],[MatchingGiftUserInfoCompanyID],[DonorEmployeeID],[DonorDateGift],[DonorAmountGift],[DonorAmountMatched],[DonorTypeGiftID],[DonorOrganizationID],[DonorRestrictionPurpose],[DonorStock],[DonorFamilyRelationshipYesNo],[DonorFamilyRelationship],[RecipientsOrganizationID],[RecipientsIRSCodeID],[RecipientsDateGift],[RecipientsAmountGift],[RecipientsAmountTaxDeductible],[RecipientsCopyDonorReceiptYesNo],[RecipientsFamilyRelationshipYesNo],[MatchingGiftActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@MatchingGiftUserInfoStatusID,@MatchingGiftUserInfoCompanyID,@DonorEmployeeID,@DonorDateGift,@DonorAmountGift,@DonorAmountMatched,@DonorTypeGiftID,@DonorOrganizationID,@DonorRestrictionPurpose,@DonorStock,@DonorFamilyRelationshipYesNo,@DonorFamilyRelationship,@RecipientsOrganizationID,@RecipientsIRSCodeID,@RecipientsDateGift,@RecipientsAmountGift,@RecipientsAmountTaxDeductible,@RecipientsCopyDonorReceiptYesNo,@RecipientsFamilyRelationshipYesNo,@MatchingGiftActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @MatchingGiftID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateMatchingGiftById]
    @MatchingGiftID [int],
@MatchingGiftUserInfoStatusID [int],
@MatchingGiftUserInfoCompanyID [int],
@DonorEmployeeID [int],
@DonorDateGift [date],
@DonorAmountGift [decimal](18,2),
@DonorAmountMatched [decimal](18,2),
@DonorTypeGiftID [int],
@DonorOrganizationID [int],
@DonorRestrictionPurpose [nvarchar](50),
@DonorStock [nvarchar](50),
@DonorFamilyRelationshipYesNo [bit],
@DonorFamilyRelationship [nvarchar](50),
@RecipientsOrganizationID [int],
@RecipientsIRSCodeID [int],
@RecipientsDateGift [date],
@RecipientsAmountGift [decimal](18,2),
@RecipientsAmountTaxDeductible [decimal](18,2),
@RecipientsCopyDonorReceiptYesNo [bit],
@RecipientsFamilyRelationshipYesNo [bit],
@MatchingGiftActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[MatchingGift] SET
    [MatchingGiftUserInfoStatusID] = @MatchingGiftUserInfoStatusID,
[MatchingGiftUserInfoCompanyID] = @MatchingGiftUserInfoCompanyID,
[DonorEmployeeID] = @DonorEmployeeID,
[DonorDateGift] = @DonorDateGift,
[DonorAmountGift] = @DonorAmountGift,
[DonorAmountMatched] = @DonorAmountMatched,
[DonorTypeGiftID] = @DonorTypeGiftID,
[DonorOrganizationID] = @DonorOrganizationID,
[DonorRestrictionPurpose] = @DonorRestrictionPurpose,
[DonorStock] = @DonorStock,
[DonorFamilyRelationshipYesNo] = @DonorFamilyRelationshipYesNo,
[DonorFamilyRelationship] = @DonorFamilyRelationship,
[RecipientsOrganizationID] = @RecipientsOrganizationID,
[RecipientsIRSCodeID] = @RecipientsIRSCodeID,
[RecipientsDateGift] = @RecipientsDateGift,
[RecipientsAmountGift] = @RecipientsAmountGift,
[RecipientsAmountTaxDeductible] = @RecipientsAmountTaxDeductible,
[RecipientsCopyDonorReceiptYesNo] = @RecipientsCopyDonorReceiptYesNo,
[RecipientsFamilyRelationshipYesNo] = @RecipientsFamilyRelationshipYesNo,
[MatchingGiftActiveYesNo] = @MatchingGiftActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [MatchingGiftID] = @MatchingGiftID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteMatchingGiftById]
    @MatchingGiftID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[MatchingGift]
    WHERE [MatchingGiftID] = @MatchingGiftID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertMatchingGiftApproveById]
    @MatchingGiftApproveID [int] OUTPUT,
@MatchingGiftID [int],
@UserInfoID [int],
@UserInfoJobTitle [nvarchar](50),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[MatchingGiftApprove] ([MatchingGiftID],[UserInfoID],[UserInfoJobTitle], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@MatchingGiftID,@UserInfoID,@UserInfoJobTitle, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @MatchingGiftApproveID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateMatchingGiftApproveById]
    @MatchingGiftApproveID [int],
@MatchingGiftID [int],
@UserInfoID [int],
@UserInfoJobTitle [nvarchar](50),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[MatchingGiftApprove] SET
    [MatchingGiftID] = @MatchingGiftID,
[UserInfoID] = @UserInfoID,
[UserInfoJobTitle] = @UserInfoJobTitle,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [MatchingGiftApproveID] = @MatchingGiftApproveID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteMatchingGiftApproveById]
    @MatchingGiftApproveID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[MatchingGiftApprove]
    WHERE [MatchingGiftApproveID] = @MatchingGiftApproveID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertMatchingGiftLogById]
    @MatchingGiftLogID [int] OUTPUT,
@MatchingGiftID [int],
@LogMessage [varchar](2000),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[MatchingGiftLog] ([MatchingGiftID],[LogMessage], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@MatchingGiftID,@LogMessage, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @MatchingGiftLogID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateMatchingGiftLogById]
    @MatchingGiftLogID [int],
@MatchingGiftID [int],
@LogMessage [varchar](2000),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[MatchingGiftLog] SET
    [MatchingGiftID] = @MatchingGiftID,
[LogMessage] = @LogMessage,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [MatchingGiftLogID] = @MatchingGiftLogID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteMatchingGiftLogById]
    @MatchingGiftLogID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[MatchingGiftLog]
    WHERE [MatchingGiftLogID] = @MatchingGiftLogID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertRecipientsCategoryById]
    @RecipientsCategoryId [int] OUTPUT,
@RecipientsCategoryNumber [nvarchar](50),
@RecipientsCategoryName [nvarchar](100),
@RecipientsCategoryActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[RecipientsCategory] ([RecipientsCategoryNumber],[RecipientsCategoryName],[RecipientsCategoryActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@RecipientsCategoryNumber,@RecipientsCategoryName,@RecipientsCategoryActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @RecipientsCategoryId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateRecipientsCategoryById]
    @RecipientsCategoryId [int],
@RecipientsCategoryNumber [nvarchar](50),
@RecipientsCategoryName [nvarchar](100),
@RecipientsCategoryActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[RecipientsCategory] SET
    [RecipientsCategoryNumber] = @RecipientsCategoryNumber,
[RecipientsCategoryName] = @RecipientsCategoryName,
[RecipientsCategoryActiveYesNo] = @RecipientsCategoryActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [RecipientsCategoryId] = @RecipientsCategoryId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteRecipientsCategoryById]
    @RecipientsCategoryId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[RecipientsCategory]
    WHERE [RecipientsCategoryId] = @RecipientsCategoryId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertRecipientsOrganizationById]
    @RecipientsOrganizationId [int] OUTPUT,
@RecipientsCategoryId [int],
@RecipientsEIN [nvarchar](50),
@RecipientsOrganizationName [nvarchar](50),
@RecipientsAddress1 [nvarchar](60),
@RecipientsAddress2 [nvarchar](60),
@RecipientsCityStateZip [nvarchar](60),
@RecipientsTelephone [nvarchar](50),
@RecipientsEmailAddress [nvarchar](50),
@RecipientsWebsiteAddress [nvarchar](50),
@RecipientsOrganizationActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[RecipientsOrganization] ([RecipientsCategoryId],[RecipientsEIN],[RecipientsOrganizationName],[RecipientsAddress1],[RecipientsAddress2],[RecipientsCityStateZip],[RecipientsTelephone],[RecipientsEmailAddress],[RecipientsWebsiteAddress],[RecipientsOrganizationActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@RecipientsCategoryId,@RecipientsEIN,@RecipientsOrganizationName,@RecipientsAddress1,@RecipientsAddress2,@RecipientsCityStateZip,@RecipientsTelephone,@RecipientsEmailAddress,@RecipientsWebsiteAddress,@RecipientsOrganizationActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @RecipientsOrganizationId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateRecipientsOrganizationById]
    @RecipientsOrganizationId [int],
@RecipientsCategoryId [int],
@RecipientsEIN [nvarchar](50),
@RecipientsOrganizationName [nvarchar](50),
@RecipientsAddress1 [nvarchar](60),
@RecipientsAddress2 [nvarchar](60),
@RecipientsCityStateZip [nvarchar](60),
@RecipientsTelephone [nvarchar](50),
@RecipientsEmailAddress [nvarchar](50),
@RecipientsWebsiteAddress [nvarchar](50),
@RecipientsOrganizationActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[RecipientsOrganization] SET
    [RecipientsCategoryId] = @RecipientsCategoryId,
[RecipientsEIN] = @RecipientsEIN,
[RecipientsOrganizationName] = @RecipientsOrganizationName,
[RecipientsAddress1] = @RecipientsAddress1,
[RecipientsAddress2] = @RecipientsAddress2,
[RecipientsCityStateZip] = @RecipientsCityStateZip,
[RecipientsTelephone] = @RecipientsTelephone,
[RecipientsEmailAddress] = @RecipientsEmailAddress,
[RecipientsWebsiteAddress] = @RecipientsWebsiteAddress,
[RecipientsOrganizationActiveYesNo] = @RecipientsOrganizationActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [RecipientsOrganizationId] = @RecipientsOrganizationId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteRecipientsOrganizationById]
    @RecipientsOrganizationId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[RecipientsOrganization]
    WHERE [RecipientsOrganizationId] = @RecipientsOrganizationId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertTypeGiftById]
    @TypeGiftID [int] OUTPUT,
@TypeGiftName [nvarchar](50),
@TypeGiftActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[TypeGift] ([TypeGiftName],[TypeGiftActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@TypeGiftName,@TypeGiftActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @TypeGiftID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateTypeGiftById]
    @TypeGiftID [int],
@TypeGiftName [nvarchar](50),
@TypeGiftActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[TypeGift] SET
    [TypeGiftName] = @TypeGiftName,
[TypeGiftActiveYesNo] = @TypeGiftActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [TypeGiftID] = @TypeGiftID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteTypeGiftById]
    @TypeGiftID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[TypeGift]
    WHERE [TypeGiftID] = @TypeGiftID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoById]
    @UserInfoID [int] OUTPUT,
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfo] ([UserInfoUserIdentityName],[UserInfoUserName],[UserInfoFullName],[UserInfoEmailAddress],[UserInfoJobTitle],[UserInfoActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoUserIdentityName,@UserInfoUserName,@UserInfoFullName,@UserInfoEmailAddress,@UserInfoJobTitle,@UserInfoActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoById]
    @UserInfoID [int],
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfo] SET
    [UserInfoUserIdentityName] = @UserInfoUserIdentityName,
[UserInfoUserName] = @UserInfoUserName,
[UserInfoFullName] = @UserInfoFullName,
[UserInfoEmailAddress] = @UserInfoEmailAddress,
[UserInfoJobTitle] = @UserInfoJobTitle,
[UserInfoActiveYesNo] = @UserInfoActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoById]
    @UserInfoID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int] OUTPUT,
@UserInfoAccessLevelName [nvarchar](50),
@UserInfoAccessLevelNum [int],
@UserInfoAccessLevelActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoAccessLevel] ([UserInfoAccessLevelName],[UserInfoAccessLevelNum],[UserInfoAccessLevelActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoAccessLevelName,@UserInfoAccessLevelNum,@UserInfoAccessLevelActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoAccessLevelID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int],
@UserInfoAccessLevelName [nvarchar](50),
@UserInfoAccessLevelNum [int],
@UserInfoAccessLevelActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoAccessLevel] SET
    [UserInfoAccessLevelName] = @UserInfoAccessLevelName,
[UserInfoAccessLevelNum] = @UserInfoAccessLevelNum,
[UserInfoAccessLevelActiveYesNo] = @UserInfoAccessLevelActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoAccessLevelID] = @UserInfoAccessLevelID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoAccessLevel]
    WHERE [UserInfoAccessLevelID] = @UserInfoAccessLevelID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoCompanyById]
    @UserInfoCompanyID [int] OUTPUT,
@UserInfoCompanyName [nvarchar](200),
@UserInfoCompanyAddress1 [nvarchar](60),
@UserInfoCompanyAddress2 [nvarchar](60),
@UserInfoCompanyCityStateZip [nvarchar](60),
@UserInfoCompanyTelephone [nvarchar](50),
@UserInfoCompanyEmailAddress [nvarchar](50),
@UserInfoCountriesID [int],
@UserInfoCompanyActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoCompany] ([UserInfoCompanyName],[UserInfoCompanyAddress1],[UserInfoCompanyAddress2],[UserInfoCompanyCityStateZip],[UserInfoCompanyTelephone],[UserInfoCompanyEmailAddress],[UserInfoCountriesID],[UserInfoCompanyActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoCompanyName,@UserInfoCompanyAddress1,@UserInfoCompanyAddress2,@UserInfoCompanyCityStateZip,@UserInfoCompanyTelephone,@UserInfoCompanyEmailAddress,@UserInfoCountriesID,@UserInfoCompanyActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoCompanyID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoCompanyById]
    @UserInfoCompanyID [int],
@UserInfoCompanyName [nvarchar](200),
@UserInfoCompanyAddress1 [nvarchar](60),
@UserInfoCompanyAddress2 [nvarchar](60),
@UserInfoCompanyCityStateZip [nvarchar](60),
@UserInfoCompanyTelephone [nvarchar](50),
@UserInfoCompanyEmailAddress [nvarchar](50),
@UserInfoCountriesID [int],
@UserInfoCompanyActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoCompany] SET
    [UserInfoCompanyName] = @UserInfoCompanyName,
[UserInfoCompanyAddress1] = @UserInfoCompanyAddress1,
[UserInfoCompanyAddress2] = @UserInfoCompanyAddress2,
[UserInfoCompanyCityStateZip] = @UserInfoCompanyCityStateZip,
[UserInfoCompanyTelephone] = @UserInfoCompanyTelephone,
[UserInfoCompanyEmailAddress] = @UserInfoCompanyEmailAddress,
[UserInfoCountriesID] = @UserInfoCountriesID,
[UserInfoCompanyActiveYesNo] = @UserInfoCompanyActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoCompanyID] = @UserInfoCompanyID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoCompanyById]
    @UserInfoCompanyID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoCompany]
    WHERE [UserInfoCompanyID] = @UserInfoCompanyID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoCountriesById]
    @UserInfoCountriesID [int] OUTPUT,
@UserInfoCountriesName [nvarchar](50),
@UserInfoCountriesActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoCountries] ([UserInfoCountriesName],[UserInfoCountriesActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoCountriesName,@UserInfoCountriesActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoCountriesID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoCountriesById]
    @UserInfoCountriesID [int],
@UserInfoCountriesName [nvarchar](50),
@UserInfoCountriesActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoCountries] SET
    [UserInfoCountriesName] = @UserInfoCountriesName,
[UserInfoCountriesActiveYesNo] = @UserInfoCountriesActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoCountriesID] = @UserInfoCountriesID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoCountriesById]
    @UserInfoCountriesID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoCountries]
    WHERE [UserInfoCountriesID] = @UserInfoCountriesID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoStatusById]
    @UserInfoStatusID [int] OUTPUT,
@UserInfoStatusName [nvarchar](50),
@UserInfoStatusActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoStatus] ([UserInfoStatusName],[UserInfoStatusActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoStatusName,@UserInfoStatusActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoStatusID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoStatusById]
    @UserInfoStatusID [int],
@UserInfoStatusName [nvarchar](50),
@UserInfoStatusActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoStatus] SET
    [UserInfoStatusName] = @UserInfoStatusName,
[UserInfoStatusActiveYesNo] = @UserInfoStatusActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoStatusID] = @UserInfoStatusID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoStatusById]
    @UserInfoStatusID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @UserInfoStatusID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int] OUTPUT,
@UserInfoID [int],
@UserInfoAccessLevelID [int],
@UserInfoUserInfoAccessLevelXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoUserInfoAccessLevelXref] ([UserInfoID],[UserInfoAccessLevelID],[UserInfoUserInfoAccessLevelXrefActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoID,@UserInfoAccessLevelID,@UserInfoUserInfoAccessLevelXrefActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoUserInfoAccessLevelXrefID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int],
@UserInfoID [int],
@UserInfoAccessLevelID [int],
@UserInfoUserInfoAccessLevelXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoUserInfoAccessLevelXref] SET
    [UserInfoID] = @UserInfoID,
[UserInfoAccessLevelID] = @UserInfoAccessLevelID,
[UserInfoUserInfoAccessLevelXrefActiveYesNo] = @UserInfoUserInfoAccessLevelXrefActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoUserInfoAccessLevelXrefID] = @UserInfoUserInfoAccessLevelXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoUserInfoAccessLevelXref]
    WHERE [UserInfoUserInfoAccessLevelXrefID] = @UserInfoUserInfoAccessLevelXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int] OUTPUT,
@UserInfoID [int],
@UserInfoCompanyID [int],
@UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo [bit],
@UserInfoUserInfoCompanyXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoUserInfoCompanyXref] ([UserInfoID],[UserInfoCompanyID],[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo],[UserInfoUserInfoCompanyXrefActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoID,@UserInfoCompanyID,@UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,@UserInfoUserInfoCompanyXrefActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoUserInfoCompanyXrefID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int],
@UserInfoID [int],
@UserInfoCompanyID [int],
@UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo [bit],
@UserInfoUserInfoCompanyXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoUserInfoCompanyXref] SET
    [UserInfoID] = @UserInfoID,
[UserInfoCompanyID] = @UserInfoCompanyID,
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo] = @UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,
[UserInfoUserInfoCompanyXrefActiveYesNo] = @UserInfoUserInfoCompanyXrefActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoUserInfoCompanyXrefID] = @UserInfoUserInfoCompanyXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoUserInfoCompanyXref]
    WHERE [UserInfoUserInfoCompanyXrefID] = @UserInfoUserInfoCompanyXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetLoadUserInfoUserInfoCompanyXrefsById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    UUC.[UserInfoID],
    UUC.[UserInfoCompanyID],
    UC.[UserInfoCompanyName]
    FROM [dbo].[UserInfoUserInfoCompanyXref] UUC
    JOIN [dbo].[UserInfoCompany] UC ON UUC.UserInfoCompanyID = UC.UserInfoCompanyID
    WHERE  UUC.[UserInfoID] = @UserInfoID AND
    UUC.[UserInfoUserInfoCompanyXrefActiveYesNo] = 1
    ORDER BY [UserInfoCompanyName] ASC;

    END

    Go


  