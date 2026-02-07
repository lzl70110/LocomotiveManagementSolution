using System;
using System.Threading;
using System.Threading.Tasks;
using LocomotiveManagement.Common.Enums;
using LocomotiveManagement.Data;
using LocomotiveManagement.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LocomotiveManagement.Infrastructure.Seeding
    {
    public sealed class LocomotiveSeeder : ILocomotiveSeeder
        {
        // fields
        private readonly AppDbContext db;
        private readonly SeedOptions opts;
        private readonly ILogger<LocomotiveSeeder> log;
        private readonly IStringLocalizer L;

        public LocomotiveSeeder(
            AppDbContext db,
            IOptions<SeedOptions> options,
            ILogger<LocomotiveSeeder> log,
            IStringLocalizerFactory locFactory)
            {
            this.db = db;
            this.opts = options.Value;
            this.log = log;

            // create localizer without referencing Web project types directly
            L = locFactory.Create(
                "LocomotiveManagement.Web.SharedResource", // baseName = <WebNamespace>.SharedResource
                "LocomotiveManagement.Web"                 // assembly = Web project assembly name
            );
            }

        public async Task<int> SeedAsync(CancellationToken ct = default)
            {
            // If no config data, stop.
            if (opts.Locomotives.Count == 0) return 0;

            var added = 0;

            foreach (var it in opts.Locomotives)
                {
                // Skip invalid rows.
                if (string.IsNullOrWhiteSpace(it.Number)) continue;

                // Already exists?
                var exists = await db.Locomotives
                    .AsNoTracking()
                    .AnyAsync(x => x.Number == it.Number, ct);

                if (exists) continue;

                // Parse enums from text with defaults
                var type = ParseEnum(it.LocomotiveType, LocomotiveType.Shunter);
                var unit = ParseEnum(it.MeasuringUnit, MeasuringUnits.Mh);

                // Insert new row
                db.Locomotives.Add(new Locomotive
                    {
                    Number = it.Number,
                    LocomotiveType = type,
                    MeasuringUnit = unit,
                    WheelMeasuringPeriod = it.WheelMeasuringPeriod,
                    InterPlannedRepairPeriod = it.InterPlannedRepairPeriod,
                    Comment = it.Comment,
                    CreatedBy = "Seeder"
                    // CreatedOn -> DB default (GETUTCDATE())
                    });

                added++;
                }

            if (added > 0)
                await db.SaveChangesAsync(ct);

            // Localized message (bg/en), simple text
            log.LogInformation(L["Seed_Locomotives_Done", added]);
            return added;
            }

        // Try to parse enum from text (case-insensitive). If fail -> fallback.
        private static TEnum ParseEnum<TEnum>(string? text, TEnum fallback) where TEnum : struct, Enum
            => (!string.IsNullOrWhiteSpace(text) && Enum.TryParse<TEnum>(text, true, out var v)) ? v : fallback;
        }
    }