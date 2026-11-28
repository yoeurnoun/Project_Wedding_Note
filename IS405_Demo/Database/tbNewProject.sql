USE [IS405_E]
GO

/****** Object:  Table [dbo].[tbNewProject]    Script Date: 9/15/2024 8:19:57 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tbNewProject](
	[DocEntry] [int] IDENTITY(1,1) NOT NULL,
	[ProjectType] [nvarchar](50) NULL,
	[ProjectName] [nvarchar](50) NULL
) ON [PRIMARY]
GO

