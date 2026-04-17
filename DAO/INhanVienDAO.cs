using System.Collections.Generic;
using System.Data;
using DTO;

namespace DAO
{
    public interface INhanVienDAO
    {
        List<NhanVienDTO> command(string query);
        List<NhanVienDTO> getAll();
        List<NhanVienDTO> findById(int maNhanVien);
        DataTable getAllByTable();

        //New
        DataTable TimKiemThamNienTheoNam(int soNam);
    }
}
