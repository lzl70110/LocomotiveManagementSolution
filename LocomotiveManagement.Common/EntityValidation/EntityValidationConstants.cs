using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocomotiveManagement.Common.EntityValidation;
public static class EntityValidationConstants
    {
        public static class Locomotive
        {
            public const int LocomotiveNumberLength = 6;
            public const string LocomotiveNumberRegex = @"^[0-9]{2}-[0-9]{3}$";

            public const int MinWheelMeasuringPeriod = 1;
            public const int MaxWheelMeasuringPeriod = 30;

            public const int MinInterPlannedRepairPeriod = 26;
            public const int MaxInterPlannedRepairPeriod = 40;



        } 
    }
