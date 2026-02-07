using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocomotiveManagement.Data.Models.Entities
{
    public class NationalHoliday
    {
        [Key]
        public int Id { get; set; }
 
        [Required, MaxLength(2)]
        public string CountryCode { get; set; } = "BG";

        // Holiday date (date-only)
        [Required]
        [Column(TypeName = "date")]
        public DateTime Date { get; set; }

        // Localized (Bulgarian) name , ->"Освобождение"
        [Required, MaxLength(128)]
        public string LocalName { get; set; } = null!;

        // English name, e.g., "Liberation Day"
        [Required, MaxLength(128)]
        public string EnglishName { get; set; } = null!;

   
        public bool IsFixed { get; set; }        // Same date every year
        public bool IsGlobal { get; set; }       // Valid nationwide

   
        [MaxLength(128)]
        public string? TypesCsv { get; set; }

        // When this holiday row was last refreshed from the API (UTC)
        [Required]
        public DateTime LastSyncedOnUtc { get; set; } = DateTime.UtcNow;
    }
}