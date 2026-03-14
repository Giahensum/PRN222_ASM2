using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GalleryBusiness.Models
{
    public class BorrowRecord
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public User? User { get; set; } // Khóa ngoại liên kết tới bảng User

        [Required]
        public int BookID { get; set; }
        [ForeignKey("BookID")]
        public Book? Book { get; set; } // Khóa ngoại liên kết tới bảng Book

        public DateTime BorrowDate { get; set; } = DateTime.Now;

        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14); // Tự động set hạn trả sau 14 ngày

        public bool Returned { get; set; } = false; // Mặc định là false (chưa trả)
    }
}