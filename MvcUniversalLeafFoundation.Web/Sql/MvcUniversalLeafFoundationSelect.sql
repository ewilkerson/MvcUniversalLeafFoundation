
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
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetEmployees]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [EmployeeID],
[EmployeeFullName],
[EmployeeHomeAddress],
[EmployeeCityStateZip],
[EmployeeEmailAddress],
[EmployeeActiveYesNo]
    FROM [dbo].[Employee]
    ORDER BY [EmployeeID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetEmployeeById]
    @EmployeeID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [EmployeeID],
[EmployeeFullName],
[EmployeeHomeAddress],
[EmployeeCityStateZip],
[EmployeeEmailAddress],
[EmployeeActiveYesNo]
    FROM [dbo].[Employee]
    WHERE [EmployeeID] = @EmployeeID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetIRSCodes]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [IRSCodeID],
[IRSCodeName],
[IRSCodeActiveYesNo]
    FROM [dbo].[IRSCode]
    ORDER BY [IRSCodeID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetIRSCodeById]
    @IRSCodeID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [IRSCodeID],
[IRSCodeName],
[IRSCodeActiveYesNo]
    FROM [dbo].[IRSCode]
    WHERE [IRSCodeID] = @IRSCodeID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetLoadUserInfos]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo],
[UserInfoAccessLevelID]
    FROM [dbo].[LoadUserInfo]
    ORDER BY [UserInfoID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetLoadUserInfoById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo],
[UserInfoAccessLevelID]
    FROM [dbo].[LoadUserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetMatchingGifts]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [MatchingGiftID],
[MatchingGiftUserInfoStatusID],
[MatchingGiftUserInfoCompanyID],
[DonorEmployeeID],
[DonorDateGift],
[DonorAmountGift],
[DonorAmountMatched],
[DonorTypeGiftID],
[DonorOrganizationID],
[DonorRestrictionPurpose],
[DonorStock],
[DonorFamilyRelationshipYesNo],
[DonorFamilyRelationship],
[RecipientsOrganizationID],
[RecipientsIRSCodeID],
[RecipientsDateGift],
[RecipientsAmountGift],
[RecipientsAmountTaxDeductible],
[RecipientsCopyDonorReceiptYesNo],
[RecipientsFamilyRelationshipYesNo],
[MatchingGiftActiveYesNo]
    FROM [dbo].[MatchingGift]
    ORDER BY [MatchingGiftID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetMatchingGiftById]
    @MatchingGiftID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [MatchingGiftID],
[MatchingGiftUserInfoStatusID],
[MatchingGiftUserInfoCompanyID],
[DonorEmployeeID],
[DonorDateGift],
[DonorAmountGift],
[DonorAmountMatched],
[DonorTypeGiftID],
[DonorOrganizationID],
[DonorRestrictionPurpose],
[DonorStock],
[DonorFamilyRelationshipYesNo],
[DonorFamilyRelationship],
[RecipientsOrganizationID],
[RecipientsIRSCodeID],
[RecipientsDateGift],
[RecipientsAmountGift],
[RecipientsAmountTaxDeductible],
[RecipientsCopyDonorReceiptYesNo],
[RecipientsFamilyRelationshipYesNo],
[MatchingGiftActiveYesNo]
    FROM [dbo].[MatchingGift]
    WHERE [MatchingGiftID] = @MatchingGiftID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetMatchingGiftApproves]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [MatchingGiftApproveID],
[MatchingGiftID],
[UserInfoID],
[UserInfoJobTitle]
    FROM [dbo].[MatchingGiftApprove]
    ORDER BY [MatchingGiftApproveID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetMatchingGiftApproveById]
    @MatchingGiftApproveID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [MatchingGiftApproveID],
[MatchingGiftID],
[UserInfoID],
[UserInfoJobTitle]
    FROM [dbo].[MatchingGiftApprove]
    WHERE [MatchingGiftApproveID] = @MatchingGiftApproveID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetMatchingGiftLogs]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [MatchingGiftLogID],
[MatchingGiftID],
[LogMessage]
    FROM [dbo].[MatchingGiftLog]
    ORDER BY [MatchingGiftLogID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetMatchingGiftLogById]
    @MatchingGiftLogID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [MatchingGiftLogID],
[MatchingGiftID],
[LogMessage]
    FROM [dbo].[MatchingGiftLog]
    WHERE [MatchingGiftLogID] = @MatchingGiftLogID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRecipientsCategorys]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RecipientsCategoryId],
[RecipientsCategoryNumber],
[RecipientsCategoryName],
[RecipientsCategoryActiveYesNo]
    FROM [dbo].[RecipientsCategory]
    ORDER BY [RecipientsCategoryId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRecipientsCategoryById]
    @RecipientsCategoryId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RecipientsCategoryId],
[RecipientsCategoryNumber],
[RecipientsCategoryName],
[RecipientsCategoryActiveYesNo]
    FROM [dbo].[RecipientsCategory]
    WHERE [RecipientsCategoryId] = @RecipientsCategoryId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRecipientsOrganizations]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RecipientsOrganizationId],
