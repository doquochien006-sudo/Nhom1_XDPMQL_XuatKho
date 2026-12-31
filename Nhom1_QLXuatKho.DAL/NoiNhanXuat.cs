using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Nhom1_QLXuatKho.DTO;

namespace Nhom1_QLXuatKho.DAL
{
    public class NoiNhanXuatDAL
    {
        public List<NoiNhanXuatDTO> GetAll(string NhomNoiNhan = null)
        {
            DataTable bang = DataProvider.ExecuteQuery("usp_NoiNhanXuat_DanhSach",
                new SqlParameter("@NhomNoiNhan", (object)NhomNoiNhan ?? DBNull.Value));
            List<NoiNhanXuatDTO> ds = new List<NoiNhanXuatDTO>();
            foreach (DataRow r in bang.Rows)
            {
                ds.Add(new NoiNhanXuatDTO
                {
                    MaNN = r["MaNN"].ToString(),
                    TenNN = r["TenNN"].ToString(),
                    NhomNoiNhan = r["NhomNoiNhan"].ToString(),
                    MoTa = r["MoTa"] == DBNull.Value ? null : r["MoTa"].ToString()
                });
            }
            return ds;
        }

        public int Them(NoiNhanXuatDTO nn)
        {
            return DataProvider.ExecuteNonQuery("usp_NoiNhanXuat_Them",
                new SqlParameter("@MaNN", nn.MaNN),
                new SqlParameter("@TenNN", nn.TenNN),
                new SqlParameter("@NhomNoiNhan", nn.NhomNoiNhan),
                new SqlParameter("@MoTa", (object)nn.MoTa ?? DBNull.Value));
        }

        public int Sua(NoiNhanXuatDTO nn)
        {
            return DataProvider.ExecuteNonQuery("usp_NoiNhanXuat_Sua",
                new SqlParameter("@MaNN", nn.MaNN),
                new SqlParameter("@TenNN", nn.TenNN),
                new SqlParameter("@NhomNoiNhan", nn.NhomNoiNhan),
                new SqlParameter("@MoTa", (object)nn.MoTa ?? DBNull.Value));
        }

        public int Xoa(string MaNN)
        {
            return DataProvider.ExecuteNonQuery("usp_NoiNhanXuat_Xoa",
                new SqlParameter("@MaNN", MaNN));
        }
    }
}