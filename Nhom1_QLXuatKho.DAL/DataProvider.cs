using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Nhom1_QLXuatKho.DAL
{
    public static class DataProvider
    {
        private static readonly string chuoiKetNoi =
            ConfigurationManager.ConnectionStrings["Nhom1_QLXuatKho"].ConnectionString;
        public static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(chuoiKetNoi);
        }
        private static SqlCommand TaoLenh(
            SqlConnection ketNoi,
            SqlTransaction giaoTac,
            string tenThuTuc, 
            SqlParameter[] thamSo)
        {
            SqlCommand lenh = new SqlCommand(tenThuTuc, ketNoi, giaoTac);
            lenh.CommandType = CommandType.StoredProcedure;
            if (thamSo != null) lenh.Parameters.AddRange(thamSo);
            return lenh;
        }

        //truy van tra ve
        public static DataTable ExecuteQuery(string tenThuTuc, params SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = TaoKetNoi())
            using (SqlCommand lenh = TaoLenh(ketNoi, null, tenThuTuc, thamSo))
            using (SqlDataAdapter boDoc = new SqlDataAdapter(lenh))
            {
                DataTable bang = new DataTable();
                boDoc.Fill(bang);
                return bang;
            }
        }
        //them sua xoa
        public static int ExecuteNonQuery(string tenThuTuc, params SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = TaoKetNoi())
            using (SqlCommand lenh = TaoLenh(ketNoi, null, tenThuTuc, thamSo))
            {
                ketNoi.Open();
                return lenh.ExecuteNonQuery();
            }
        }

        // tra ve  1 gia tri 
        public static object ExecuteScalar(string tenThuTuc, params SqlParameter[] thamSo)
        {
            using (SqlConnection ketNoi = TaoKetNoi())
            using (SqlCommand lenh = TaoLenh(ketNoi, null, tenThuTuc, thamSo))
            {
                ketNoi.Open();
                return lenh.ExecuteScalar();
            }
        }

        //dung trong bai 7
        public static int ExecuteNonQuery(
            SqlConnection ketNoi,
            SqlTransaction giaoTac,
            string tenThuTuc,
            params SqlParameter[] thamSo)
        {
            using (SqlCommand lenh = TaoLenh(ketNoi, giaoTac, tenThuTuc, thamSo))
            {
                return lenh.ExecuteNonQuery();
            }
        }
    }
}