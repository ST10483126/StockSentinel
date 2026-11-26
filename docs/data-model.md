This reference records the persisted entities, columns, nullability, constraints, indexes, and delete behaviors from the Data configurations and generated `InitialCreate` migration.

# Data model

The initial schema is defined by `src/StockSentinel.Data/Migrations/20261126194759_InitialCreate.cs`. Required strings are non-nullable columns; the C# navigation properties are nullable annotations and do not change the requiredness of their foreign-key columns.

## Entities and columns

| Entity / table | Field | Database type | Nullable | Notes |
| --- | --- | --- | --- | --- |
| Category / `Categories` | `Id` | `int` | No | Identity primary key. |
|  | `Name` | `nvarchar(100)` | No | Unique index. |
|  | `IsArchived` | `bit` | No | |
| Supplier / `Suppliers` | `Id` | `int` | No | Identity primary key. |
|  | `Name` | `nvarchar(100)` | No | Unique index. |
|  | `Phone` | `nvarchar(max)` | Yes | |
|  | `IsArchived` | `bit` | No | |
| Product / `Products` | `Id` | `int` | No | Identity primary key. |
|  | `Name` | `nvarchar(200)` | No | |
|  | `CategoryId` | `int` | No | Required FK to Category. |
|  | `IsArchived` | `bit` | No | |
| Batch / `Batches` | `Id` | `int` | No | Identity primary key. |
|  | `ProductId` | `int` | No | Required FK to Product. |
|  | `SupplierId` | `int` | Yes | Optional FK to Supplier. |
|  | `BatchNumber` | `nvarchar(100)` | No | |
|  | `ReceivedDate` | `date` | No | `DateOnly`. |
|  | `ExpiryDate` | `date` | Yes | `DateOnly?`. |
|  | `QuantityReceived` | `int` | No | Must be greater than zero. |
|  | `UnitCost` | `decimal(18,2)` | No | Must be nonnegative. |
| StockMovement / `StockMovements` | `Id` | `int` | No | Identity primary key. |
|  | `BatchId` | `int` | No | Required FK to Batch. |
|  | `MovementType` | `int` | No | `MovementType` enum stored as an integer. |
|  | `QuantityChange` | `int` | No | Signed quantity; must not be zero. |
|  | `OccurredAtUtc` | `datetime2` | No | `DateTime`; application convention is UTC. |
|  | `Note` | `nvarchar(max)` | Yes | |

## Constraints and indexes

| Table | Constraint or index | Definition |
| --- | --- | --- |
| `Batches` | `CK_Batch_QuantityReceived_Positive` | `QuantityReceived > 0` |
| `Batches` | `CK_Batch_UnitCost_NonNegative` | `UnitCost >= 0` |
| `StockMovements` | `CK_StockMovement_QuantityChange_NotZero` | `QuantityChange <> 0` |
| `Categories` | `IX_Categories_Name` | Unique index on `Name`. |
| `Suppliers` | `IX_Suppliers_Name` | Unique index on `Name`. |
| `Batches` | `IX_Batches_ExpiryDate` | Index on `ExpiryDate`. |
| `StockMovements` | `IX_StockMovements_BatchId` | Index on `BatchId`. |
| `Products` | `IX_Products_CategoryId` | FK index. |
| `Batches` | `IX_Batches_ProductId`, `IX_Batches_SupplierId` | FK indexes; SupplierId remains nullable. |

All four foreign keys use `Restrict` on delete: Product to Category, Batch to Product, Batch to optional Supplier, and StockMovement to Batch. No quantity-on-hand column is persisted; on-hand quantity is calculated from `QuantityReceived` and movements.
