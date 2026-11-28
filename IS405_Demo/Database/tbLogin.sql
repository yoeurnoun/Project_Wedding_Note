USE [IS405_E]
GO

/****** Object:  Table [dbo].[tbLogin]    Script Date: 9/15/2024 8:19:34 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tbLogin](
	[DocEntry] [int] IDENTITY(1,1) NOT NULL,
	[Password] [nvarchar](50) NULL
) ON [PRIMARY]
GO

