
    USE [UniversalLeafFoundationDb]
    GO

    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    
    ALTER TABLE [dbo].[Employee] DROP CONSTRAINT [DF_Employee_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Employee]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Employee]') AND type in (N'U'))
    DROP TABLE [dbo].[Employee]
    GO

    /****** Object:  Table [dbo].[Employee]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Employee](
    [EmployeeID] [int] IDENTITY(1, 1) NOT NULL,
[EmployeeFullName] [nvarchar](50) NOT NULL,
[EmployeeHomeAddress] [nvarchar](50) NOT NULL,
[EmployeeCityStateZip] [nvarchar](50) NOT NULL,
[EmployeeEmailAddress] [nvarchar](50) NOT NULL,
[EmployeeActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Employee] PRIMARY KEY CLUSTERED
    (
    [EmployeeID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Employee] ADD  CONSTRAINT [DF_Employee_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[IRSCode] DROP CONSTRAINT [DF_IRSCode_UpdateDate]
    GO

    /****** Object:  Table [dbo].[IRSCode]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[IRSCode]') AND type in (N'U'))
    DROP TABLE [dbo].[IRSCode]
    GO

    /****** Object:  Table [dbo].[IRSCode]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[IRSCode](
    [IRSCodeID] [int] IDENTITY(1, 1) NOT NULL,
[IRSCodeName] [nvarchar](50) NOT NULL,
[IRSCodeActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_IRSCode] PRIMARY KEY CLUSTERED
    (
    [IRSCodeID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[IRSCode] ADD  CONSTRAINT [DF_IRSCode_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[LoadUserInfo] DROP CONSTRAINT [DF_LoadUserInfo_UpdateDate]
    GO

    /****** Object:  Table [dbo].[LoadUserInfo]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LoadUserInfo]') AND type in (N'U'))
    DROP TABLE [dbo].[LoadUserInfo]
    GO

    /****** Object:  Table [dbo].[LoadUserInfo]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[LoadUserInfo](
    [UserInfoID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoUserIdentityName] [nvarchar](50) NOT NULL,
[UserInfoUserName] [nvarchar](50) NOT NULL,
[UserInfoFullName] [nvarchar](50) NOT NULL,
[UserInfoEmailAddress] [nvarchar](50) NOT NULL,
[UserInfoJobTitle] [nvarchar](50) NOT NULL,
[UserInfoActiveYesNo] [bit] NOT NULL,
[UserInfoAccessLevelID] [int] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_LoadUserInfo] PRIMARY KEY CLUSTERED
    (
    [UserInfoID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[LoadUserInfo] ADD  CONSTRAINT [DF_LoadUserInfo_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[MatchingGift] DROP CONSTRAINT [DF_MatchingGift_UpdateDate]
    GO

    /****** Object:  Table [dbo].[MatchingGift]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MatchingGift]') AND type in (N'U'))
    DROP TABLE [dbo].[MatchingGift]
    GO

    /****** Object:  Table [dbo].[MatchingGift]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[MatchingGift](
    [MatchingGiftID] [int] IDENTITY(1, 1) NOT NULL,
[MatchingGiftUserInfoStatusID] [int] NOT NULL,
[MatchingGiftUserInfoCompanyID] [int] NOT NULL,
[DonorEmployeeID] [int] NOT NULL,
[DonorDateGift] [date] NOT NULL,
[DonorAmountGift] [decimal](18,2) NOT NULL,
[DonorAmountMatched] [decimal](18,2) NOT NULL,
[DonorTypeGiftID] [int] NOT NULL,
[DonorOrganizationID] [int] NOT NULL,
[DonorRestrictionPurpose] [nvarchar](50) NOT NULL,
[DonorStock] [nvarchar](50) NOT NULL,
[DonorFamilyRelationshipYesNo] [bit] NOT NULL,
[DonorFamilyRelationship] [nvarchar](50) NOT NULL,
[RecipientsOrganizationID] [int] NOT NULL,
[RecipientsIRSCodeID] [int] NOT NULL,
[RecipientsDateGift] [date] NOT NULL,
[RecipientsAmountGift] [decimal](18,2) NOT NULL,
[RecipientsAmountTaxDeductible] [decimal](18,2) NOT NULL,
[RecipientsCopyDonorReceiptYesNo] [bit] NOT NULL,
[RecipientsFamilyRelationshipYesNo] [bit] NOT NULL,
[MatchingGiftActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_MatchingGift] PRIMARY KEY CLUSTERED
    (
    [MatchingGiftID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[MatchingGift] ADD  CONSTRAINT [DF_MatchingGift_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[MatchingGiftApprove] DROP CONSTRAINT [DF_MatchingGiftApprove_UpdateDate]
    GO

    /****** Object:  Table [dbo].[MatchingGiftApprove]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MatchingGiftApprove]') AND type in (N'U'))
    DROP TABLE [dbo].[MatchingGiftApprove]
    GO

    /****** Object:  Table [dbo].[MatchingGiftApprove]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[MatchingGiftApprove](
    [MatchingGiftApproveID] [int] IDENTITY(1, 1) NOT NULL,
[MatchingGiftID] [int] NOT NULL,
[UserInfoID] [int] NOT NULL,
[UserInfoJobTitle] [nvarchar](50) NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_MatchingGiftApprove] PRIMARY KEY CLUSTERED
    (
    [MatchingGiftApproveID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[MatchingGiftApprove] ADD  CONSTRAINT [DF_MatchingGiftApprove_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[MatchingGiftLog] DROP CONSTRAINT [DF_MatchingGiftLog_UpdateDate]
    GO

    /****** Object:  Table [dbo].[MatchingGiftLog]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[MatchingGiftLog]') AND type in (N'U'))
    DROP TABLE [dbo].[MatchingGiftLog]
    GO

    /****** Object:  Table [dbo].[MatchingGiftLog]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[MatchingGiftLog](
    [MatchingGiftLogID] [int] IDENTITY(1, 1) NOT NULL,
[MatchingGiftID] [int] NOT NULL,
[LogMessage] [varchar](2000) NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_MatchingGiftLog] PRIMARY KEY CLUSTERED
    (
    [MatchingGiftLogID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[MatchingGiftLog] ADD  CONSTRAINT [DF_MatchingGiftLog_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[RecipientsCategory] DROP CONSTRAINT [DF_RecipientsCategory_UpdateDate]
    GO

    /****** Object:  Table [dbo].[RecipientsCategory]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RecipientsCategory]') AND type in (N'U'))
    DROP TABLE [dbo].[RecipientsCategory]
    GO

    /****** Object:  Table [dbo].[RecipientsCategory]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[RecipientsCategory](
    [RecipientsCategoryId] [int] IDENTITY(1, 1) NOT NULL,
[RecipientsCategoryNumber] [nvarchar](50) NOT NULL,
[RecipientsCategoryName] [nvarchar](100) NOT NULL,
[RecipientsCategoryActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_RecipientsCategory] PRIMARY KEY CLUSTERED
    (
    [RecipientsCategoryId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[RecipientsCategory] ADD  CONSTRAINT [DF_RecipientsCategory_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[RecipientsOrganization] DROP CONSTRAINT [DF_RecipientsOrganization_UpdateDate]
    GO

    /****** Object:  Table [dbo].[RecipientsOrganization]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RecipientsOrganization]') AND type in (N'U'))
    DROP TABLE [dbo].[RecipientsOrganization]
    GO

    /****** Object:  Table [dbo].[RecipientsOrganization]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[RecipientsOrganization](
    [RecipientsOrganizationId] [int] IDENTITY(1, 1) NOT NULL,
[RecipientsCategoryId] [int] NOT NULL,
[RecipientsEIN] [nvarchar](50) NOT NULL,
[RecipientsOrganizationName] [nvarchar](50) NOT NULL,
[RecipientsAddress1] [nvarchar](60) NOT NULL,
[RecipientsAddress2] [nvarchar](60) NOT NULL,
[RecipientsCityStateZip] [nvarchar](60) NOT NULL,
[RecipientsTelephone] [nvarchar](50) NOT NULL,
[RecipientsEmailAddress] [nvarchar](50) NOT NULL,
[RecipientsWebsiteAddress] [nvarchar](50) NOT NULL,
[RecipientsOrganizationActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_RecipientsOrganization] PRIMARY KEY CLUSTERED
    (
    [RecipientsOrganizationId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[RecipientsOrganization] ADD  CONSTRAINT [DF_RecipientsOrganization_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[TypeGift] DROP CONSTRAINT [DF_TypeGift_UpdateDate]
    GO

    /****** Object:  Table [dbo].[TypeGift]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TypeGift]') AND type in (N'U'))
    DROP TABLE [dbo].[TypeGift]
    GO

    /****** Object:  Table [dbo].[TypeGift]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[TypeGift](
    [TypeGiftID] [int] IDENTITY(1, 1) NOT NULL,
[TypeGiftName] [nvarchar](50) NULL,
[TypeGiftActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_TypeGift] PRIMARY KEY CLUSTERED
    (
    [TypeGiftID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[TypeGift] ADD  CONSTRAINT [DF_TypeGift_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfo] DROP CONSTRAINT [DF_UserInfo_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfo]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfo]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfo]
    GO

    /****** Object:  Table [dbo].[UserInfo]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfo](
    [UserInfoID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoUserIdentityName] [nvarchar](50) NOT NULL,
[UserInfoUserName] [nvarchar](50) NOT NULL,
[UserInfoFullName] [nvarchar](50) NOT NULL,
[UserInfoEmailAddress] [nvarchar](50) NOT NULL,
[UserInfoJobTitle] [nvarchar](50) NOT NULL,
[UserInfoActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfo] PRIMARY KEY CLUSTERED
    (
    [UserInfoID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfo] ADD  CONSTRAINT [DF_UserInfo_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoAccessLevel] DROP CONSTRAINT [DF_UserInfoAccessLevel_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoAccessLevel]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoAccessLevel]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoAccessLevel]
    GO

    /****** Object:  Table [dbo].[UserInfoAccessLevel]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoAccessLevel](
    [UserInfoAccessLevelID] [int] NOT NULL,
[UserInfoAccessLevelName] [nvarchar](50) NOT NULL,
[UserInfoAccessLevelNum] [int] NOT NULL,
[UserInfoAccessLevelActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoAccessLevel] PRIMARY KEY CLUSTERED
    (
    [UserInfoAccessLevelID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoAccessLevel] ADD  CONSTRAINT [DF_UserInfoAccessLevel_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoCompany] DROP CONSTRAINT [DF_UserInfoCompany_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoCompany]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoCompany]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoCompany]
    GO

    /****** Object:  Table [dbo].[UserInfoCompany]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoCompany](
    [UserInfoCompanyID] [int] NOT NULL,
[UserInfoCompanyName] [nvarchar](200) NOT NULL,
[UserInfoCompanyAddress1] [nvarchar](60) NOT NULL,
[UserInfoCompanyAddress2] [nvarchar](60) NOT NULL,
[UserInfoCompanyCityStateZip] [nvarchar](60) NOT NULL,
[UserInfoCompanyTelephone] [nvarchar](50) NOT NULL,
[UserInfoCompanyEmailAddress] [nvarchar](50) NOT NULL,
[UserInfoCountriesID] [int] NULL,
[UserInfoCompanyActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoCompany] PRIMARY KEY CLUSTERED
    (
    [UserInfoCompanyID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoCompany] ADD  CONSTRAINT [DF_UserInfoCompany_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoCountries] DROP CONSTRAINT [DF_UserInfoCountries_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoCountries]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoCountries]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoCountries]
    GO

    /****** Object:  Table [dbo].[UserInfoCountries]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoCountries](
    [UserInfoCountriesID] [int] NOT NULL,
[UserInfoCountriesName] [nvarchar](50) NOT NULL,
[UserInfoCountriesActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoCountries] PRIMARY KEY CLUSTERED
    (
    [UserInfoCountriesID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoCountries] ADD  CONSTRAINT [DF_UserInfoCountries_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoStatus] DROP CONSTRAINT [DF_UserInfoStatus_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoStatus]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoStatus]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoStatus]
    GO

    /****** Object:  Table [dbo].[UserInfoStatus]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoStatus](
    [UserInfoStatusID] [int] NOT NULL,
[UserInfoStatusName] [nvarchar](50) NOT NULL,
[UserInfoStatusActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoStatus] PRIMARY KEY CLUSTERED
    (
    [UserInfoStatusID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoStatus] ADD  CONSTRAINT [DF_UserInfoStatus_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoUserInfoAccessLevelXref] DROP CONSTRAINT [DF_UserInfoUserInfoAccessLevelXref_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoAccessLevelXref]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoUserInfoAccessLevelXref]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoUserInfoAccessLevelXref]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoAccessLevelXref]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoUserInfoAccessLevelXref](
    [UserInfoUserInfoAccessLevelXrefID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoID] [int] NOT NULL,
[UserInfoAccessLevelID] [int] NOT NULL,
[UserInfoUserInfoAccessLevelXrefActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoUserInfoAccessLevelXref] PRIMARY KEY CLUSTERED
    (
    [UserInfoUserInfoAccessLevelXrefID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoUserInfoAccessLevelXref] ADD  CONSTRAINT [DF_UserInfoUserInfoAccessLevelXref_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoUserInfoCompanyXref] DROP CONSTRAINT [DF_UserInfoUserInfoCompanyXref_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoCompanyXref]    Script Date: 12/17/2026 6:22:28 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoUserInfoCompanyXref]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoUserInfoCompanyXref]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoCompanyXref]    Script Date: 12/17/2026 6:22:28 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoUserInfoCompanyXref](
    [UserInfoUserInfoCompanyXrefID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoID] [int] NOT NULL,
[UserInfoCompanyID] [int] NOT NULL,
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo] [bit] NOT NULL,
[UserInfoUserInfoCompanyXrefActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoUserInfoCompanyXref] PRIMARY KEY CLUSTERED
    (
    [UserInfoUserInfoCompanyXrefID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoUserInfoCompanyXref] ADD  CONSTRAINT [DF_UserInfoUserInfoCompanyXref_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  



  