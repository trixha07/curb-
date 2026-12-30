CREATE DATABASE CurbDB;
GO
USE CurbDB;
GO

/*  1. Users (Login, Sign-up, Profile pages)  */
CREATE TABLE Users (
    UserId           INT IDENTITY(1,1) PRIMARY KEY,
    FirstName        NVARCHAR(50)  NOT NULL,
    LastName         NVARCHAR(50)  NOT NULL,
    Mobile           CHAR(10)      NOT NULL UNIQUE,
    Email            NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash     NVARCHAR(200) NOT NULL,
    City             NVARCHAR(50)  NULL,
    PreferredVehicle NVARCHAR(50)  NULL,
    UpiId            NVARCHAR(50)  NULL,          -- for payouts (Profile page)
    MemberSince      DATE          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_Users_Mobile CHECK (Mobile LIKE '[6-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
);

/*  2. Lookup: SpaceTypes (ListSpace dropdown)  */
CREATE TABLE SpaceTypes (
    SpaceTypeId INT IDENTITY(1,1) PRIMARY KEY,
    TypeName    NVARCHAR(30) NOT NULL UNIQUE
);

/* 3. Lookup: VehicleTypes (Checkout / ListSpace dropdown) */
CREATE TABLE VehicleTypes (
    VehicleTypeId INT IDENTITY(1,1) PRIMARY KEY,
    TypeName      NVARCHAR(40) NOT NULL UNIQUE
);

/*  4. Spaces (Spot + ListedSpace models) */
CREATE TABLE Spaces (
    SpaceId          INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId          INT            NOT NULL,
    SpaceTypeId      INT            NOT NULL,
    MaxVehicleTypeId INT            NULL,
    Title            NVARCHAR(150)  NOT NULL,
    Area             NVARCHAR(60)   NOT NULL,
    City             NVARCHAR(50)   NOT NULL,
    PricePerHour     DECIMAL(8,2)   NOT NULL CHECK (PricePerHour > 0),
    OpenHours        NVARCHAR(30)   NOT NULL,     -- e.g. 7:00 AM-10:00 PM
    DistanceKm       DECIMAL(4,1)   NOT NULL DEFAULT 0,
    IsOpen           BIT            NOT NULL DEFAULT 1,
    ImageUrl         NVARCHAR(200)  NULL,
    Status           NVARCHAR(10)   NOT NULL DEFAULT 'Pending'
                     CHECK (Status IN ('Active','Pending')),
    CreatedAt        DATETIME       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Spaces_Owner   FOREIGN KEY (OwnerId)          REFERENCES Users(UserId),
    CONSTRAINT FK_Spaces_Type    FOREIGN KEY (SpaceTypeId)      REFERENCES SpaceTypes(SpaceTypeId),
    CONSTRAINT FK_Spaces_Vehicle FOREIGN KEY (MaxVehicleTypeId) REFERENCES VehicleTypes(VehicleTypeId)
);

/*  5. Features (CCTV, Covered, EV ... chips / checkbox list)  */
CREATE TABLE Features (
    FeatureId   INT IDENTITY(1,1) PRIMARY KEY,
    FeatureName NVARCHAR(40) NOT NULL UNIQUE
);

/*  6. SpaceFeatures (many-to-many: Spaces <-> Features) */
CREATE TABLE SpaceFeatures (
    SpaceId   INT NOT NULL,
    FeatureId INT NOT NULL,
    CONSTRAINT PK_SpaceFeatures PRIMARY KEY (SpaceId, FeatureId),
    CONSTRAINT FK_SF_Space   FOREIGN KEY (SpaceId)   REFERENCES Spaces(SpaceId)     ON DELETE CASCADE,
    CONSTRAINT FK_SF_Feature FOREIGN KEY (FeatureId) REFERENCES Features(FeatureId) ON DELETE CASCADE
);

/*  7. SpacePhotos (FileUpload on ListSpace page)  */
CREATE TABLE SpacePhotos (
    PhotoId  INT IDENTITY(1,1) PRIMARY KEY,
    SpaceId  INT           NOT NULL,
    PhotoUrl NVARCHAR(200) NOT NULL,
    CONSTRAINT FK_Photos_Space FOREIGN KEY (SpaceId) REFERENCES Spaces(SpaceId) ON DELETE CASCADE
);

/*  8. Reviews (Spot.Rating and Spot.RatingCount are calculated from here)  */
CREATE TABLE Reviews (
    ReviewId  INT IDENTITY(1,1) PRIMARY KEY,
    SpaceId   INT           NOT NULL,
    UserId    INT           NOT NULL,
    Rating    TINYINT       NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment   NVARCHAR(300) NULL,
    CreatedAt DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Reviews_Space FOREIGN KEY (SpaceId) REFERENCES Spaces(SpaceId) ON DELETE CASCADE,
    CONSTRAINT FK_Reviews_User  FOREIGN KEY (UserId)  REFERENCES Users(UserId)
);

/*  9. Bookings (Booking model, Checkout + My Bookings pages) */
CREATE TABLE Bookings (
    BookingId     INT IDENTITY(1,1) PRIMARY KEY,
    BookingCode   VARCHAR(10)   NOT NULL UNIQUE,      -- e.g. B-4421
    UserId        INT           NOT NULL,             -- driver who books
    SpaceId       INT           NOT NULL,
    VehicleTypeId INT           NOT NULL,
    VehicleNumber VARCHAR(15)   NOT NULL,             -- e.g. KA 01 AB 1234
    BookingDate   DATE          NOT NULL,
    StartTime     TIME(0)       NOT NULL,
    Hours         INT           NOT NULL CHECK (Hours BETWEEN 1 AND 12),
    Amount        DECIMAL(10,2) NOT NULL CHECK (Amount >= 0),
    Status        NVARCHAR(10)  NOT NULL DEFAULT 'Pending'
                  CHECK (Status IN ('Active','Completed','Pending')),
    CreatedAt     DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Bookings_User    FOREIGN KEY (UserId)        REFERENCES Users(UserId),
    CONSTRAINT FK_Bookings_Space   FOREIGN KEY (SpaceId)       REFERENCES Spaces(SpaceId),
    CONSTRAINT FK_Bookings_Vehicle FOREIGN KEY (VehicleTypeId) REFERENCES VehicleTypes(VehicleTypeId)
);

/*  10. Payments (Checkout payment options: UPI / Card / Net Banking) 
   NOTE: card number and CVV are deliberately NOT stored (security best practice).      */
CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT           NOT NULL UNIQUE,          -- one payment per booking
    Method    VARCHAR(5)    NOT NULL CHECK (Method IN ('UPI','Card','Net')),
    UpiId     NVARCHAR(50)  NULL,
    BankName  NVARCHAR(30)  NULL,
    Amount    DECIMAL(10,2) NOT NULL CHECK (Amount >= 0),
    PaidOn    DATETIME      NOT NULL DEFAULT GETDATE(),
    Status    NVARCHAR(10)  NOT NULL DEFAULT 'Success'
              CHECK (Status IN ('Success','Failed','Pending')),
    CONSTRAINT FK_Payments_Booking FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId)
);

