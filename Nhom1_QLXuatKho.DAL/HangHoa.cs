using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Nhom1_QLXuatKho.DTO;

namespace Nhom1_QLXuatKho.DAL
{
    public class HangHoaDAL
    {
        public List<HangHoaDTO> TimKiem(string TuKhoa = null, string MaLH = null)
        {
            DataTable bang = DataProvider.ExecuteQuery("usp_HangHoa_TimKiem",
                new SqlParameter("@TuKhoa", (object)TuKhoa ?? DBNull.Value),
                new SqlParameter("@MaLH", (object)MaLH ?? DBNull.Value));
            List<HangHoaDTO> ds = new List<HangHoaDTO>();
            foreach (DataRow r in bang.Rows)
            {
                ds.Add(new HangHoaDTO
                {
                    MaHH = r["MaHH"].ToString(),
                    MaLH = r["MaLH"].ToString(),
                    MaVach = r["MaVach"].ToString(),
                    TenHH = r["TenHH"].ToString(),
                    DonViTinh = r["DonViTinh"].ToString(),
                    DonGiaVon = Convert.ToDecimal(r["DonGiaVon"]),
                    SoLuongTon = Convert.ToInt32(r["SoLuongTon"]),
                    DinhMucToiThieu = Convert.ToInt32(r["DinhMucToiThieu"])
                });
            }
            return ds;
        }

        public int Them(HangHoaDTO hh)
        {
            return DataProvider.ExecuteNonQuery("usp_HangHoa_Them",
                new SqlParameter("@MaHH", hh.MaHH),
                new SqlParameter("@MaLH", hh.MaLH),
                new SqlParameter("@MaVach", hh.MaVach),
                new SqlParameter("@TenHH", hh.TenHH),
                new SqlParameter("@DonViTinh", hh.DonViTinh),
                new SqlParameter("@DonGiaVon", hh.DonGiaVon),
                new SqlParameter("@SoLuongTon", hh.SoLuongTon),
                new SqlParameter("@DinhMucToiThieu", hh.DinhMucToiThieu));
        }

        public int Sua(HangHoaDTO hh)
        {
            return DataProvider.ExecuteNonQuery("usp_HangHoa_Sua",
                new SqlParameter("@MaHH", hh.MaHH),
                new SqlParameter("@MaLH", hh.MaLH),
                new SqlParameter("@MaVach", hh.MaVach),
                new SqlParameter("@TenHH", hh.TenHH),
                new SqlParameter("@DonViTinh", hh.DonViTinh),
                new SqlParameter("@DonGiaVon", hh.DonGiaVon),
                new SqlParameter("@DinhMucToiThieu", hh.DinhMucToiThieu));
        }

        public int Xoa(string maHH)
        {
            return DataProvider.ExecuteNonQuery("usp_HangHoa_Xoa",
                new SqlParameter("@MaHH", maHH));
        }

        public DataTable LichSuXuat(string MaHH, DateTime? TuNgay = null, DateTime? DenNgay = null)
        {
            return DataProvider.ExecuteQuery("usp_HangHoa_LichSuXuat",
                new SqlParameter("@MaHH", MaHH),
                new SqlParameter("@TuNgay", (object)TuNgay ?? DBNull.Value),
                new SqlParameter("@DenNgay", (object)DenNgay ?? DBNull.Value));
        }
    }
}