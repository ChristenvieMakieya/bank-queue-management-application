SELECT * FROM ServedCustomers;

DROP TABLE IF EXISTS ServedCustomers;

CREATE TABLE ServedCustomers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(100),
    ServiceType NVARCHAR(50),
    ServedAt DATETIME DEFAULT GETDATE()
);