[RecipientsCategoryId],
[RecipientsEIN],
[RecipientsOrganizationName],
[RecipientsAddress1],
[RecipientsAddress2],
[RecipientsCityStateZip],
[RecipientsTelephone],
[RecipientsEmailAddress],
[RecipientsWebsiteAddress],
[RecipientsOrganizationActiveYesNo]
    FROM [dbo].[RecipientsOrganization]
    ORDER BY [RecipientsOrganizationId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRecipientsOrganizationById]
    @RecipientsOrganizationId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RecipientsOrganizationId],
[RecipientsCategoryId],
[RecipientsEIN],
[RecipientsOrganizationName],
[RecipientsAddress1],
[RecipientsAddress2],
[RecipientsCityStateZip],
[RecipientsTelephone],
[RecipientsEmailAddress],
[RecipientsWebsiteAddress],
[RecipientsOrganizationActiveYesNo]
    FROM [dbo].[RecipientsOrganization]
    WHERE [RecipientsOrganizationId] = @RecipientsOrganizationId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetTypeGifts]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [TypeGiftID],
[TypeGiftName],
[TypeGiftActiveYesNo]
    FROM [dbo].[TypeGift]
    ORDER BY [TypeGiftID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetTypeGiftById]
    @TypeGiftID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [TypeGiftID],
[TypeGiftName],
[TypeGiftActiveYesNo]
    FROM [dbo].[TypeGift]
    WHERE [TypeGiftID] = @TypeGiftID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfos]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo]
    FROM [dbo].[UserInfo]
    ORDER BY [UserInfoID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo]
    FROM [dbo].[UserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoAccessLevels]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoAccessLevelID],
[UserInfoAccessLevelName],
[UserInfoAccessLevelNum],
[UserInfoAccessLevelActiveYesNo]
    FROM [dbo].[UserInfoAccessLevel]
    ORDER BY [UserInfoAccessLevelID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoAccessLevelID],
[UserInfoAccessLevelName],
[UserInfoAccessLevelNum],
[UserInfoAccessLevelActiveYesNo]
    FROM [dbo].[UserInfoAccessLevel]
    WHERE [UserInfoAccessLevelID] = @UserInfoAccessLevelID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCompanys]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCompanyID],
[UserInfoCompanyName],
[UserInfoCompanyAddress1],
[UserInfoCompanyAddress2],
[UserInfoCompanyCityStateZip],
[UserInfoCompanyTelephone],
[UserInfoCompanyEmailAddress],
[UserInfoCountriesID],
[UserInfoCompanyActiveYesNo]
    FROM [dbo].[UserInfoCompany]
    ORDER BY [UserInfoCompanyID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCompanyById]
    @UserInfoCompanyID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCompanyID],
[UserInfoCompanyName],
[UserInfoCompanyAddress1],
[UserInfoCompanyAddress2],
[UserInfoCompanyCityStateZip],
[UserInfoCompanyTelephone],
[UserInfoCompanyEmailAddress],
[UserInfoCountriesID],
[UserInfoCompanyActiveYesNo]
    FROM [dbo].[UserInfoCompany]
    WHERE [UserInfoCompanyID] = @UserInfoCompanyID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCountriess]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCountriesID],
[UserInfoCountriesName],
[UserInfoCountriesActiveYesNo]
    FROM [dbo].[UserInfoCountries]
    ORDER BY [UserInfoCountriesID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCountriesById]
    @UserInfoCountriesID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCountriesID],
[UserInfoCountriesName],
[UserInfoCountriesActiveYesNo]
    FROM [dbo].[UserInfoCountries]
    WHERE [UserInfoCountriesID] = @UserInfoCountriesID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoStatuss]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoStatusID],
[UserInfoStatusName],
[UserInfoStatusActiveYesNo]
    FROM [dbo].[UserInfoStatus]
    ORDER BY [UserInfoStatusID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoStatusById]
    @UserInfoStatusID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoStatusID],
[UserInfoStatusName],
[UserInfoStatusActiveYesNo]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @UserInfoStatusID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoAccessLevelXrefs]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoAccessLevelXrefID],
[UserInfoID],
[UserInfoAccessLevelID],
[UserInfoUserInfoAccessLevelXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoAccessLevelXref]
    ORDER BY [UserInfoUserInfoAccessLevelXrefID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoAccessLevelXrefID],
[UserInfoID],
[UserInfoAccessLevelID],
[UserInfoUserInfoAccessLevelXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoAccessLevelXref]
    WHERE [UserInfoUserInfoAccessLevelXrefID] = @UserInfoUserInfoAccessLevelXrefID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoCompanyXrefs]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoCompanyXrefID],
[UserInfoID],
[UserInfoCompanyID],
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo],
[UserInfoUserInfoCompanyXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoCompanyXref]
    ORDER BY [UserInfoUserInfoCompanyXrefID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 6:22:28 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoCompanyXrefID],
[UserInfoID],
[UserInfoCompanyID],
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo],
[UserInfoUserInfoCompanyXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoCompanyXref]
    WHERE [UserInfoUserInfoCompanyXrefID] = @UserInfoUserInfoCompanyXrefID;

    END
    GO

  



  