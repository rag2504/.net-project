--1 SelectAll Procedure

CREATE PROCEDURE [dbo].[PR_MOM_MeetingType_SelectAll]
AS
BEGIN
    SELECT
        [dbo].[MOM_MeetingType].[MeetingTypeID],
        [dbo].[MOM_MeetingType].[MeetingTypeName],
        [dbo].[MOM_MeetingType].[Remarks],
        [dbo].[MOM_MeetingType].[Created],
        [dbo].[MOM_MeetingType].[Modified]
    FROM [dbo].[MOM_MeetingType]
    ORDER BY [dbo].[MOM_MeetingType].[MeetingTypeName]
END


--2 SelectByPK Procedure

CREATE PROCEDURE [dbo].[PR_MOM_MeetingType_SelectByPK]
    @MeetingTypeID int
AS
BEGIN
    SELECT
        [MOM_MeetingType].[MeetingTypeID],
        [MOM_MeetingType].[MeetingTypeName],
        [MOM_MeetingType].[Remarks],
        [MOM_MeetingType].[Created],
        [MOM_MeetingType].[Modified]
    FROM [dbo].[MOM_MeetingType]
    WHERE [MOM_MeetingType].[MeetingTypeID] = @MeetingTypeID
END


--3  Insert Procedure

CREATE PROCEDURE [dbo].[PR_MOM_MeetingType_Insert]
    @MeetingTypeName nvarchar(100),
    @Remarks nvarchar(100),
    @Created datetime,
    @Modified datetime
AS
BEGIN
    INSERT INTO [dbo].[MOM_MeetingType]
    (
        [MeetingTypeName],
        [Remarks],
        [Created],
        [Modified]
    )
    VALUES
    (
        @MeetingTypeName,
        @Remarks,
        @Created,
        @Modified
    )
END

--4 UpdateByPK Procedure

CREATE PROCEDURE [dbo].[PR_MOM_MeetingType_UpdateByPK]
    @MeetingTypeID int,
    @MeetingTypeName nvarchar(100),
    @Remarks nvarchar(100),
    @Created datetime,
    @Modified datetime
AS
BEGIN
    UPDATE [dbo].[MOM_MeetingType]
    SET
        [MeetingTypeName] = @MeetingTypeName,
        [Remarks] = @Remarks,
        [Created] = @Created,
        [Modified] = @Modified
    WHERE [MOM_MeetingType].[MeetingTypeID] = @MeetingTypeID
END


--5 DeleteByPK Procedure

CREATE PROCEDURE [dbo].[PR_MOM_MeetingType_DeleteByPK]
    @MeetingTypeID int
AS
BEGIN
    DELETE FROM [dbo].[MOM_MeetingType]
    WHERE [MOM_MeetingType].[MeetingTypeID] = @MeetingTypeID
END
