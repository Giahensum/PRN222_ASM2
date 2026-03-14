using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GalleryBusiness.Models
{
    public class Session
    {
        [Key]
        [StringLength(50)]
        public string SessionID { get; set; } = Guid.NewGuid().ToString(); // Unique Session Token

        [Required]
        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public User? User { get; set; } // Khóa ngoại liên kết tới bảng User

        [StringLength(20)]
        public string Role { get; set; } = string.Empty; // "Admin" or "Student"

        public DateTime ExpiresAt { get; set; }
    }
}