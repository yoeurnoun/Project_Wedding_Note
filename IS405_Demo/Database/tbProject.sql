USE [IS405_E]
GO

/****** Object:  Table [dbo].[tbProject]    Script Date: 9/15/2024 8:20:12 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[tbProject](
	[DocEntry] [int] IDENTITY(1,1) NOT NULL,
	[IDNo] [nvarchar](50) NULL,
	[Name] [nvarchar](50) NULL,
	[Address] [nvarchar](50) NULL,
	[KH] [float] NULL,
	[USD] [float] NULL,
	[Other] [nvarchar](50) NULL,
	[ProjectType] [nchar](10) NULL,
	[ProjectCode] [int] NULL,
 CONSTRAINT [PK_tbProject] PRIMARY KEY CLUSTERED 
(
	[DocEntry] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

