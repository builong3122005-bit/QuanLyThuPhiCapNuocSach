using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BUS;
using DAO.impl;
using Report;

namespace GUI
{
    public partial class NhanVienGUI : Form
    {
        private NhanVienBUS nhanVienBUS;
        string connectionString = Connection.connectionString;

        public NhanVienGUI()
        {
            nhanVienBUS = new NhanVienBUS();
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void NhanVienGUI_Load(object sender, EventArgs e)
        {
            dgvNhanVien.DataSource = nhanVienBUS.getAllByDataTable();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (SqlConnection Cnn = new SqlConnection(connectionString))
            {
                Cnn.Open();
                string query = "spNhanVien_Insert";

                using (SqlCommand cmd = new SqlCommand(query, Cnn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@sHoTen", txtHoTen.Text);
                    cmd.Parameters.AddWithValue("@sSoDienThoai", txtSoDienThoai.Text);
                    cmd.Parameters.AddWithValue("@sEmail", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@sDiaChi", txtDiaChi.Text);
                    string gioiTinh;
                    if (radNam.Checked = true)
                    {
                        gioiTinh = "1";
                        cmd.Parameters.AddWithValue("@bGioiTinh", gioiTinh);
                    }
                    else if (radNu.Checked = true)
                    {
                        gioiTinh = "0";
                        cmd.Parameters.AddWithValue("@bGioiTinh", gioiTinh);
                    }
                    else
                    {
                        gioiTinh = null;
                        cmd.Parameters.AddWithValue("@bGioiTinh", gioiTinh);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
            LoadDataNV();
            //if (checkHopLe())
            //{
            //    btnThem.Enabled = true;
            //}

            //MessageBox.Show("Thêm thành công");

        }

        //private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    //if (e.RowIndex >= 0) // Đảm bảo không bấm vào tiêu đề cột
        //    //{
        //    //    DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

        //    //    if (row.Cells["Giới tính"].Value.ToString() == "Nam")
        //    //    {
        //    //        radNam.Checked = true;
        //    //    }
        //    //    else if (row.Cells["Giới tính"].Value.ToString() == "Nữ")
        //    //    {
        //    //        radNu.Checked = true;
        //    //    }
        //    //    else
        //    //    {
        //    //        radKhongLuaChon.Checked = true;
        //    //    }

        //    //    txtHoTen.Text = row.Cells["Họ tên"].Value.ToString();
        //    //    txtSoDienThoai.Text = row.Cells["Số điện thoại"].Value.ToString();
        //    //    txtDiaChi.Text = row.Cells["Địa chỉ"].Value.ToString();
        //    //    txtEmail.Text = row.Cells["Email"].Value.ToString();
        //    //    //radNam.Text = row.Cells["Ngày đăng ký"].Value.ToString();
        //    //}
        //}

        private void btnSua_Click(object sender, EventArgs e)
        {
            int maNV = Convert.ToInt32(dgvNhanVien.SelectedRows[0].Cells["Mã Nhân Viên"].Value);
            string diaChi = dgvNhanVien.SelectedRows[0].Cells["Địa chỉ"].Value.ToString();
            string Email = dgvNhanVien.SelectedRows[0].Cells["Email"].Value.ToString();
            string hoTen = dgvNhanVien.SelectedRows[0].Cells["Họ tên"].Value.ToString();
            string soDienThoai = dgvNhanVien.SelectedRows[0].Cells["Số điện thoại"].Value.ToString();
            string gioiTinh = dgvNhanVien.SelectedRows[0].Cells["Giới tính"].Value.ToString();

            NhanVienGUI_Sua formSuaNV = new NhanVienGUI_Sua(maNV, diaChi, Email, hoTen, soDienThoai, gioiTinh);
            formSuaNV.Show();
            formSuaNV.FormClosed += (s, arg) => LoadDataNV();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count > 0) // Kiểm tra có chọn dòng không
            {
                int maKH = Convert.ToInt32(dgvNhanVien.SelectedRows[0].Cells["Mã Nhân Viên"].Value);

                // Hiển thị hộp thoại xác nhận trước khi xóa
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            using (SqlCommand cmd = new SqlCommand("sp_NhanVien_Delete", conn))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@iMaNV", maKH);

                                int rowsAffected = cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            LoadDataNV();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string gioiTinh;
            string hoTen = txtHoTen.Text;  // Tên khách hàng
            string soDienThoai = txtSoDienThoai.Text;  // Số điện thoại
            string Email = txtEmail.Text;  // Số điện thoại
            string diaChi = txtDiaChi.Text;  // Số điện thoại


            // Kiểm tra nếu ít nhất một trường được nhập
            if (string.IsNullOrEmpty(hoTen) && string.IsNullOrEmpty(soDienThoai) && !radNam.Checked && !radNu.Checked && !radKhongLuaChon.Checked)
            {
                MessageBox.Show("Vui lòng nhập ít nhất một thông tin để tìm kiếm.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("spNhanVien_Search", conn);
                cmd.CommandType = CommandType.StoredProcedure;  // Sử dụng stored procedure

                // Thêm tham số vào câu lệnh stored procedure
                cmd.Parameters.AddWithValue("@sHoTen", string.IsNullOrEmpty(hoTen) ? (object)DBNull.Value : hoTen);
                cmd.Parameters.AddWithValue("@sSoDienThoai", string.IsNullOrEmpty(soDienThoai) ? (object)DBNull.Value : soDienThoai);
                cmd.Parameters.AddWithValue("@sEmail", string.IsNullOrEmpty(Email) ? (object)DBNull.Value : Email);
                cmd.Parameters.AddWithValue("@sDiaChi", string.IsNullOrEmpty(diaChi) ? (object)DBNull.Value : diaChi);

                // Thêm tham số cho giới tính
                if (radNam.Checked)
                    cmd.Parameters.AddWithValue("@bGioiTinh", 1);  // 1 cho Nam
                else if (radNu.Checked)
                    cmd.Parameters.AddWithValue("@bGioiTinh", 0);  // 0 cho Nữ
                else
                    cmd.Parameters.AddWithValue("@bGioiTinh", DBNull.Value);  // Nếu không chọn giới tính, truyền NULL

                // Mở kết nối và thực hiện truy vấn
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dt.Columns["iMaNV"].ColumnName = "Mã nhân viên";
                dt.Columns["bGioiTinh"].ColumnName = "Giới tính";
                dt.Columns["sSoDienThoai"].ColumnName = "Số điện thoại";
                dt.Columns["sHoTen"].ColumnName = "Họ tên";
                dt.Columns["sDiaChi"].ColumnName = "Địa chỉ";
                dt.Columns["sEmail"].ColumnName = "Email";

                dgvNhanVien.DataSource = dt;

                // Xử lý dữ liệu hiển thị lên DataGridView
                //dgvNhanVien.AutoGenerateColumns = false;  // Tắt tự động tạo cột cho DataGridView
                //dgvNhanVien.Rows.Clear();  // Xóa hết các dòng cũ trong DataGridView

                //if (dt.Rows.Count > 0)
                //{
                //    // Thêm từng dòng dữ liệu vào DataGridView
                //    foreach (DataRow dr in dt.Rows)
                //    {
                //        dgvNhanVien.Rows.Add(
                //            dr["iMaNV"].ToString(),
                //            dr["sHoTen"].ToString(),
                //            dr["sSoDienThoai"].ToString(),
                //            Convert.ToBoolean(dr["bGioiTinh"]) ? "Nam" : "Nữ"
                //        );
                //    }
                //}
            }
        }

        private void btnXuatDSNhanVien_Click(object sender, EventArgs e)
        {
            NhanVienReportcs nhanVienReport = new NhanVienReportcs();
            string filePath = Application.StartupPath + "\\CrystalReport_NhanVien.rpt";
            string recordFilter = "";
            if (dgvNhanVien.SelectedRows.Count > 0)
            {
                int id = int.Parse(dgvNhanVien.SelectedRows[0].Cells[0].Value.ToString());
                recordFilter = "{tblNhanVien.iMaNV} = " + id + " ";

                MessageBox.Show(recordFilter);
            }


            nhanVienReport.showReport(filePath, "", recordFilter);
            nhanVienReport.Show();
        }
        private void LoadDataNV()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "sp_NhanVien_GET"; // Thay TenBang bằng tên bảng của bạn
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvNhanVien.DataSource = dt;
            }
        }

        private void btnTimKiemNam_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu từ TextBox và ép kiểu sang số nguyên (int)
                int soNamCanTim = int.Parse(txtTimKiemNam.Text);

                // 2. Gọi tầng BUS
                NhanVienBUS bus = new NhanVienBUS();
                DataTable dtKetQua = bus.TimKiemThamNien(soNamCanTim);

                // THÊM DÒNG NÀY ĐỂ XÓA TRẮNG LƯỚI CŨ TRƯỚC KHI ĐỔ DỮ LIỆU MỚI VÀO
                MessageBox.Show("SQL tìm được: " + dtKetQua.Rows.Count + " nhân viên.");

                dgvNhanVien.DataSource = null;
                // 3. Hiển thị lên lưới dữ liệu (Giả sử bảng DataGridView của em tên là dgvNhanVien)
                dgvNhanVien.DataSource = dtKetQua;

                // Báo lỗi nếu không có ai
                if (dtKetQua.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhân viên nào có thâm niên " + soNamCanTim + " năm!");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!");
            }
        }

        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra lưới (DataGridView) có đang chứa dữ liệu thực sự hay không
                if (dgvNhanVien.DataSource == null)
                {
                    MessageBox.Show("Chưa có danh sách dữ liệu. Vui lòng bấm Tìm Kiếm trước khi in!",
                                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Dừng, không mở Form in nữa
                }

                // Lấy DataTable từ lưới
                DataTable dtDeIn = (DataTable)dgvNhanVien.DataSource;

                // 2. Kiểm tra bảng có dòng nào không (Nhỡ tìm kiếm ra 0 người)
                if (dtDeIn.Rows.Count == 0)
                {
                    MessageBox.Show("Danh sách trống! Không có nhân viên nào thỏa mãn để in.",
                                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Mở Form chứa Crystal Report và truyền dữ liệu
                Report.NhanVienReportcs formReport = new Report.NhanVienReportcs();
                string filePath = Application.StartupPath + "\\CrystalReport_NhanVien.rpt";
                formReport.InBaoCaoDanhSach(filePath, dtDeIn);
                formReport.Show();
            }
            catch (Exception ex)
            {
                // Bắt mọi lỗi khác khi người dùng bấm nút in
                MessageBox.Show("Không thể mở form in báo cáo do lỗi:\n" + ex.Message,
                                "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //private void findAll()
        //{
        //    Dictionary<string, object> param = new Dictionary<string, object>();
        //    string gioiTinh = "";
        //    if (radNam.Checked = true)
        //        gioiTinh = "1";
        //    if (radNu.Checked = true)
        //        gioiTinh = "0";
        //    if (radKhongLuaChon.Checked = true)
        //        gioiTinh = null;
        //    param["@sHoTen"] = txtHoTen.Text;
        //    param["@sSoDienThoai"] = txtSoDienThoai.Text;
        //    param["@bGioiTinh"] = gioiTinh;

        //    try
        //    {
        //        dgvNhanVien.DataSource = nhanVienBUS.findAll(param);
        //    }
        //    catch (DatabaseException ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}

        //private void txtHoTen_TextChanged(object sender, EventArgs e)
        //{
        //    findAll();
        //}

        //private void txtSoDienThoai_TextChanged(object sender, EventArgs e)
        //{
        //    findAll();
        //}
    }
}
