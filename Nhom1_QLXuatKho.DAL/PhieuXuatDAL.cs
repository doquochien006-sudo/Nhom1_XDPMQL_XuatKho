using System;
using System.Data;
using System.Data.SqlClient;
using Nhom1_QLXuatKho.DTO;

namespace Nhom1_QLXuatKho.DAL
{
    public class PhieuXuatDAL
    {
        public int Them(SqlConnection ketNoi, SqlTransaction giaoTac, PhieuXuatDTO px)
        {
            using (SqlCommand cmd = new SqlCommand("usp_PhieuXuat_Them", ketNoi, giaoTac))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaNN", px.MaNN);
                cmd.Parameters.AddWithValue("@NguoiLap", px.NguoiLap);
                cmd.Parameters.AddWithValue("@GhiChu", (object)px.GhiChu ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int Sua(SqlConnection ketNoi, SqlTransaction giaoTac, PhieuXuatDTO px)
        {
            return DataProvider.ExecuteNonQuery(ketNoi, giaoTac, "usp_PhieuXuat_Sua",
                new SqlParameter("@MaPX", px.MaPX),
                new SqlParameter("@MaNN", px.MaNN),
                new SqlParameter("@NguoiLap", px.NguoiLap),
                new SqlParameter("@GhiChu", (object)px.GhiChu ?? DBNull.Value));
        }

        public int Huy(int maPX, string nguoiLap)
        {
            return DataProvider.ExecuteNonQuery("usp_PhieuXuat_Huy",
                new SqlParameter("@MaPX", maPX),
                new SqlParameter("@NguoiLap", nguoiLap));
        }

        public int Duyet(int maPX, string nguoiDuyet)
        {
            return DataProvider.ExecuteNonQuery("usp_PhieuXuat_Duyet",
                new SqlParameter("@MaPX", maPX),
                new SqlParameter("@NguoiDuyet", nguoiDuyet));
        }

        public int TuChoi(int maPX, string nguoiDuyet, string lyDoTuChoi)
        {
            return DataProvider.ExecuteNonQuery("usp_PhieuXuat_TuChoi",
                new SqlParameter("@MaPX", maPX),
                new SqlParameter("@NguoiDuyet", nguoiDuyet),
                new SqlParameter("@LyDoTuChoi", lyDoTuChoi));
        }

        public DataTable TimKiem(DateTime? TuNgay = null, DateTime? DenNgay = null, string TrangThai = null, string MaNN = null)
        {
            return DataProvider.ExecuteQuery("usp_PhieuXuat_TimKiem",
                new SqlParameter("@TuNgay", (object)TuNgay ?? DBNull.Value),
                new SqlParameter("@DenNgay", (object)DenNgay ?? DBNull.Value),
                new SqlParameter("@TrangThai", (object)TrangThai ?? DBNull.Value),
                new SqlParameter("@MaNN", (object)MaNN ?? DBNull.Value));
        }

        public DataTable LayChiTiet(int MaPX)
        {
            return DataProvider.ExecuteQuery("usp_PhieuXuat_LayChiTiet",
                new SqlParameter("@MaPX", MaPX));
        }
    }
}