
--1. SelectAll Procedure (For List Page)

CREATE PROCEDURE [dbo].[PR_MOM_Department_SelectAll]
AS
BEGIN
    SELECT
        [dbo].[MOM_Department].[DepartmentID],
        [dbo].[MOM_Department].[DepartmentName],
        [dbo].[MOM_Department].[Created],
        [dbo].[MOM_Department].[Modified]
    FROM [dbo].[MOM_Department]
    ORDER BY [dbo].[MOM_Department].[DepartmentName]
END


--2. SelectByPK Procedure
go 
CREATE or alter PROCEDURE [dbo].[PR_MOM_Department_SelectByPK]
    @DepartmentID int
AS
BEGIN
    SELECT
        [dbo].[MOM_Department].[DepartmentID],
        [dbo].[MOM_Department].[DepartmentName],
        [dbo].[MOM_Department].[Created],
        [dbo].[MOM_Department].[Modified]
    FROM [dbo].[MOM_Department]
    WHERE [dbo].[MOM_Department].[DepartmentID] = @DepartmentID
END


--3 Insert Procedure

go
CREATE PROCEDURE [dbo].[PR_MOM_Department_Insert]
    @DepartmentName nvarchar(100),
    @Created datetime,
    @Modified datetime
AS
BEGIN
    INSERT INTO [dbo].[MOM_Department]
    (
        [DepartmentName],
        [Created],
        [Modified]
    )
    VALUES
    (
        @DepartmentName,
        @Created,
        @Modified
    )
END


--4  UpdateByPK Procedure

CREATE PROCEDURE [dbo].[PR_MOM_Department_UpdateByPK]
    @DepartmentID int,
    @DepartmentName nvarchar(100),
    @Created datetime,
    @Modified datetime
AS
BEGIN
    UPDATE [dbo].[MOM_Department]
    SET
        [DepartmentName] = @DepartmentName,
        [Created] = @Created,
        [Modified] = @Modified
    WHERE [dbo].[MOM_Department].[DepartmentID] = @DepartmentID
END

--5 DeleteByPK Procedure

CREATE PROCEDURE [dbo].[PR_MOM_Department_DeleteByPK]
    @DepartmentID int
AS
BEGIN
    DELETE
    FROM [dbo].[MOM_Department]
    WHERE [dbo].[MOM_Department].[DepartmentID] = @DepartmentID
END
