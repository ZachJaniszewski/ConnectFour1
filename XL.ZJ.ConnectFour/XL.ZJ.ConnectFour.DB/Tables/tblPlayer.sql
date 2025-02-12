CREATE TABLE [dbo].[tblPlayer]
(
	[Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY, 
    [UserName] NVARCHAR(50) NOT NULL, 
    [Password] NCHAR(10) NOT NULL, 
    [Wins] INT NULL, 
    [Losses] INT NULL, 
    [Draws] INT NULL 
)
