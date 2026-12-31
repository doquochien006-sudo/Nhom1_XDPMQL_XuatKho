using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Nhom1_QLXuatKho.DTO;

namespace Nhom1_QLXuatKho.DAL
{
    public class LoaiHangDAL
    {
        public List<LoaiHangDTO> GetAll()
        {
            DataTable bang = DataProvider.ExecuteQuery("usp_LoaiHang_DanhSach");
            List<LoaiHangDTO> ds = new List<LoaiHangDTO>();
            foreach (DataRow r in bang.Rows)
            {
                ds.Add(new LoaiHangDTO
                {
                    MaLH = r["MaLH"].ToString(),
                    TenLH = r["TenLH"].ToString(),
                    MoTa = r["MoTa"] == DBNull.Value ? null : r["MoTa"].ToString()
                });
            }
            return ds;
        }

        public int Them(LoaiHangDTO lh)
        {
            return DataProvider.ExecuteNonQuery("usp_LoaiHang_Them",
                new SqlParameter("@MaLH", lh.MaLH),
                new SqlParameter("@TenLH", lh.TenLH),
                new SqlParameter("@MoTa", (object)lh.MoTa ?? DBNull.Value));
        }

        public int Sua(LoaiHangDTO lh)
        {
            return DataProvider.ExecuteNonQuery("usp_LoaiHang_Sua",
                new SqlParameter("@MaLH", lh.MaLH),
                new SqlParameter("@TenLH", lh.TenLH),
                new SqlParameter("@MoTa", (object)lh.MoTa ?? DBNull.Value));
        }

        public int Xoa(string MaLH)
        {
            return DataProvider.ExecuteNonQuery("usp_LoaiHang_Xoa",
                new SqlParameter("@MaLH", MaLH));
        }
    }
}