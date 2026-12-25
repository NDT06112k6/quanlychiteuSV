using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Baocao : System.Web.UI.Page
    {
        DAO_THONGKE DAO_THONGKE = new DAO_THONGKE();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HienthiThangNam();
                HienthiBaocao();
            }
        }

        // Đổ danh sách tháng (1-12) và năm (2 năm trước đến 1 năm sau)
        protected void HienthiThangNam()
        {
            for (int t = 1; t <= 12; t++)
            {
                ddl_thang.Items.Add(new ListItem("Tháng " + t, t.ToString()));
            }

            int namhientai = DateTime.Now.Year;
            for (int n = namhientai - 2; n <= namhientai + 1; n++)
            {
                ddl_nam.Items.Add(n.ToString());
            }

            ddl_thang.SelectedValue = DateTime.Now.Month.ToString();
            ddl_nam.SelectedValue = namhientai.ToString();
        }

        protected void HienthiBaocao()
        {
            HienthiTongquan();
            HienthiChitheoDanhmuc();
            HienthiThuchiTheoThang();
        }

        protected void HienthiTongquan()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            int thang = Convert.ToInt32(ddl_thang.SelectedValue);
            int nam = Convert.ToInt32(ddl_nam.SelectedValue);
            DataSet ds;
            try
            {
                ds = DAO_THONGKE.TongQuanThang(idnd, thang, nam);
                decimal tongthu = Convert.ToDecimal(ds.Tables[0].Rows[0]["TONGTHU"]);
                decimal tongchi = Convert.ToDecimal(ds.Tables[0].Rows[0]["TONGCHI"]);
                decimal sodu = Convert.ToDecimal(ds.Tables[0].Rows[0]["SODU"]);

                lb_tongthu.Text = tongthu.ToString("N0") + " đ";
                lb_tongchi.Text = tongchi.ToString("N0") + " đ";
                lb_sodu.Text = sodu.ToString("N0") + " đ";

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void HienthiChitheoDanhmuc()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            int thang = Convert.ToInt32(ddl_thang.SelectedValue);
            int nam = Convert.ToInt32(ddl_nam.SelectedValue);
            DataSet ds;
            try
            {
                ds = DAO_THONGKE.ChiTheoDanhMuc(idnd, thang, nam);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    dtl_chitheodm.Visible = false;
                    lb_khongchitieu.Text = "Tháng " + thang + "/" + nam + " chưa có khoản chi nào.";
                }
                else
                {
                    dtl_chitheodm.Visible = true;
                    lb_khongchitieu.Text = "";
                    dtl_chitheodm.DataSource = ds;
                    dtl_chitheodm.DataBind();
                }

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void HienthiThuchiTheoThang()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            int nam = Convert.ToInt32(ddl_nam.SelectedValue);
            DataSet ds;
            try
            {
                ds = DAO_THONGKE.ThuChiTheoThang(idnd, nam);

                // Bước 1: tìm số tiền lớn nhất để làm mốc 100% chiều dài thanh,
                // đồng thời cộng dồn tổng thu, tổng chi cả năm
                decimal lonnhat = 0;
                decimal tongthunam = 0;
                decimal tongchinam = 0;
                foreach (DataRow dong in ds.Tables[0].Rows)
                {
                    decimal thu = Convert.ToDecimal(dong["TONGTHU"]);
                    decimal chi = Convert.ToDecimal(dong["TONGCHI"]);
                    tongthunam = tongthunam + thu;
                    tongchinam = tongchinam + chi;
                    if (thu > lonnhat)
                    {
                        lonnhat = thu;
                    }
                    if (chi > lonnhat)
                    {
                        lonnhat = chi;
                    }
                }

                // Bước 2: thêm 2 cột tỷ lệ (0 - 100) để vẽ thanh
                ds.Tables[0].Columns.Add("TYLE_THU", typeof(int));
                ds.Tables[0].Columns.Add("TYLE_CHI", typeof(int));
                foreach (DataRow dong in ds.Tables[0].Rows)
                {
                    if (lonnhat == 0)
                    {
                        dong["TYLE_THU"] = 0;
                        dong["TYLE_CHI"] = 0;
                    }
                    else
                    {
                        decimal thu = Convert.ToDecimal(dong["TONGTHU"]);
                        decimal chi = Convert.ToDecimal(dong["TONGCHI"]);
                        dong["TYLE_THU"] = Convert.ToInt32(thu * 100 / lonnhat);
                        dong["TYLE_CHI"] = Convert.ToInt32(chi * 100 / lonnhat);
                    }
                }

                lb_thunam.Text = tongthunam.ToString("N0") + " đ";
                lb_chinam.Text = tongchinam.ToString("N0") + " đ";

                dtl_thuchithang.DataSource = ds;
                dtl_thuchithang.DataBind();

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void btn_xem_Click(object sender, EventArgs e)
        {
            HienthiBaocao();
        }
    }
}