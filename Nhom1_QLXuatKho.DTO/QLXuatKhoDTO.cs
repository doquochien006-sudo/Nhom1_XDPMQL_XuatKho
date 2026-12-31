using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nhom1_QLXuatKho.DTO
{
    public class TaiKhoanDTO
    {
        public string MaTK { get; set; }
        public string TenDN { get; set; }
        public string MaKhau { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
    }
    public class LoaiHangDTO
    {
        public string MaLH { get; set; }
        public string TenLH { get; set; }
        public string MoTa { get; set; }
    }
         
        public class HangHoaDTO
        {
            public string MaHH { get; set; }
            public string MaLH { get; set; }
            public string MaVach { get; set; }
            public string TenHH { get; set; }
            public string DonViTinh { get; set; }
            public decimal DonGiaVon { get; set; }
            public int SoLuongTon { get; set; }
            public int DinhMucToiThieu { get; set; }
        }
        public class NoiNhanXuatDTO
        {
            public string MaNN { get; set; }
            public string TenNN { get; set; }
            public string NhomNoiNhan { get; set; }
            public string MoTa { get; set; }

        }
        public class PhieuXuatDTO
        {
            public string MaPX { get; set; }
            public DateTime NgayLap { get; set; }
            public string MaNN { get; set; }
            public string NguoiLap { get; set; }
            public string NguoiDuyet { get; set; }
            public DateTime NgayDuyet { get; set; }
            public string TrangThai { get; set; }
            public string LyDoTuChoi { get; set; }
            public string GhiChu { get; set; }
        }
        public class CTPhieuXuatDTO
        {
            public int MaPX { get; set; }
            public string MaHH { get; set; }
            public int SoLuongXuat { get; set; }
            public decimal DonGiaXuat { get; set; }
            public string GhiChu { get; set; }
        }
    }
