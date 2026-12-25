using System;
using System.Data;
using DataAccess;

/// <summary>
/// Số liệu cho Trang chủ (tổng quan) và trang Báo cáo thống kê.
/// </summary>
public class DAO_THONGKE : BasePage
{
    // 1 dòng: TONGTHU, TONGCHI, SODU
    public DataSet TongQuanThang(int idnd, int thang, int nam)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_TONGQUAN_THANG", idnd, thang, nam);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // Các dòng: TEN_DANHMUC, TONGTIEN, PHANTRAM
    public DataSet ChiTheoDanhMuc(int idnd, int thang, int nam)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_CHI_THEO_DANHMUC", idnd, thang, nam);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // 12 dòng: THANG, TONGTHU, TONGCHI
    public DataSet ThuChiTheoThang(int idnd, int nam)
    {
        try
        {
            return SqlDataAccess.ExecuteDataset(Connection, "sp_THUCHI_THEO_THANG", idnd, nam);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
