using System;
using System.Data;
using DataAccess;

/// <summary>
/// Ngân sách (hạn mức chi theo danh mục, theo tháng) và cảnh báo vượt hạn mức.
/// </summary>
public class DAO_NGANSACH : BasePage
{
    public DataSet DS(int idnd, int thang, int nam)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_DS_NGANSACH", idnd, thang, nam);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // Chỉ các danh mục đã dùng từ 80% hạn mức
    public DataSet CanhBao(int idnd, int thang, int nam)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_CANHBAO_NGANSACH", idnd, thang, nam);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // Trả về 1 nếu thêm được, 0 nếu đã có hạn mức cho danh mục này trong tháng
    public int Them(int idnd, int iddm, int thang, int nam, decimal hanmuc)
    {
        try
        {
            object kq = SqlDataAccess.ExecuteScalar(Connection, "sp_THEM_NGANSACH", idnd, iddm, thang, nam, hanmuc);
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
            return SqlDataAccess.ExecuteDataset(Connection, "sp_CT_NGANSACH", id, idnd);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public void Sua(int id, int idnd, decimal hanmuc)
    {
        try
        {
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_SUA_NGANSACH", id, idnd, hanmuc);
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
            SqlDataAccess.ExecuteNonQuery(Connection, "sp_XOA_NGANSACH", id, idnd);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
