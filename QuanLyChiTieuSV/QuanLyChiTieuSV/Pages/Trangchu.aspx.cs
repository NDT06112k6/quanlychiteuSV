using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV
{
    public partial class Trangchu : System.Web.UI.Page
    {
        DAO_THONGKE DAO_THONGKE = new DAO_THONGKE();
        DAO_NGANSACH DAO_NGANSACH = new DAO_NGANSACH();
        DAO_GIAODICH DAO_GIAODICH = new DAO_GIAODICH();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HienthiTongquan();
                HienthiCanhbao();
                HienthiChitheoDanhmuc();
                HienthiGiaodichGanday();
            }
        }

        protected void HienthiTongquan()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            int thang = DateTime.Now.Month;
            int nam = DateTime.Now.Year;
            DataSet ds;
            try
            {
                ds = DAO_THONGKE.TongQuanThang(idnd, thang, nam);
                decimal tongthu = Convert.ToDecimal(ds.Tables[0].Rows[0]["TONGTHU"]);
                decimal tongchi = Convert.ToDecimal(ds.Tables[0].Rows[0]["TONGCHI"]);
                decimal sodu = Convert.ToDecimal(ds.Tables[0].Rows[0]["SODU"]);

                lb_thangnam.Text = thang + "/" + nam;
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

        protected void HienthiCanhbao()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            int thang = DateTime.Now.Month;
            int nam = DateTime.Now.Year;
            DataSet ds;
            try
            {
                ds = DAO_NGANSACH.CanhBao(idnd, thang, nam);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    lb_khongcanhbao.Text = "Chưa có danh mục nào gần hoặc vượt hạn mức.";
                }
                else
                {
                    lb_khongcanhbao.Text = "";
                    dtl_canhbao.DataSource = ds;
                    dtl_canhbao.DataBind();
                }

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
            int thang = DateTime.Now.Month;
            int nam = DateTime.Now.Year;
            DataSet ds;
            try
            {
                ds = DAO_THONGKE.ChiTheoDanhMuc(idnd, thang, nam);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    lb_khongchitieu.Text = "Tháng này chưa có khoản chi nào.";
                }
                else
                {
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
        protected void HienthiGiaodichGanday()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_GIAODICH.GanDay(idnd, 5);
                grv_ganday.DataSource = ds;
                grv_ganday.DataBind();

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void dtl_canhbao_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView dong = (DataRowView)e.Item.DataItem;
                Panel pnl = (Panel)e.Item.FindControl("pnl_canhbao");

                if (dong["MUC_CANHBAO"].ToString() == "Vượt hạn mức")
                {
                    pnl.CssClass = "canhbao-vuot";
                }
                else
                {
                    pnl.CssClass = "canhbao";
                }
            }
        }
    }
}