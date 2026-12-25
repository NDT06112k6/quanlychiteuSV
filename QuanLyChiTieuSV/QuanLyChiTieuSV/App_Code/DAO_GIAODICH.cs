using System;
using System.Data;
using DataAccess;

/// <summary>
/// Giao dịch thu/chi. Hàm Them dùng chung cho sinh viên và quản trị.
/// </summary>
public class DAO_GIAODICH : BasePage
{
    // iddm = 0: tất cả danh mục. loai = "": tất cả loại.
    // Muốn lấy mọi ngày: truyền new DateTime(1900,1,1) và new DateTime(9999,12,31)
    public DataSet DS(int idnd, DateTime tungay, DateTime denngay, int iddm, string loai)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_GIAODICH", idnd, tungay, denngay, iddm, loai);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // Trả về 1 nếu thêm được, 0 nếu danh mục không hợp lệ với người dùng này
    public int Them(int idnd, int iddm, decimal sotien, DateTime ngay, string ghichu)
    {
        try
        {
            object kq = SqlDataAccess.ExecuteScalar(Connection, "sp_THEM_GIAODICH", idnd, iddm, sotien, ngay, ghichu);
            return Convert.ToInt32(kq);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public DataSet ChiTiet(int id, int idnd)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_CT_GIAODICH", id, idnd);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void Sua(int id, int idnd, int iddm, decimal sotien, DateTime ngay, string ghichu)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_SUA_GIAODICH", id, idnd, iddm, sotien, ngay, ghichu);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void Xoa(int id, int idnd)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_XOA_GIAODICH", id, idnd);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public DataSet GanDay(int idnd, int top)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_GIAODICH_GANDAY", idnd, top);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // ---- Phía quản trị ----
    // idnd = 0, thang = 0, nam = 0: không lọc theo tiêu chí đó
    public DataSet QT_DS(int idnd, int thang, int nam)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_QT_DS_GIAODICH", idnd, thang, nam);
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
            return SqlDataAccess.ExecuteDataset(Connection, "sp_QT_CT_GIAODICH", id);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void QT_Sua(int id, int iddm, decimal sotien, DateTime ngay, string ghichu)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_QT_SUA_GIAODICH", id, iddm, sotien, ngay, ghichu);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void QT_Xoa(int id)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_QT_XOA_GIAODICH", id);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
