CREATE TABLE [dbo].[tblBoard]
(
	[Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY, 
    [GameId] UNIQUEIDENTIFIER NOT NULL, 
    [Board_Height] INT NOT NULL, 
    [Board_Width] INT NOT NULL, 
    [Board_State] NVARCHAR(50) NOT NULL
    
)
