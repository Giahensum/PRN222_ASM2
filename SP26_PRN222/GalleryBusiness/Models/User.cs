using System;
using System.ComponentModel.DataAnnotations;

namespace GalleryBusiness.Models
{
    public class User
    {
        [Key]
        public int ID { get; set; } // Primary Key, Identity

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Student"; // Chỉ nhận "Admin" hoặc "Student"

        public DateTime CreatedAt { get; set; } = DateTime.Now; // Mặc định là thời gian hiện tại
    }
}