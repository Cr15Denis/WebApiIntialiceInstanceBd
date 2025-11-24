# Description
After changing the version of Microsoft.Data.SqlClient, remove Bin and Obj and recompile the project.
## Table Structure

### Product Table
```sql
CREATE TABLE Product (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);
```

## Sample Data

```sql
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
```

##  Stored Procedures

### Get Products
```sql
CREATE PROCEDURE sp_GetProducts
AS
BEGIN
    SELECT TOP 10 
        Id,
        Name,
        Price
    FROM Product
    ORDER BY Id;
END;
```

## Usage

1. Execute the SQL script in your SQL Server
2. Use the database: `USE Db_Store;`
3. Call the stored procedure: `EXEC sp_GetProducts;`