/*  11. Payouts (Earnings page: "Pending payout") */
CREATE TABLE Payouts (
    PayoutId   INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId    INT           NOT NULL,
    Amount     DECIMAL(10,2) NOT NULL CHECK (Amount > 0),
    PayoutDate DATE          NOT NULL,
    Status     NVARCHAR(10)  NOT NULL DEFAULT 'Pending'
               CHECK (Status IN ('Pending','Paid')),
    CONSTRAINT FK_Payouts_Owner FOREIGN KEY (OwnerId) REFERENCES Users(UserId)
);
GO

/* View: Monthly income per owner (feeds the Earnings bar chart)  */
CREATE VIEW vw_MonthlyIncome AS
SELECT  s.OwnerId,
        FORMAT(b.BookingDate, 'MMM yyyy') AS [Month],
        YEAR(b.BookingDate)  AS Yr,
        MONTH(b.BookingDate) AS Mn,
        SUM(b.Amount)        AS Amount
FROM    Bookings b
JOIN    Spaces   s ON s.SpaceId = b.SpaceId
WHERE   b.Status IN ('Active','Completed')
GROUP BY s.OwnerId, FORMAT(b.BookingDate, 'MMM yyyy'), YEAR(b.BookingDate), MONTH(b.BookingDate);
GO

   --SAMPLE DATA (taken from MockData.cs)
   
INSERT INTO Users (FirstName, LastName, Mobile, Email, PasswordHash, City, PreferredVehicle, UpiId, MemberSince) VALUES
('Rohan',  'Gupta',  '9876543210', 'rohan.gupta@gmail.com', 'hash_demo_1', 'Bengaluru', 'SUV',       'rohan@okaxis', '2024-03-01'),
('Anita',  'Sharma', '9812345670', 'anita.sharma@gmail.com','hash_demo_2', 'Mumbai',    'Hatchback', 'anita@okhdfc', '2024-06-15'),
('Vikram', 'Rao',    '9898989898', 'vikram.rao@gmail.com',  'hash_demo_3', 'Delhi',     'Sedan',     'vikram@oksbi', '2025-01-10');

