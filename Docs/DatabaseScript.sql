USE LogisticsDB;

IF OBJECT_ID('SystemLogs', 'U') IS NOT NULL DROP TABLE SystemLogs;
IF OBJECT_ID('MovementOrders', 'U') IS NOT NULL DROP TABLE MovementOrders;
IF OBJECT_ID('EventTypes', 'U') IS NOT NULL DROP TABLE EventTypes;
IF OBJECT_ID('ServiceSources', 'U') IS NOT NULL DROP TABLE ServiceSources;
IF OBJECT_ID('OrderStatuses', 'U') IS NOT NULL DROP TABLE OrderStatuses;

CREATE TABLE OrderStatuses (
    Id INT PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL
);

INSERT INTO OrderStatuses (Id, Name, Description) VALUES 
(1, 'Pending', 'Order created in ERP, waiting to be sent to FMS'),
(2, 'Accepted', 'Order received and accepted by FMS'),
(3, 'PickedUp', 'AMR has picked up the pallet at source'),
(4, 'Delivered', 'AMR has delivered the pallet at target');

CREATE TABLE ServiceSources (
    Id INT PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL
);

INSERT INTO ServiceSources (Id, Name, Description) VALUES 
(1, 'ERP', 'Application 1 - The Client ERP'),
(2, 'FMS', 'Application 2 - Fleet Management System');

CREATE TABLE EventTypes (
    Id INT PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL
);

INSERT INTO EventTypes (Id, Name, Description) VALUES 
(1, 'OrderCreated', 'A new movement order has been requested'),
(2, 'StatusChanged', 'The status of an existing order has changed'),
(3, 'Error', 'An error occurred during processing');

CREATE TABLE MovementOrders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID() UNIQUE,
    SourceLocation NVARCHAR(100) NOT NULL,
    TargetLocation NVARCHAR(100) NOT NULL,
    StatusId INT NOT NULL, 
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    CONSTRAINT FK_Orders_Status FOREIGN KEY (StatusId) REFERENCES OrderStatuses(Id)
);

CREATE TABLE SystemLogs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    LogTimestamp DATETIME NOT NULL DEFAULT GETDATE(),
    ServiceSourceId INT NOT NULL, 
    EventTypeId INT NOT NULL,     
    MessageBody NVARCHAR(MAX),
    CONSTRAINT FK_Logs_Source FOREIGN KEY (ServiceSourceId) REFERENCES ServiceSources(Id),
    CONSTRAINT FK_Logs_Type FOREIGN KEY (EventTypeId) REFERENCES EventTypes(Id)
);