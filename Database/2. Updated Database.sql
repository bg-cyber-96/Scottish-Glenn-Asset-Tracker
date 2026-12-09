USE [mssql2404089];
GO

-- Database schema update:
-- * Rename 'Assets' to 'HardwareAssets'
-- * Add PasswordHash to Employees
-- * Create Software Assets
-- * Create HardwareSoftwareLinks with an automatik link date

SET XACT_ABORT ON;

BEGIN TRY
	BEGIN TRANSACTION;

	-- Rename 'Assets' table, key column and foreigh key
	IF OBJECT_ID('dbo.Assets', 'U') IS NOT NULL
	BEGIN
		EXEC sp_rename 'dbo.Assets', 'HardwareAssets';
		EXEC sp_rename 'dbo.HardwareAssets.AssetID', 'HardwareAssetID', 'COLUMN';
		EXEC sp_rename 'dbo.FK_Assets_Employees', 'FK_HardwareAssets_Employees', 'OBJECT';
	END

	-- Salted password hash for login
	IF COL_LENGTH('dbo.Employees', 'PasswordHash') IS NULL
	BEGIN
		ALTER TABLE dbo.Employees
			ADD PasswordHash NVARCHAR(256) NULL;
	END

	-- Software Assets
	IF OBJECT_ID('dbo.SoftwareAssets', 'U') IS NULL
	BEGIN
		CREATE TABLE dbo.SoftwareAssets
		(
			SoftwareAssetID INT IDENTITY(1,1) PRIMARY KEY,
			OSName NVARCHAR(150) NOT NULL,
			OSVersion NVARCHAR(100) NOT NULL,
			Manufacturer NVARCHAR(150) NOT NULL,

			CONSTRAINT UQ_SoftwareAssets_NameVersionManufacturer
				UNIQUE (OSName, OSVersion, Manufacturer)
		);
	END

	-- Links between Hardware and Software Assets
	IF OBJECT_ID('dbo.HardwareSoftwareLinks', 'U') IS NULL
	BEGIN
		CREATE TABLE dbo.HardwareSoftwareLinks
		(
			LinkID INT IDENTITY(1,1) PRIMARY KEY,
			HardwareAssetID INT NOT NULL,
			SoftwareAssetID INT NOT NULL,
			LinkDate DATETIME2(0) NOT NULL
				CONSTRAINT DF_HardwareSoftwareLinks_LinkDate DEFAULT (GETDATE()),

			CONSTRAINT FK_HardwareSoftwareLinks_HardwareAssets
				FOREIGN KEY (HardwareAssetID)
				REFERENCES dbo.HardwareAssets(HardwareAssetID)
				ON DELETE CASCADE,

			CONSTRAINT FK_HardwareSoftwareLinks_SoftwareAssets
				FOREIGN KEY (SoftwareAssetID)
				REFERENCES dbo.SoftwareAssets(SoftwareAssetID)
				ON DELETE CASCADE,

			CONSTRAINT UQ_HardwareSoftwareLinks_HardwareSoftware
				UNIQUE (HardwareAssetID, SoftwareAssetID)
		);
	END

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION;
END CATCH;
GO