INSERT INTO SpaceTypes (TypeName) VALUES ('Driveway'), ('Covered Garage'), ('Open Lot'), ('Basement');

INSERT INTO VehicleTypes (TypeName) VALUES
('Two-wheeler'), ('Hatchback'), ('Sedan'), ('SUV'), ('Maruti Swift / Hyundai i20');

INSERT INTO Features (FeatureName) VALUES
('CCTV'), ('Covered / Shade'), ('EV Charging'), ('Two-Wheeler OK'), ('Security Guard');

INSERT INTO Spaces (OwnerId, SpaceTypeId, MaxVehicleTypeId, Title, Area, City, PricePerHour, OpenHours, DistanceKm, IsOpen, ImageUrl, Status) VALUES
(1, 2, 4, '14th Cross, Koramangala 5th Block',  'Koramangala', 'Bengaluru', 40, '7:00 AM-10:00 PM', 0.3, 1, '~/Images/spot1.jpg', 'Active'),
(1, 1, 5, '100 Feet Road, Indiranagar',         'Indiranagar', 'Bengaluru', 30, '8:00 AM-8:00 PM',  0.6, 1, '~/Images/spot2.jpg', 'Active'),
(2, 4, 4, 'Hill Road, Bandra West',             'Bandra West', 'Mumbai',    50, '24 hrs',           0.9, 1, '~/Images/spot3.jpg', 'Active'),
(3, 2, 3, 'Kasturba Gandhi Marg, Hauz Khas',    'Hauz Khas',   'Delhi',     35, '6:00 AM-11:00 PM', 1.2, 0, '~/Images/spot4.jpg', 'Active'),
(2, 3, 4, 'Block EB, Salt Lake Sector V',       'Salt Lake',   'Kolkata',   25, '9:00 AM-9:00 PM',  1.5, 1, '~/Images/spot5.jpg', 'Active');

INSERT INTO SpaceFeatures (SpaceId, FeatureId) VALUES
(1,1),(1,2),(1,3),
(2,1),
(3,1),(3,3),
(4,1),(4,2);

INSERT INTO Reviews (SpaceId, UserId, Rating, Comment) VALUES
(1, 2, 5, 'Safe and easy to find.'),
(1, 3, 5, 'Covered and well lit.'),
(3, 1, 5, 'Great location in Bandra.'),
(2, 3, 4, 'Good for small cars.');

INSERT INTO Bookings (BookingCode, UserId, SpaceId, VehicleTypeId, VehicleNumber, BookingDate, StartTime, Hours, Amount, Status) VALUES
('B-4421', 1, 1, 4, 'KA 01 AB 1234', '2026-09-18', '09:00', 5,  200, 'Active'),
('B-4389', 1, 3, 4, 'KA 01 AB 1234', '2026-09-12', '08:00', 10, 500, 'Completed'),
('B-4301', 1, 2, 4, 'KA 01 AB 1234', '2026-09-04', '11:00', 4,  120, 'Completed');

INSERT INTO Payments (BookingId, Method, UpiId, BankName, Amount, Status) VALUES
(1, 'UPI', 'rohan@okaxis', NULL,   200, 'Success'),
(2, 'Net', NULL,           'HDFC', 500, 'Success'),
(3, 'UPI', 'rohan@okaxis', NULL,   120, 'Success');

INSERT INTO Payouts (OwnerId, Amount, PayoutDate, Status) VALUES
(1, 1420, '2026-10-01', 'Pending');
GO

  --Quick test queries 
-- All bookings with space and driver name
SELECT b.BookingCode, s.Title, u.FirstName + ' ' + u.LastName AS Driver, b.BookingDate, b.Hours, b.Amount, b.Status
FROM   Bookings b
JOIN   Spaces s ON s.SpaceId = b.SpaceId
JOIN   Users  u ON u.UserId  = b.UserId;

-- Average rating and review count per space (Spot.Rating / Spot.RatingCount)
SELECT s.Title, AVG(CAST(r.Rating AS DECIMAL(3,1))) AS Rating, COUNT(r.ReviewId) AS RatingCount
FROM   Spaces s LEFT JOIN Reviews r ON r.SpaceId = s.SpaceId
GROUP BY s.Title;

-- Monthly income of owner 1 (Earnings page)
SELECT [Month], Amount FROM vw_MonthlyIncome WHERE OwnerId = 1 ORDER BY Yr, Mn;


SELECT * FROM Bookings ORDER BY BookingId DESC;
SELECT * FROM Payments ORDER BY PaymentId DESC;