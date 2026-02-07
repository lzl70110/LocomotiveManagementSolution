using System;

namespace LocomotiveManagement.Common.EntityValidation
    {
    public static class EntityValidationConstants
        {
        // ==========================
        // LOCOMOTIVE
        // ==========================
        public static class Locomotive
            {
            // Locomotive number format: NN-NNN
            public const int LocomotiveNumberLength = 6;
            public const string LocomotiveNumberRegex = @"^[0-9]{2}-[0-9]{3}$";

            // Wheel measuring period (days)
            public const int MinWheelMeasuringPeriod = 1;
            public const int MaxWheelMeasuringPeriod = 30;

            // Inter-planned repair interval (days)
            public const int MinInterPlannedRepairPeriod = 26;
            public const int MaxInterPlannedRepairPeriod = 40;

            public const int CreatedByMaxLength = 25;
            public const int CommentMaxLength = 1000;
            }


        // ==========================
        // SHIFT WORK (оперативна смяна)
        // ==========================
        public static class ShiftWork
            {
            public const string DecimalTypeName = "decimal(12,1)";

            public const double MinReadingValue = 0;
            public const double MaxReadingValue = 1_000_000;

            public const double MinFuelValue = 0;
            public const double MaxFuelValue = 5000;

            public const int CreatedByMaxLength = 25;
            }


        // ==========================
        // ON-DEMAND REPAIR (непланов ремонт)
        // ==========================
        public static class OnDemandRepair
            {
            public const decimal MinMeterReading = 0m;
            public const decimal MaxMeterReading = 1_000_000m;

            public const int NotesMaxLength = 1000;

            public const string MeterReadingTypeName = "decimal(8,1)";
            }


        // ==========================
        // PLAN REPAIR (планов ремонт)
        // ==========================
        public static class PlanRepair
            {
            public const string DateTypeName = "date";

            public const int NotesMaxLength = 1000;
            public const int OccurrenceNotesMaxLength = 1000;

            public const int MinIntervalDays = 1;
            public const int MaxIntervalDays = 365;
            }


        // ==========================
        // BANDAGE MEASUREMENT (Измерване на бандажи)
        // ==========================
        public static class BandageMeasurement
            {
            // DB column types
            public const string DateTypeName = "date";
            public const string TimeTypeName = "time(0)";   // HH:mm, no seconds

            // Wheel position (ос и страна)
            public const int AxleMin = 2;
            public const int AxleMax = 6;

            public const int SideMaxLength = 16;           // "Left", "Right"

            // Card number split (Seq/YY)
            public const int CardSeqMin = 1;               // 1..9999
            public const int CardSeqMax = 9999;

            public const int CardYear2DigitsMin = 0;        // 00..99
            public const int CardYear2DigitsMax = 99;

            // Engine hours
            public const int EngineHoursMin = 0;

            // Workdays since last bandage change
            public const int WorkdaysAfterBandageChangeMin = 0;
            }
        }
    }