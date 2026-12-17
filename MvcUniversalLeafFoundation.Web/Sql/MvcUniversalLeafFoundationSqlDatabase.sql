
    USE [master]
    GO

    /****** Object:  Database [Log4Exception]    Script Date: 12/17/2026 6:22:28 PM ******/
    DROP DATABASE [Log4Exception]
    GO

    /****** Object:  Database [Log4Exception]    Script Date: 12/17/2026 6:22:28 PM ******/
    CREATE DATABASE [Log4Exception]
    CONTAINMENT = NONE
    ON  PRIMARY
    ( NAME = N'Log4Exception', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\Log4Exception.mdf' , SIZE = 73728KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
    LOG ON
    ( NAME = N'Log4Exception_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\Log4Exception_log.ldf' , SIZE = 73728KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
    WITH CATALOG_COLLATION = DATABASE_DEFAULT
    GO

    IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
    begin
    EXEC [Log4Exception].[dbo].[sp_fulltext_database] @action = 'enable'
    end
    GO

    ALTER DATABASE [Log4Exception] SET ANSI_NULL_DEFAULT OFF
    GO

    ALTER DATABASE [Log4Exception] SET ANSI_NULLS OFF
    GO

    ALTER DATABASE [Log4Exception] SET ANSI_PADDING OFF
    GO

    ALTER DATABASE [Log4Exception] SET ANSI_WARNINGS OFF
    GO

    ALTER DATABASE [Log4Exception] SET ARITHABORT OFF
    GO

    ALTER DATABASE [Log4Exception] SET AUTO_CLOSE OFF
    GO

    ALTER DATABASE [Log4Exception] SET AUTO_SHRINK OFF
    GO

    ALTER DATABASE [Log4Exception] SET AUTO_UPDATE_STATISTICS ON
    GO

    ALTER DATABASE [Log4Exception] SET CURSOR_CLOSE_ON_COMMIT OFF
    GO

    ALTER DATABASE [Log4Exception] SET CURSOR_DEFAULT  GLOBAL
    GO

    ALTER DATABASE [Log4Exception] SET CONCAT_NULL_YIELDS_NULL OFF
    GO

    ALTER DATABASE [Log4Exception] SET NUMERIC_ROUNDABORT OFF
    GO

    ALTER DATABASE [Log4Exception] SET QUOTED_IDENTIFIER OFF
    GO

    ALTER DATABASE [Log4Exception] SET RECURSIVE_TRIGGERS OFF
    GO

    ALTER DATABASE [Log4Exception] SET  DISABLE_BROKER
    GO

    ALTER DATABASE [Log4Exception] SET AUTO_UPDATE_STATISTICS_ASYNC OFF
    GO

    ALTER DATABASE [Log4Exception] SET DATE_CORRELATION_OPTIMIZATION OFF
    GO

    ALTER DATABASE [Log4Exception] SET TRUSTWORTHY OFF
    GO

    ALTER DATABASE [Log4Exception] SET ALLOW_SNAPSHOT_ISOLATION OFF
    GO

    ALTER DATABASE [Log4Exception] SET PARAMETERIZATION SIMPLE
    GO

    ALTER DATABASE [Log4Exception] SET READ_COMMITTED_SNAPSHOT OFF
    GO

    ALTER DATABASE [Log4Exception] SET HONOR_BROKER_PRIORITY OFF
    GO

    ALTER DATABASE [Log4Exception] SET RECOVERY FULL
    GO

    ALTER DATABASE [Log4Exception] SET  MULTI_USER
    GO

    ALTER DATABASE [Log4Exception] SET PAGE_VERIFY CHECKSUM
    GO

    ALTER DATABASE [Log4Exception] SET DB_CHAINING OFF
    GO

    ALTER DATABASE [Log4Exception] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF )
    GO

    ALTER DATABASE [Log4Exception] SET TARGET_RECOVERY_TIME = 60 SECONDS
    GO

    ALTER DATABASE [Log4Exception] SET DELAYED_DURABILITY = DISABLED
    GO

    ALTER DATABASE [Log4Exception] SET ACCELERATED_DATABASE_RECOVERY = OFF
    GO

    ALTER DATABASE [Log4Exception] SET QUERY_STORE = OFF
    GO

    ALTER DATABASE [Log4Exception] SET  READ_WRITE
    GO

    /****** Object:  Database [UniversalLeafFoundationDb]    Script Date: 12/17/2026 6:22:28 PM ******/
    DROP DATABASE [UniversalLeafFoundationDb]
    GO

    /****** Object:  Database [UniversalLeafFoundationDb]    Script Date: 12/17/2026 6:22:28 PM ******/
    CREATE DATABASE [UniversalLeafFoundationDb]
    CONTAINMENT = NONE
    ON  PRIMARY
    ( NAME = N'UniversalLeafFoundationDb', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\UniversalLeafFoundationDb.mdf' , SIZE = 73728KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
    LOG ON
    ( NAME = N'UniversalLeafFoundationDb_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.MSSQLSERVER\MSSQL\DATA\UniversalLeafFoundationDb_log.ldf' , SIZE = 139264KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
    WITH CATALOG_COLLATION = DATABASE_DEFAULT
    GO

    IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
    begin
    EXEC [UniversalLeafFoundationDb].[dbo].[sp_fulltext_database] @action = 'enable'
    end
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET ANSI_NULL_DEFAULT OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET ANSI_NULLS OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET ANSI_PADDING OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET ANSI_WARNINGS OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET ARITHABORT OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET AUTO_CLOSE OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET AUTO_SHRINK OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET AUTO_UPDATE_STATISTICS ON
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET CURSOR_CLOSE_ON_COMMIT OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET CURSOR_DEFAULT  GLOBAL
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET CONCAT_NULL_YIELDS_NULL OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET NUMERIC_ROUNDABORT OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET QUOTED_IDENTIFIER OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET RECURSIVE_TRIGGERS OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET  DISABLE_BROKER
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET AUTO_UPDATE_STATISTICS_ASYNC OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET DATE_CORRELATION_OPTIMIZATION OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET TRUSTWORTHY OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET ALLOW_SNAPSHOT_ISOLATION OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET PARAMETERIZATION SIMPLE
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET READ_COMMITTED_SNAPSHOT OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET HONOR_BROKER_PRIORITY OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET RECOVERY FULL
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET  MULTI_USER
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET PAGE_VERIFY CHECKSUM
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET DB_CHAINING OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF )
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET TARGET_RECOVERY_TIME = 60 SECONDS
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET DELAYED_DURABILITY = DISABLED
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET ACCELERATED_DATABASE_RECOVERY = OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET QUERY_STORE = OFF
    GO

    ALTER DATABASE [UniversalLeafFoundationDb] SET  READ_WRITE
    GO

  