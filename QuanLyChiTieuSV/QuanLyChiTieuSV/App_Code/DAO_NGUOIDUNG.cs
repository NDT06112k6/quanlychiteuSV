using System;
using System.Data;
using DataAccess;

/// <summary>
/// Tài khoản, đăng nhập, đăng ký, hồ sơ và quản trị người dùng.
/// Thứ tự đối số truyền vào phải trùng thứ tự tham số của stored procedure.
/// </summary>
public class DAO_NGUOIDUNG : BasePage
{
    // ---- Đăng nhập, đăng ký, hồ sơ ----
    public DataSet DangNhap(string tendn, string matkhau)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DANG_NHAP", tendn, matkhau);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // Trả về 1 nếu thành công, 0 nếu tên đăng nhập đã tồn tại
    public int DangKy(string tendn, string matkhau, string hoten, string masv, string lop, string email)
    {
        try
        {
            object kq = SqlDataAccess.ExecuteScalar(Connection, "sp_DANG_KY",
                tendn, matkhau, hoten, masv, lop, email);
            return Convert.ToInt32(kq);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public DataSet ChiTiet(int id)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_CT_NGUOIDUNG", id);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void CapNhatHoSo(int id, string hoten, string masv, string lop, string email)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_CAPNHAT_HOSO",
                id, hoten, masv, lop, email);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // Trả về 1 nếu đổi được, 0 nếu mật khẩu cũ sai
    public int DoiMatKhau(int id, string matkhaucu, string matkhaumoi)
    {
        try
        {
            object kq = SqlDataAccess.ExecuteScalar(Connection, "sp_DOI_MATKHAU", id, matkhaucu, matkhaumoi);
            return Convert.ToInt32(kq);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // ---- Quản trị người dùng và phân quyền ----
    public DataSet DS_VaiTro()
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_VAITRO", null);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public DataSet DS_NguoiDung()
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_NGUOIDUNG", null);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // Trả về 1 nếu thành công, 0 nếu trùng tên đăng nhập
    public int Them(string tendn, string matkhau, string hoten, string masv, string lop, string email, int idvaitro)
    {
        try
        {
            object kq = SqlDataAccess.ExecuteScalar(Connection, "sp_THEM_NGUOIDUNG",
                tendn, matkhau, hoten, masv, lop, email, idvaitro);
            return Convert.ToInt32(kq);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void Sua(int id, string hoten, string masv, string lop, string email, int idvaitro, bool trangthai)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_SUA_NGUOIDUNG",
                id, hoten, masv, lop, email, idvaitro, trangthai);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void DatLaiMatKhau(int id, string matkhau)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_DATLAI_MATKHAU", id, matkhau);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // Trả về 1 nếu đã xóa hẳn, 0 nếu chỉ khóa tài khoản (vì đã có dữ liệu liên quan)
    public int Xoa(int id)
    {
        try
        {
            object kq = SqlDataAccess.ExecuteScalar(Connection, "sp_XOA_NGUOIDUNG", id);
            return Convert.ToInt32(kq);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
