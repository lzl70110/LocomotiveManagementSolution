// LocomotiveManagement.Services/Holidays/NationalHolidaySyncService.cs
using System.Net.Http.Json;
using LocomotiveManagement.Data;
using LocomotiveManagement.Data.Models.Entities;
using LocomotiveManagement.Services.Holidays;
using Microsoft.EntityFrameworkCore;

namespace LocomotiveManagement.Services
    {
    public sealed class NationalHolidaySyncService : INationalHolidaySyncService
        {
        private readonly AppDbContext _db;
        private readonly HttpClient _http;

        public NationalHolidaySyncService(AppDbContext db, HttpClient http)
            {
            _db = db;
            _http = http;
            _http.BaseAddress ??= new Uri("https://date.nager.at/api/v3/");
            if (_http.Timeout == TimeSpan.Zero) _http.Timeout = TimeSpan.FromSeconds(20);
            }

        public async Task<int> EnsureCurrentAndNextYearAsync(string countryCode = "BG", bool overwrite = false, CancellationToken ct = default)
            {
            var y = DateTime.UtcNow.Year;
            var total = 0;
            total += await SyncYearAsync(y, countryCode, overwrite, ct);
            total += await SyncYearAsync(y + 1, countryCode, overwrite, ct);
            return total;
            }

        public async Task<int>? SyncYearAsync(int year, string countryCode = "BG", bool overwrite = false,
            CancellationToken ct = default)
            {
            var items = await SafeGetAsync<NagerHolidayDto[]>($"PublicHolidays/{year}/{countryCode}", ct)
                       ?? Array.Empty<NagerHolidayDto>();

            var upserts = 0;

            foreach (var d in items)
                {
                var date = d.Date.Date;

                var existing = await _db.NationalHolidays
                    .FirstOrDefaultAsync(h => h.CountryCode == countryCode && h.Date == date, ct);

                if (existing == null)
                    {
                    _db.NationalHolidays.Add(new NationalHoliday
                        {
                        CountryCode = countryCode,
                        Date = date,
                        LocalName = d.LocalName,
                        EnglishName = d.Name,
                        IsFixed = d.Fixed,
                        IsGlobal = d.Global,
                        TypesCsv = (d.Types is { Length: > 0 }) ? string.Join(',', d.Types) : null,
                        LastSyncedOnUtc = DateTime.UtcNow
                        });
                    upserts++;
                    }
                else if (overwrite)
                    {
                    existing.LocalName = d.LocalName;
                    existing.EnglishName = d.Name;
                    existing.IsFixed = d.Fixed;
                    existing.IsGlobal = d.Global;
                    existing.TypesCsv = (d.Types is { Length: > 0 }) ? string.Join(',', d.Types) : null;
                    existing.LastSyncedOnUtc = DateTime.UtcNow;
                    upserts++;
                    }
                }

            if (upserts > 0) await _db.SaveChangesAsync(ct);
            return upserts;
            }

        private async Task<T?> SafeGetAsync<T>(string url, CancellationToken ct)
            {
            try { return await _http.GetFromJsonAsync<T>(url, ct); }
            catch { return default; }
            }

        private sealed class NagerHolidayDto
            {
            public DateTime Date { get; set; }
            public string LocalName { get; set; } = null!;
            public string Name { get; set; } = null!;
            public string CountryCode { get; set; } = null!;
            public bool Fixed { get; set; }
            public bool Global { get; set; }
            public string[]? Types { get; set; }
            }
        }
    }