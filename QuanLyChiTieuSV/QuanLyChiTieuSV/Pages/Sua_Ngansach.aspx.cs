using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Sua_Ngansach : System.Web.UI.Page
    {
        DAO_NGANSACH DAO_NGANSACH = new DAO_NGANSACH();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["nIdNgansach"] == null)
            {
                Response.Redirect("Ngansach.aspx");
            }
            if (!Page.IsPostBack)
            {
                HienthiChitiet();
            }
        }
        protected void HienthiChitiet()
        {
            int idns = Convert.ToInt32(Request.QueryString["nIdNgansach"].ToString());
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_NGANSACH.ChiTiet(idns, idnd);

                // Không tìm thấy (hoặc của người khác) thì quay về danh sách
                if (ds.Tables[0].Rows.Count == 0)
                {
                    Response.Redirect("Ngansach.aspx");
                }

                lb_danhmuc.Text = ds.Tables[0].Rows[0]["TEN_DANHMUC"].ToString();
                lb_thoigian.Text = "Tháng " + ds.Tables[0].Rows[0]["THANG"].ToString() + "/" + ds.Tables[0].Rows[0]["NAM"].ToString();
                txt_hanmuc.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["HANMUC"]).ToString("0");

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void btn_sua_Click(object sender, EventArgs e)
        {
            decimal hanmuc;
            bool hople = decimal.TryParse(txt_hanmuc.Text, out hanmuc);
            if (hople == false)
            {
                lb_thongbao.Text = "Hạn mức không hợp lệ, hãy nhập số.";
                return;
            }
            if (hanmuc <= 0)
            {
                lb_thongbao.Text = "Hạn mức phải lớn hơn 0.";
                return;
            }

            int idns = Convert.ToInt32(Request.QueryString["nIdNgansach"].ToString());
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                DAO_NGANSACH.Sua(idns, idnd, hanmuc);

                // Lấy tháng, năm để quay về đúng tháng đang làm việc
                ds = DAO_NGANSACH.ChiTiet(idns, idnd);
                string thang = ds.Tables[0].Rows[0]["THANG"].ToString();
                string nam = ds.Tables[0].Rows[0]["NAM"].ToString();

                ds.Tables.Clear();
                ds.Clear();

                Response.Redirect("Ngansach.aspx?thang=" + thang + "&nam=" + nam);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}