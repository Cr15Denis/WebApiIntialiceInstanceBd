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
-- ... resto de los inserts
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