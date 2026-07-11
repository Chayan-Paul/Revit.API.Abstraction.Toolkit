using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revit_Library.AxiomEnums
{
    /// <summary>
    /// Master container for all Axiom enums.
    /// Acts as a logical namespace for strongly grouped enum sets.
    /// </summary>
    public static class AxiomEnum
    {
        // ==================================================
        // Core Object Identity
        // ==================================================
        public enum ObjectType
        {
            Application = 1000,
            Document = 1001,
            View = 1002,
            Element = 1003,
            Category = 1004,
            Parameter = 1005
        }

        // ==================================================
        // Document
        // ==================================================
        public static class Document
        {
            public enum State
            {
                New = 1100,
                Open = 1101,
                Modified = 1102,
                ReadOnly = 1103,
                Detached = 1104,
                Closed = 1105
            }

            public enum Discipline
            {
                Architecture = 1200,
                Structure = 1201,
                MEP = 1202,
                Coordination = 1203,
                Unknown = 1299
            }
        }

        // ==================================================
        // View
        // ==================================================
        public static class View
        {
            public enum Type
            {
                FloorPlan = 1300,
                CeilingPlan = 1301,
                Elevation = 1302,
                Section = 1303,
                ThreeD = 1304,
                Drafting = 1305,
                Legend = 1306,
                Schedule = 1307,
                Sheet = 1308,
                Unknown = 1399
            }

            public enum Discipline
            {
                Architectural = 1400,
                Structural = 1401,
                Mechanical = 1402,
                Electrical = 1403,
                Plumbing = 1404,
                Coordination = 1405,
                Undefined = 1499
            }
        }

        // ==================================================
        // Element
        // ==================================================
        public static class Element
        {
            public enum Scope
            {
                Model = 1500,
                ViewSpecific = 1501,
                Annotation = 1502
            }

            public enum State
            {
                Existing = 1510,
                New = 1511,
                Demolished = 1512,
                Temporary = 1513
            }

            public enum Ownership
            {
                HostBased = 1600,
                FreeStanding = 1601,
                WorkPlaneBased = 1602
            }
        }

        // ==================================================
        // Category & Family
        // ==================================================
        public static class Category
        {
            public enum Type
            {
                Model = 1700,
                Annotation = 1701,
                Analytical = 1702,
                Internal = 1703
            }

            public enum BuiltInCategory
            {
                Unknown = 1709,
                Walls = 1710,
                Floors = 1711,
                Ceilings = 1712,
                Roofs = 1713,
                Doors = 1714,
                Windows = 1715,
                Furniture = 1716,
                PlumbingFixtures = 1717,
                ElectricalFixtures = 1718,
                MechanicalEquipment = 1719,
                Pipes = 1720,
                Ducts = 1721,
                Conduits = 1722,
                CableTray = 1723
            }
        }

        public static class Family
        {
            public enum Type
            {
                System = 1710,
                Loadable = 1711,
                InPlace = 1712
            }
        }

        // ==================================================
        // Parameter System
        // ==================================================
        public static class Parameter
        {
            public enum StorageType
            {
                Integer = 1800,
                Double = 1801,
                String = 1802,
                ElementId = 1803,
                None = 1899
            }

            public enum Group
            {
                IdentityData = 1810,
                Constraints = 1811,
                Dimensions = 1812,
                Materials = 1813,
                Graphics = 1814,
                Phasing = 1815,
                Structural = 1816,
                Electrical = 1817,
                Plumbing = 1818,
                Mechanical = 1819,
                Other = 1898
            }
        }

        // ==================================================
        // Transaction & Operation
        // ==================================================
        public static class Transaction
        {
            public enum State
            {
                NotStarted = 1900,
                Started = 1901,
                Committed = 1902,
                RolledBack = 1903,
                Failed = 1904
            }
        }

        public static class Operation
        {
            public enum Result
            {
                Success = 1910,
                Failed = 1911,
                Cancelled = 1912,
                NotAllowed = 1913,
                InvalidContext = 1914
            }
        }

        // ==================================================
        // Selection & Filtering
        // ==================================================
        public static class Selection
        {
            public enum Mode
            {
                Single = 2000,
                Multiple = 2001,
                Box = 2002,
                Window = 2003
            }
        }

        public static class Filter
        {
            public enum Scope
            {
                Document = 2010,
                View = 2011,
                Selection = 2012
            }
        }

        // ==================================================
        // Diagnostics & Logging
        // ==================================================
        public static class Log
        {
            public enum Level
            {
                Trace = 2100,
                Debug = 2101,
                Info = 2102,
                Warning = 2103,
                Error = 2104,
                Critical = 2105
            }
        }
    }
}
