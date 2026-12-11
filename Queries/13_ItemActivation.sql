-- Upgrade the existing RF-enabled SolemateDB; do not reinstall or drop the database.
USE SolemateDB;
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF OBJECT_ID(N'dbo.Items',N'U') IS NULL OR OBJECT_ID(N'dbo.RfLines',N'U') IS NULL
        THROW 52200, 'Install the existing Solemate RF workflow first.', 1;
    IF COL_LENGTH(N'dbo.Items',N'IsActive') IS NULL
        ALTER TABLE dbo.Items ADD IsActive bit NOT NULL CONSTRAINT DF_Items_IsActive DEFAULT (1) WITH VALUES;
    -- Do not overwrite any existing unit or stock data.
    -- DML checks also protect requests from clients that were open during deactivation.
    EXEC(N'CREATE OR ALTER TRIGGER dbo.trg_RfLines_ActiveItem ON dbo.RfLines AFTER INSERT, UPDATE AS
    BEGIN
        SET NOCOUNT ON;
        IF EXISTS (SELECT 1 FROM inserted l JOIN dbo.Items i WITH (UPDLOCK,HOLDLOCK) ON i.ItemId=l.ItemId WHERE i.IsActive=0)
            THROW 52201, ''Inactive items cannot be used in requisitions. Refresh the product list.'', 1;
    END;');
    EXEC(N'CREATE OR ALTER TRIGGER dbo.trg_Items_InactiveStock ON dbo.Items AFTER UPDATE AS
    BEGIN
        SET NOCOUNT ON;
        IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.ItemId=i.ItemId
                   WHERE (i.IsActive=0 OR d.IsActive=0) AND i.CurrentStockQty<>d.CurrentStockQty)
            THROW 52202, ''Inactive items cannot have stock movements. Activate the item first.'', 1;
        IF EXISTS (SELECT 1 FROM inserted i WHERE i.IsActive=0 AND i.CurrentStockQty<>0)
            THROW 52203, ''Items with stock cannot be deactivated.'', 1;
    END;');
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
SELECT ItemId,ItemName,UnitOfMeasure,IsActive,CurrentStockQty FROM dbo.Items ORDER BY ItemName;
GO
