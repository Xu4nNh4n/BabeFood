using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QuanLyDoAnNhanh.Models
{
    public class ResetPasswordToken
    {
        [Key]
        public int ResetId { get; set; }

        [Required]
        [ForeignKey("TaiKhoan")]
        public int AccountID { get; set; }  // 🔥 đặt đúng tên FK trùng với AccountID

        public string OTP { get; set; }
        public DateTime ExpireAt { get; set; }

        public virtual Account TaiKhoan { get; set; }
    }
}