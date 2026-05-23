# Database schema for Wholesale ERP

This project expects a SQL Server database named **WholesaleRetailERP**.

Update `DAL/DatabaseHelper.cs` if your SQL Server name / authentication differs.

## Included scripts
- `schema.sql` (create tables used by the application)

## Notes
- Login currently uses plain-text passwords (to match existing `UserDAL.Login`).
- Inventory uses a `Stock` table: `Purchases` increase it, `Sales` decrease it.

