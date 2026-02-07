using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocomotiveManagement.Data.EntityValidation;

public static class RepairPlanConstraints
{

    public const int NotesMaxLength = 4000;


    public const string DateTypeName = "date";

    //  RecurrencePattern.EveryNDays
    public const int MinIntervalDays = 1;
    public const int MaxIntervalDays = 365;
}
