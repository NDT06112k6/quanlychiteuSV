using System;
using System.Data;
using DataAccess;

/// <summary>
/// Bài viết "Mẹo tài chính". Nội dung là HTML do FreeTextBox tạo ra.
/// </summary>
public class DAO_BAIVIET : BasePage
{
    // ---- Phía khách ----
    public DataSet MoiNhat(int top)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_BAIVIET_MOINHAT", top);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public DataSet DS_HienThi()
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_BAIVIET_HIENTHI", null);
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
            return SqlDataAccess.ExecuteDataset(Connection, "sp_CT_BAIVIET", id);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // ---- Phía quản trị ----
    public DataSet QT_DS()
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_QT_DS_BAIVIET", null);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void Them(string tieude, string tomtat, string noidung, string hinhanh, int idtacgia, bool hienthi)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_THEM_BAIVIET",
                tieude, tomtat, noidung, hinhanh, idtacgia, hienthi);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void Sua(int id, string tieude, string tomtat, string noidung, string hinhanh, bool hienthi)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_SUA_BAIVIET",
                id, tieude, tomtat, noidung, hinhanh, hienthi);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void Xoa(int id)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_XOA_BAIVIET", id);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
