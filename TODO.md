# TODO - Wholesale ERP CRUD integration

## Step 1: Inspect current UI controls & designer fields
- Read:
  - UI/ProductForm.cs + ProductForm.Designer.cs
  - UI/AddEditProductForm.Designer.cs
  - UI/PurchaseForm.cs + PurchaseForm.Designer.cs
  - UI/SaleForm.cs + SaleForm.Designer.cs
  - UI/UserAccountForm.Designer.cs
- Identify which input controls exist (textboxes/combos/grids).

## Step 2: Add missing models (basic/POCO)
- Product
- Purchase, PurchaseItem
- Sale, SaleItem
- User
- Vendor (for “vendors add”)
- Customer (for “customers add”)
- Invoice header/lines (minimal for now)

## Step 3: Add database schema scripts
- Create DATABASE/*.sql to include:
  - Users
  - Products
  - Stock (can be derived from purchases/sales with Stock table)
  - Purchases + PurchaseItems
  - Sales + SaleItems
  - Customers + Vendors
  - Invoice headers/lines (minimal)

## Step 4: Implement DAL layer with ADO.NET
- DAL for Products CRUD
- DAL for Purchase create (header+items) + stock adjust
- DAL for Sale create (header+items) + stock adjust + validate stock
- DAL for Users CRUD
- DAL for Customers and Vendors CRUD
- DAL for Invoices minimal (create for now)

## Step 5: Implement/modify UI to wire buttons
- ProductForm:
  - Load/refresh grid from DB
  - Add/Edit/Delete call DAL
- AddEditProductForm:
  - Save insert/update to DB
- PurchaseForm:
  - Replace “not implemented” with a basic purchase entry dialog
  - Bind dgvPurchases
- SaleForm:
  - Replace “not implemented” with a basic sale entry dialog
  - Bind dgvSales
- UserAccountForm:
  - Add/Edit/Delete users with dialogs
- Create additional simple forms (basic design) for:
  - Customers add/edit/list
  - Vendors add/edit/list
  - Invoice create (minimal)

## Step 6: Integrate into Dashboard
- If sidebar already has buttons for customers/vendors/invoices, wire them.
- If not, extend Dashboard minimally (basic buttons + show forms).

## Step 7: Compile + run checks
- Build solution
- Run and test basic flows:
  - Add product
  - Purchase -> stock increases
  - Sale -> stock decreases / blocks invalid
  - Add customer/vendor
  - Invoice create (minimal)

## Step 8: Update progress
- Mark steps complete as they finish.

