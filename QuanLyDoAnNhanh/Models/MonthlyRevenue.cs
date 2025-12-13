using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using QuanLyDoAnNhanh.Models;
namespace QuanLyDoAnNhanh.Models
{
    public class MonthlyRevenue
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }

    public class YearlyRevenue
    {
        public int Year { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }
}