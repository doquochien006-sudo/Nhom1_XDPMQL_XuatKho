using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Nhom1_QLXuatKho.DTO;

namespace Nhom1_QLXuatKho.DAL
{
    public class TaiKhoanDAL
    {
        public List<TaiKhoanDTO> GetAll()
        {
            DataTable bang = DataProvider.ExecuteQuery("usp_TaiKhoan_DanhSach");
            List<TaiKhoanDTO> ds = new List<TaiKhoanDTO>();

            foreach (DataRow r in bang.Rows)
            {
                ds.Add(new TaiKhoanDTO
                {
                    MaTK = r["MaTK"].ToString(),
                    TenDN = r["TenDN"].ToString(),
                    HoTen = r["HoTen"].ToString(),
                    VaiTro = r["VaiTro"].ToString(),
                    TrangThai = r["TrangThai"] != DBNull.Value && Convert.ToBoolean(r["TrangThai"])
                });
            }

            return ds;
        }

        public DataTable DangNhap(string TenDN, string MatKhau)
        {
            return DataProvider.ExecuteQuery("usp_TaiKhoan_DangNhap",
                new SqlParameter("@TenDN", TenDN),
                new SqlParameter("@MatKhau", MatKhau));
        }

        public int Them(TaiKhoanDTO tk, string MatKhau)
        {
            return DataProvider.ExecuteNonQuery("usp_TaiKhoan_Them",
                new SqlParameter("@MaTK", tk.MaTK),
                new SqlParameter("@TenDN", tk.TenDN),
                new SqlParameter("@MatKhau", MatKhau),
                new SqlParameter("@HoTen", tk.HoTen),
                new SqlParameter("@VaiTro", tk.VaiTro),
                new SqlParameter("@TrangThai", tk.TrangThai));
        }

        public int Sua(TaiKhoanDTO tk)
        {
            return DataProvider.ExecuteNonQuery("usp_TaiKhoan_Sua",
                new SqlParameter("@MaTK", tk.MaTK),
                new SqlParameter("@HoTen", tk.HoTen),
                new SqlParameter("@VaiTro", tk.VaiTro),
                new SqlParameter("@TrangThai", tk.TrangThai));
        }

        public int DoiMatKhau(string maTK, string MatKhauCu, string MatKhauMoi)
        {
            return DataProvider.ExecuteNonQuery("usp_TaiKhoan_DoiMatKhau",
                new SqlParameter("@MaTK", maTK),
                new SqlParameter("@MatKhauCu", MatKhauCu),
                new SqlParameter("@MatKhauMoi", MatKhauMoi));
        }
    }
}