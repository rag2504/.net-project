--------CREATE PROCEDURE [dbo].[PR_MOM_Staff_SelectAll]
--------AS
--------BEGIN
--------    SELECT
--------        S.StaffID,
--------        S.StaffName,
--------        S.DepartmentID,
--------        D.DepartmentName,
--------        S.MobileNo,
--------        S.EmailAddress,
--------        S.Remarks,
--------        S.Created,
--------        S.Modified
--------    FROM [dbo].[MOM_Staff] S
--------    INNER JOIN [dbo].[MOM_Department] D
--------        ON D.DepartmentID = S.DepartmentID
--------    ORDER BY
--------        D.DepartmentName,
--------        S.StaffName
--------END


------CREATE PROCEDURE [dbo].[PR_MOM_Staff_SelectByPK]
------    @StaffID INT
------AS
------BEGIN
------    SELECT
------        S.StaffID,
------        S.StaffName,
------        S.DepartmentID,
------        D.DepartmentName,
------        S.MobileNo,
------        S.EmailAddress,
------        S.Remarks,
------        S.Created,
------        S.Modified
------    FROM [dbo].[MOM_Staff] S
------    INNER JOIN [dbo].[MOM_Department] D
------        ON D.DepartmentID = S.DepartmentID
------    WHERE S.StaffID = @StaffID
------END


----CREATE PROCEDURE [dbo].[PR_MOM_Staff_Insert]
----    @DepartmentID INT,
----    @StaffName NVARCHAR(50),
----    @MobileNo NVARCHAR(20),
----    @EmailAddress NVARCHAR(50),
----    @Remarks NVARCHAR(250),
----    @Created DATETIME,
----    @Modified DATETIME
----AS
----BEGIN
----    INSERT INTO [dbo].[MOM_Staff]
----    (
----        DepartmentID,
----        StaffName,
----        MobileNo,
----        EmailAddress,
----        Remarks,
----        Created,
----        Modified
----    )
----    VALUES
----    (
----        @DepartmentID,
----        @StaffName,
----        @MobileNo,
----        @EmailAddress,
----        @Remarks,
----        @Created,
----        @Modified
----    )
----END



--CREATE PROCEDURE [dbo].[PR_MOM_Staff_UpdateByPK]
--    @StaffID INT,
--    @DepartmentID INT,
--    @StaffName NVARCHAR(50),
--    @MobileNo NVARCHAR(20),
--    @EmailAddress NVARCHAR(50),
--    @Remarks NVARCHAR(250),
--    @Created DATETIME,
--    @Modified DATETIME
--AS
--BEGIN
--    UPDATE [dbo].[MOM_Staff]
--    SET
--        DepartmentID = @DepartmentID,
--        StaffName = @StaffName,
--        MobileNo = @MobileNo,
--        EmailAddress = @EmailAddress,
--        Remarks = @Remarks,
--        Created = @Created,
--        Modified = @Modified
--    WHERE StaffID = @StaffID
--END



CREATE PROCEDURE [dbo].[PR_MOM_Staff_DeleteByPK]
    @StaffID INT
AS
BEGIN
    DELETE FROM [dbo].[MOM_Staff]
    WHERE StaffID = @StaffID
END


SELECT *
FROM sys.procedures;

SELECT name 
FROM sys.procedures
ORDER BY name;

