

After changing the version of Microsoft.Data.SqlClient, remove Bin and Obj and recompile the project.



\## SQL script



``` sql

USE Db\_Store;



CREATE TABLE Product (

&nbsp;   Id INT IDENTITY(1,1) PRIMARY KEY,

&nbsp;   Name NVARCHAR(100) NOT NULL,

&nbsp;   Price DECIMAL(10,2) NOT NULL

);



INSERT INTO Product (Name, Price) VALUES

('Laptop Dell XPS 13', 1299.99),

('iPhone 15 Pro', 999.00),

('Samsung Galaxy S24', 849.50),

('PlayStation 5', 499.99),

('Nintendo Switch', 299.99),

('Apple MacBook Air', 1099.00),

('Bose QuietComfort Headphones', 329.99),

('iPad Air', 599.00),

('Canon EOS R6 Camera', 2499.00),

('Kindle Paperwhite', 139.99);



CREATE PROCEDURE sp\_GetProducts

AS

BEGIN

&nbsp;   SELECT TOP 10 

&nbsp;       Id,

&nbsp;       Name,

&nbsp;       Price

&nbsp;   FROM Product

&nbsp;   ORDER BY Id;

END;

```

