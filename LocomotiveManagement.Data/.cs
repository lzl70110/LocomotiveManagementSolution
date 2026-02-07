namespace LocomotiveManagement.Common.EntityValidation
{
    public static class EntityValidationConstants
    {
        // ... (останалите nested класове)

        public static class WheelMeasurement
        {
            // DB column types
            public const string DateTypeName = "date";
            public const string TimeTypeName = "time(0)"; // HH:mm, no seconds

            // Text lengths
            public const int SideMaxLength = 6;                 // "Left", "Right"
            public const int CardNumberMaxLength = 32;
            public const int LastCheckCardNumberMaxLength = 32;

            // Numeric ranges
            public const int EngineHoursMin = 0;
            public const int WorkdaysAfterBandageChangeMin = 0;

            // Axle as integer range 2..6 (per your last message)
            public const int AxleMin = 2;
            public const int AxleMax = 6;

            // (Optional) canonical values for service-level validation
            public static readonly string[] AllowedSides = { "Left", "Right" };
        }
    }
}