--1 SelectAll Procedure

CREATE PROCEDURE [dbo].[PR_MOM_MeetingVenue_SelectAll]
AS
BEGIN
    SELECT
        [MOM_MeetingVenue].[MeetingVenueID],
        [MOM_MeetingVenue].[MeetingVenueName],
        [MOM_MeetingVenue].[Created],
        [MOM_MeetingVenue].[Modified]
    FROM [dbo].[MOM_MeetingVenue]
    ORDER BY [MOM_MeetingVenue].[MeetingVenueName]
END

--2  SelectByPK Procedure

CREATE PROCEDURE [dbo].[PR_MOM_MeetingVenue_SelectByPK]
    @MeetingVenueID int
AS
BEGIN
    SELECT
        [MOM_MeetingVenue].[MeetingVenueID],
        [MOM_MeetingVenue].[MeetingVenueName],
        [MOM_MeetingVenue].[Created],
        [MOM_MeetingVenue].[Modified]
    FROM [dbo].[MOM_MeetingVenue]
    WHERE [MOM_MeetingVenue].[MeetingVenueID] = @MeetingVenueID
END


--3 Insert Procedure

CREATE PROCEDURE [dbo].[PR_MOM_MeetingVenue_Insert]
    @MeetingVenueName nvarchar(100),
    @Created datetime,
    @Modified datetime
AS
BEGIN
    INSERT INTO [dbo].[MOM_MeetingVenue]
    (
        [MeetingVenueName],
        [Created],
        [Modified]
    )
    VALUES
    (
        @MeetingVenueName,
        @Created,
        @Modified
    )
END





--3 Insert Procedure

CREATE or alter PROCEDURE [dbo].[PR_MOM_MeetingVenue_Insert]
    @MeetingVenueName nvarchar(100),
    @Created datetime,
    @Modified datetime
AS
BEGIN
    INSERT INTO [dbo].[MOM_MeetingVenue]
    (
        [MeetingVenueName],
        [Created],
        [Modified]
    )
    VALUES
    (
        @MeetingVenueName,
        @Created,
        @Modified
    )
END


CREATE PROCEDURE [dbo].[PR_MOM_MeetingVenue_UpdateByPK]
    @MeetingVenueID int,
    @MeetingVenueName nvarchar(100),
    @Created datetime,
    @Modified datetime
AS
BEGIN
    UPDATE [dbo].[MOM_MeetingVenue]
    SET
        [MeetingVenueName] = @MeetingVenueName,
        [Created] = @Created,
        [Modified] = @Modified
    WHERE [MOM_MeetingVenue].[MeetingVenueID] = @MeetingVenueID
END



CREATE PROCEDURE [dbo].[PR_MOM_MeetingVenue_DeleteByPK]
    @MeetingVenueID int
AS
BEGIN
    DELETE FROM [dbo].[MOM_MeetingVenue]
    WHERE [MOM_MeetingVenue].[MeetingVenueID] = @MeetingVenueID
END
