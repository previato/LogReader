using System.ComponentModel.DataAnnotations;

namespace LogReader.Data
{
    internal sealed class DirectoryServiceMapping
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string DirectoryPath { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        public string ServiceName { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        public string ServiceDisplayName { get; set; } = string.Empty;
    }
}
