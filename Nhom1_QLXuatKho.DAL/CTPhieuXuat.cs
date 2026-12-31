using System;
using System.Data.SqlClient;
using Nhom1_QLXuatKho.DTO;

namespace Nhom1_QLXuatKho.DAL
{
    public class CTPhieuXuatDAL
    {
        public int Them(SqlConnection ketNoi, SqlTransaction giaoTac, CTPhieuXuatDTO ct)
        {
            return DataProvider.ExecuteNonQuery(ketNoi, giaoTac, "usp_CTPhieuXuat_Them",
                new SqlParameter("@MaPX", ct.MaPX),
                new SqlParameter("@MaHH", ct.MaHH),
                new SqlParameter("@SoLuongXuat", ct.SoLuongXuat),
                new SqlParameter("@GhiChu", (object)ct.GhiChu ?? DBNull.Value));
        }

        public int XoaTheoPhieu(SqlConnection ketNoi, SqlTransaction giaoTac, int MaPX)
        {
            return DataProvider.ExecuteNonQuery(ketNoi, giaoTac, "usp_CTPhieuXuat_XoaTheoPhieu",
                new SqlParameter("@MaPX", MaPX));
        }
    }
}