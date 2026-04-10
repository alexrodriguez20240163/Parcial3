using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Parcial3_GaleriaMusical.Models
{
    [Table("songs")]
    internal class Song
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [MaxLength(200)]
        public string? Title { get; set; }
        [MaxLength(100)]
        public string? Artist { get; set; }
        [MaxLength(100)]
        public string? FileName { get; set; }
        public int DurationSeconds { get; set; }
        public string DisplayText => $"{Title} - {Artist}";
    }
}
