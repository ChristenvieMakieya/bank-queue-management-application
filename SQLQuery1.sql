CREATE DATABASE MJBankQueue;
USE MJBankQueue;

CREATE TABLE ServedCustomers(
	Id INT PRIMARY KEY,
	CustomerName VARCHAR(100), 
	ServiceType VARCHAR(100),
	ServedAt DATETIME DEFAULT GETDATE()
	);