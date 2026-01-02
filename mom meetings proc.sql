--1 SelectAll (WITH INNER JOINS + Only Necessary Fields)

CREATE PROCEDURE [dbo].[PR_MOM_Meetings_SelectAll]
AS
BEGIN
    SELECT
        M.MeetingID,
        M.MeetingDate,
        M.MeetingVenueID,
        V.MeetingVenueName,
        M.MeetingTypeID,
        T.MeetingTypeName,
        M.DepartmentID,
        D.DepartmentName,
        M.MeetingDescription,
        M.DocumentPath,
        M.Created,
        M.Modified,
        M.IsCancelled,
        M.CancellationDateTime,
        M.CancellationReason
    FROM [dbo].[MOM_Meetings] M
    INNER JOIN [dbo].[MOM_MeetingVenue] V 
        ON V.MeetingVenueID = M.MeetingVenueID
    INNER JOIN [dbo].[MOM_MeetingType] T
        ON T.MeetingTypeID = M.MeetingTypeID
    INNER JOIN [dbo].[MOM_Department] D
        ON D.DepartmentID = M.DepartmentID
    ORDER BY M.MeetingDate DESC
END



CREATE PROCEDURE [dbo].[PR_MOM_Meetings_SelectByPK]
    @MeetingID INT
AS
BEGIN
    SELECT
        M.MeetingID,
        M.MeetingDate,
        M.MeetingVenueID,
        V.MeetingVenueName,
        M.MeetingTypeID,
        T.MeetingTypeName,
        M.DepartmentID,
        D.DepartmentName,
        M.MeetingDescription,
        M.DocumentPath,
        M.Created,
        M.Modified,
        M.IsCancelled,
        M.CancellationDateTime,
        M.CancellationReason
    FROM [dbo].[MOM_Meetings] M
    INNER JOIN [dbo].[MOM_MeetingVenue] V 
        ON V.MeetingVenueID = M.MeetingVenueID
    INNER JOIN [dbo].[MOM_MeetingType] T
        ON T.MeetingTypeID = M.MeetingTypeID
    INNER JOIN [dbo].[MOM_Department] D
        ON D.DepartmentID = M.DepartmentID
    WHERE M.MeetingID = @MeetingID
END




CREATE PROCEDURE [dbo].[PR_MOM_Meetings_Insert]
    @MeetingDate DATETIME,
    @MeetingVenueID INT,
    @MeetingTypeID INT,
    @DepartmentID INT,
    @MeetingDescription NVARCHAR(250),
    @DocumentPath NVARCHAR(250),
    @Created DATETIME,
    @Modified DATETIME,
    @IsCancelled BIT,
    @CancellationDateTime DATETIME,
    @CancellationReason NVARCHAR(250)
AS
BEGIN
    INSERT INTO [dbo].[MOM_Meetings]
    (
        MeetingDate,
        MeetingVenueID,
        MeetingTypeID,
        DepartmentID,
        MeetingDescription,
        DocumentPath,
        Created,
        Modified,
        IsCancelled,
        CancellationDateTime,
        CancellationReason
    )
    VALUES
    (
        @MeetingDate,
        @MeetingVenueID,
        @MeetingTypeID,
        @DepartmentID,
        @MeetingDescription,
        @DocumentPath,
        @Created,
        @Modified,
        @IsCancelled,
        @CancellationDateTime,
        @CancellationReason
    )
END



CREATE PROCEDURE [dbo].[PR_MOM_Meetings_UpdateByPK]
    @MeetingID INT,
    @MeetingDate DATETIME,
    @MeetingVenueID INT,
    @MeetingTypeID INT,
    @DepartmentID INT,
    @MeetingDescription NVARCHAR(250),
    @DocumentPath NVARCHAR(250),
    @Created DATETIME,
    @Modified DATETIME,
    @IsCancelled BIT,
    @CancellationDateTime DATETIME,
    @CancellationReason NVARCHAR(250)
AS
BEGIN
    UPDATE [dbo].[MOM_Meetings]
    SET
        MeetingDate = @MeetingDate,
        MeetingVenueID = @MeetingVenueID,
        MeetingTypeID = @MeetingTypeID,
        DepartmentID = @DepartmentID,
        MeetingDescription = @MeetingDescription,
        DocumentPath = @DocumentPath,
        Created = @Created,
        Modified = @Modified,
        IsCancelled = @IsCancelled,
        CancellationDateTime = @CancellationDateTime,
        CancellationReason = @CancellationReason
    WHERE MeetingID = @MeetingID
END



CREATE PROCEDURE [dbo].[PR_MOM_Meetings_DeleteByPK]
    @MeetingID INT
AS
BEGIN
    DELETE FROM [dbo].[MOM_Meetings]
    WHERE MeetingID = @MeetingID
END
