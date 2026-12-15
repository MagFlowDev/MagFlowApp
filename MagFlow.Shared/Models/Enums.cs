using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MagFlow.Shared.Models
{
    public static class Enums
    {
        public enum StocktakeItemCheckStatus
        {
            [Display(Name = "StocktakeUnchecked")] Unchecked = 0,
            [Display(Name = "StocktakeChecked")] Checked = 1,
            [Display(Name = "StocktakeMissing")] Missing = 2,
            [Display(Name = "StocktakeCorrected")] Corrected = 3
        }

        public enum StocktakeType
        {
            [Display(Name = "StocktakeType_Audit")]
            Audit, // kontrolna
            [Display(Name = "StocktakeType_Partial")]
            Partial, // częściowa
            [Display(Name = "StocktakeType_Cycle")]
            Cycle, // cykliczna
            [Display(Name = "StocktakeType_Montly")]
            Montly, // miesięczna
            [Display(Name = "StocktakeType_Quartal")]
            Quartal, // kwartalna
            [Display(Name = "StocktakeType_Annual")]
            Annual // roczna
        }

        public enum StockMovementType
        {
            [Display(Name = "StockMovementUnknown")]
            Unknown = 0,

            [Display(Name = "StockMovementCreate")]
            Create = 1,

            [Display(Name = "StockMovementExternalReceive")]
            ExternalReceive = 2,

            [Display(Name = "StockMovementInternalMove")]
            InternalMove = 3,

            [Display(Name = "StockMovementExternalRelease")]
            ExternalRelease = 4,

            [Display(Name = "StockMovementProductionRelease")]
            ProductionRelease = 5,

            [Display(Name = "StockMovementProductionReceive")]
            ProductionReceive = 6,

            [Display(Name = "StockMovementInventoryAdjustment")]
            InventoryAdjustment = 7
        }

        public enum WarehouseStorageType
        {
            Warehouse = 0,
            Sector = 1,
            Row = 2,
            Slot = 3,
        }

        public enum WarehouseType
        {
            [Display(Name = "Unknown")]
            Unknown = 0,

            [Display(Name = "Main")]
            Main = 1,

            [Display(Name = "Secondary")]
            Secondary = 2,

            [Display(Name = "Temporary")]
            Temporary = 3
        }

        public enum HistoryEntityType
        {
            Unknown = 0,
            User = 1,
            Product = 2,
            Item = 3,
            Warehouse = 4,
            Contractor = 5,
            WarehouseSector = 6,
            WarehouseSectorRow = 7,
            WarehouseSectorRowSlot = 8,
            Document = 9,
            Order = 10,
            Process = 11,
            ProcessStep = 12,
            Stocktake = 13
        }

        public enum TaxRate
        {
            _0 = 0,
            _5 = 5,
            _8 = 8,
            _23 = 23
        }

        public enum DayOfWeek
        {
            [Display(Name = "Monday")]
            Monday = 0,

            [Display(Name = "Tuesday")]
            Tuesday = 1,

            [Display(Name = "Wednesday")]
            Wednesday = 2,

            [Display(Name = "Thursday")]
            Thursday = 3,

            [Display(Name = "Friday")]
            Friday = 4,

            [Display(Name = "Saturday")]
            Saturday = 5,

            [Display(Name = "Sunday")]
            Sunday = 6,
        }

        public enum ThemeMode
        {
            LightMode,
            DarkMode
        }

        public enum Language
        {
            [Display(Name = "Polish")]
            Polish,

            [Display(Name = "English")]
            English
        }

        public enum Result
        {
            Unknown,
            Error,
            Success
        }

        public enum RemovalReason
        {
            Unknown
        }

        public enum ValueType
        {
            [Display(Name = "Integer")]
            Integer,

            [Display(Name = "Decimal")]
            Decimal,

            [Display(Name = "Text")]
            Text
        }

        public enum ImpactType
        {
            Unknown
        }

        public enum Condition
        {
            Unknown
        }

        public enum ProcessOriginType
        {
            Unknown
        }

        public enum IODirection
        {
            In,
            Out
        }

        public enum DocDirection
        {
            In,
            Out
        }

        public enum EntityStatus
        {
            [Display(Name = "UnknownStatus")]
            Unknown = 0,

            [Display(Name = "Available")]
            Available = 1,

            [Display(Name = "Blocked")]
            Blocked = 2,

            [Display(Name = "Deleted")]
            Deleted = 3,

            [Display(Name = "Used")]
            Used = 4,

            [Display(Name = "Released")]
            Released = 5,

            [Display(Name = "Active")]
            Active = 6,

            [Display(Name = "Inactive")]
            Inactive = 7,

            [Display(Name = "InProgress")]
            InProgress = 8,

            [Display(Name = "Confirmed")]
            Confirmed = 9,

            [Display(Name = "Restricted")]
            Restricted = 10,

            [Display(Name = "Prepared")]
            Prepared = 11,

            [Display(Name = "AwaitingApproval")]
            AwaitingApproval = 12,

            [Display(Name = "Canceled")]
            Canceled = 13,

            [Display(Name = "OrderStatusNew")]
            New = 14,
        }

        public enum OverallState
        {
            Unknown = 0,
            Operative = 1,
            Inoperative = 2,
        }

        public enum ContractorType
        {
            Unknown
        }

        public enum Currency
        {
            [Display(Name = "CurrencyPLN")]
            PLN = 0,

            [Display(Name = "CurrencyEURO")]
            EURO = 1,

            [Display(Name = "CurrencyUSD")]
            USD = 2
        }

        public enum DecimalSeparator
        {
            [Display(Name = "DigitSeparatorCommaExample")]
            Comma,

            [Display(Name = "DigitSeparatorDotExample")]
            Dot
        }

        public enum LongTimePeriod
        {
            [Display(Name = "Month")]
            Month = 0,

            [Display(Name = "Quarter")]
            Quarter = 1,

            [Display(Name = "Year")]
            Year = 2
        }

        public enum DateFormat
        {
            [Display(Name = "DateFormatExample1")]
            DD_MM_RRRR_DOTS,

            [Display(Name = "DateFormatExample2")]
            MM_DD_RRRR_SLASHES,

            [Display(Name = "DateFormatExample3")]
            RRRR_MM_DD_DASHES,

            [Display(Name = "DateFormatExample4")]
            DD_MM_RRRR_DASHES,
        }

        public enum TimeFormat
        {
            [Display(Name = "TimeFormatExample1")]
            HH_MM_24H,

            [Display(Name = "TimeFormatExample2")]
            HH_MM_12H,
        }

        public enum TimeZone
        {
            [Display(Name = "TimeZoneUTC")]
            UTC,

            [Display(Name = "TimeZoneEuropeWarsaw")]
            Europe_Warsaw
        }

        public enum EventLogCategory
        {
            Unknown,
            Logging
        }

        public enum EventLogLevel
        {
            TRACE = 0,
            INFO = 1,
            WARN = 2,
            ERROR = 3,
            FATAL = 4
        }

        public enum AuditLogAction
        {
            Unknown
        }

        public enum NotificationType
        {
            Unknown,
            System,
            User,
            Company
        }

        public enum NotificationEntityType
        {
            Unknown
        }
    }

    public static class SectionsEnums
    {
        public enum OrderDetailsSection
        {
            GeneralInformation,
            Processes,
            Deliveries,
            Documents,
            History
        }

        public enum OrdersModuleSection
        {
            OrdersList,
            Archive
        }

        public enum ContractorsModuleSection
        {
            ContractorsList,
            Archive
        }

        public enum WarehouseDetailsSection
        {
            GeneralInformation,
            Locations,
            Inventories,
            MovementsList,
            History
        }

        public enum WarehousesModuleSection
        {
            WarehousesList,
            LocationList,
            Inventories,
            MovementsList,
            Archive
        }

        public enum WaresDefinitionSection
        {
            Categories,
            Types,
            Parameters,
            Units
        }

        public enum WaresModuleSection
        {
            WaresList,
            ProductsList,
            Definitions,
            Archive
        }

        public enum WareDetailsSection
        {
            GeneralInformation,
            Components,
            History
        }

        public enum ProductDetailsSection
        {
            GeneralInformation,
            Parameters,
            Components,
            Conversion,
            History
        }

        public enum  ContractorDetailsSection
        {
            GeneralInformation,
            Contacts,
            Orders,
            Deliveries,
            Documents,
            History
        }

        public enum UserDetailsSection
        {
            Profile,
            Journal
        }

        public enum UsersModuleSection
        {
            UsersList,
            RolesList
        }

        public enum CompanySettingsSection
        {
            Information,
            Logo,
            Contact,
            Modules,
            WorkTime
        }

        public enum UserSettingsSection
        {
            Account,
            Password,
            Regional,
            Language,
            Theme,
            Notifications
        }
    }
}
