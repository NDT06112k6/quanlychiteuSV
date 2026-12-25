using System;
using System.Data;
using DataAccess;

/// <summary>
/// Danh mục thu/chi. Phía sinh viên dùng danh mục hệ thống + của riêng mình,
/// phía quản trị chỉ quản lý danh mục hệ thống.
/// </summary>
public class DAO_DANHMUC : BasePage
{
    // ---- Phía sinh viên ----
    // loai: "" = tất cả, "CHI" hoặc "THU"
    public DataSet DS_TheoNguoiDung(int idnd, string loai)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_DANHMUC_NGUOIDUNG", idnd, loai);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // idnd = 0 nghĩa là danh mục hệ thống
    public void Them(string ten, string loai, int idnd)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_THEM_DANHMUC", ten, loai, idnd);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public DataSet ChiTiet_NguoiDung(int id, int idnd)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_CT_DANHMUC_NGUOIDUNG", id, idnd);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void Sua(int id, int idnd, string ten, string loai)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_SUA_DANHMUC", id, idnd, ten, loai);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // Trả về 1 nếu xóa được, 0 nếu danh mục đang được sử dụng
    public int Xoa(int id, int idnd)
    {
        try
        {
            object kq = SqlDataAccess.ExecuteScalar(Connection, "sp_XOA_DANHMUC", id, idnd);
            return Convert.ToInt32(kq);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // ---- Phía quản trị (danh mục hệ thống) ----
    public DataSet QT_DS()
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_QT_DS_DANHMUC", null);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public DataSet QT_ChiTiet(int id)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_QT_CT_DANHMUC", id);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void QT_Sua(int id, string ten, string loai)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_QT_SUA_DANHMUC", id, ten, loai);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public int QT_Xoa(int id)
    {
        try
        {
            object kq = SqlDataAccess.ExecuteScalar(Connection, "sp_QT_XOA_DANHMUC", id);
            return Convert.ToInt32(kq);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
