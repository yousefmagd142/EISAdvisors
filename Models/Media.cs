using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EISAdvisors.Web.Models
{
    public class Media
    {
        public int Id { get; set; }

        [Required, StringLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string MediaType { get; set; } = string.Empty; // "Image" or "Video"

        [StringLength(100)]
        public string FileExtension { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        public DateTime UploadedDate { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        /// <summary>
        /// FilePath is stored with the app-relative "~/" prefix. Razor's tag-helper URL resolution only
        /// rewrites "~/" for attribute values known at compile time, not values from a C# expression like
        /// @media.FilePath, so views should render this instead of FilePath directly.
        /// </summary>
        [NotMapped]
        public string ResolvedPath => FilePath.StartsWith("~/", StringComparison.Ordinal) ? FilePath[1..] : FilePath;
    }
}
