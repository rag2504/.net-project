--------CREATE PROCEDURE [dbo].[PR_MOM_MeetingMember_SelectAll]
--------AS
--------BEGIN
--------    SELECT
--------        MM.MeetingMemberID,
--------        MM.MeetingID,
--------        M.MeetingDate,
--------        MM.StaffID,
--------        S.StaffName,
--------        MM.IsPresent,
--------        MM.Remarks,
--------        MM.Created,
--------        MM.Modified
--------    FROM [dbo].[MOM_MeetingMember] MM
--------    INNER JOIN [dbo].[MOM_Meetings] M
--------        ON M.MeetingID = MM.MeetingID
--------    INNER JOIN [dbo].[MOM_Staff] S
--------        ON S.StaffID = MM.StaffID
--------    ORDER BY
--------        M.MeetingDate DESC,
--------        S.StaffName
--------END




------CREATE PROCEDURE [dbo].[PR_MOM_MeetingMember_SelectByPK]
------    @MeetingMemberID INT
------AS
------BEGIN
------    SELECT
------        MM.MeetingMemberID,
------        MM.MeetingID,
------        M.MeetingDate,
------        MM.StaffID,
------        S.StaffName,
------        MM.IsPresent,
------        MM.Remarks,
------        MM.Created,
------        MM.Modified
------    FROM [dbo].[MOM_MeetingMember] MM
------    INNER JOIN [dbo].[MOM_Meetings] M
------        ON M.MeetingID = MM.MeetingID
------    INNER JOIN [dbo].[MOM_Staff] S
------        ON S.StaffID = MM.StaffID
------    WHERE MM.MeetingMemberID = @MeetingMemberID
------END



----CREATE PROCEDURE [dbo].[PR_MOM_MeetingMember_Insert]
----    @MeetingID INT,
----    @StaffID INT,
----    @IsPresent BIT,
----    @Remarks NVARCHAR(250),
----    @Created DATETIME,
----    @Modified DATETIME
----AS
----BEGIN
----    INSERT INTO [dbo].[MOM_MeetingMember]
----    (
----        MeetingID,
----        StaffID,
----        IsPresent,
----        Remarks,
----        Created,
----        Modified
----    )
----    VALUES
----    (
----        @MeetingID,
----        @StaffID,
----        @IsPresent,
----        @Remarks,
----        @Created,
----        @Modified
----    )
----END



--CREATE PROCEDURE [dbo].[PR_MOM_MeetingMember_UpdateByPK]
--    @MeetingMemberID INT,
--    @MeetingID INT,
--    @StaffID INT,
--    @IsPresent BIT,
--    @Remarks NVARCHAR(250),
--    @Created DATETIME,
--    @Modified DATETIME
--AS
--BEGIN
--    UPDATE [dbo].[MOM_MeetingMember]
--    SET
--        MeetingID = @MeetingID,
--        StaffID = @StaffID,
--        IsPresent = @IsPresent,
--        Remarks = @Remarks,
--        Created = @Created,
--        Modified = @Modified
--    WHERE MeetingMemberID = @MeetingMemberID
--END


CREATE PROCEDURE [dbo].[PR_MOM_MeetingMember_DeleteByPK]
    @MeetingMemberID INT
AS
BEGIN
    DELETE FROM [dbo].[MOM_MeetingMember]
    WHERE MeetingMemberID = @MeetingMemberID
END



SELECT name 
FROM sys.procedures
ORDER BY name;

