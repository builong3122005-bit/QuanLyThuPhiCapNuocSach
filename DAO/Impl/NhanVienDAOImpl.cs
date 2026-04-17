using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;
//using Microsoft.Data.SqlClient;

namespace DAO.impl
{
    public class NhanVienDAOImpl : INhanVienDAO
    {
        public List<NhanVienDTO> findById(int maNhanVien)
        {
            return command($"select * from tblNhanVien where iMaNV = {maNhanVien}");
        }

        public List<NhanVienDTO> command(string query)
        {
            List<NhanVienDTO> nhanVienDTOs = new List<NhanVienDTO>();

            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.CommandType = CommandType.Text;
                    using (SqlDataReader dataReader = sqlCommand.ExecuteReader())
                    {
                        while (dataReader.Read())
                        {
                            NhanVienDTO nhanVienDTO = new NhanVienDTO();
                            nhanVienDTO.MaNhanVien = int.Parse(dataReader["iMaNV"].ToString());
                            nhanVienDTO.HoTen = dataReader["sHoTen"].ToString();
                            nhanVienDTO.SoDienThoai = dataReader["sSoDienThoai"].ToString();
                            if (bool.Parse(dataReader["bGioiTinh"].ToString()) == true)
                            {
                                nhanVienDTO.GioiTinh = "nam";
                            }
                            else
                            {
                                nhanVienDTO.GioiTinh = "nữ";
                            }
                            nhanVienDTOs.Add(nhanVienDTO);
                        }
                    }
                }//cmd
                sqlConnection.Close();
            }

            return nhanVienDTOs;
        }

        public List<NhanVienDTO> getAll()
        {
            return command("select * from tblNhanVien");
        }

        public DataTable getAllByTable()
        {
            string query = "sp_NhanVien_GET";
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                        return dataTable;
                    }
                }//cmd
                sqlConnection.Close();
            }
        }
        // Mới thêm tìm kiếm theo số Năm 
        public DataTable TimKiemThamNienTheoNam(int soNam)
        {
            DataTable dataTable = new DataTable();
            // DÒNG QUAN TRỌNG NHẤT ĐỂ CRYSTAL REPORT NHẬN DIỆN ĐƯỢC BẢNG:
            dataTable.TableName = "tblNhanVien";
            string query = @"
                SELECT iMaNV, sHoTen, sSoDienThoai, bGioiTinh, NgayBatDau,
                       (YEAR(GETDATE()) - YEAR(NgayBatDau)) AS SoNamLamViec
                FROM tblNhanVien
                WHERE (YEAR(GETDATE()) - YEAR(NgayBatDau)) = @SoNam";

            try
            {
                using (SqlConnection sqlConnection = Connection.GetSqlConnection())
                {
                    sqlConnection.Open();
                    using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                    {
                        sqlCommand.CommandType = CommandType.Text;

                        // Gán giá trị tham số
                        sqlCommand.Parameters.AddWithValue("@SoNam", soNam);

                        using (SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand))
                        {
                            dataAdapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Bắt lỗi chuyên sâu của SQL Server (sai tên cột, lỗi cú pháp...)
                throw new Exception("Lỗi truy vấn cơ sở dữ liệu: " + ex.Message);
            }
            catch (Exception ex)
            {
                // Bắt các lỗi chung khác
                throw new Exception("Lỗi hệ thống khi tìm kiếm: " + ex.Message);
            }

            return dataTable;
        }
    }
}
