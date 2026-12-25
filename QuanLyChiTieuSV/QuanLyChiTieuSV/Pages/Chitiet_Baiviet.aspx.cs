using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Chitiet_Baiviet : System.Web.UI.Page
    {
        DAO_BAIVIET DAO_BAIVIET = new DAO_BAIVIET();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["nIdBaiviet"] == null)
            {
                Response.Redirect("Meotaichinh.aspx");
            }
            if (!Page.IsPostBack)
            {
                HienthiChitiet();
            }
        }

        protected void HienthiChitiet()
        {
            int idbv = Convert.ToInt32(Request.QueryString["nIdBaiviet"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_BAIVIET.ChiTiet(idbv);

                // Không có bài này thì quay về danh sách
                if (ds.Tables[0].Rows.Count == 0)
                {
                    Response.Redirect("Meotaichinh.aspx");
                }

                // Bài đang bị ẩn thì sinh viên không được xem
                bool hienthi = Convert.ToBoolean(ds.Tables[0].Rows[0]["HIENTHI"]);
                if (hienthi == false)
                {
                    Response.Redirect("Meotaichinh.aspx");
                }

                lb_tieude.Text = ds.Tables[0].Rows[0]["TIEUDE"].ToString();
                lb_meta.Text = "Đăng ngày " + Convert.ToDateTime(ds.Tables[0].Rows[0]["NGAYDANG"]).ToString("dd/MM/yyyy")
                             + " - " + ds.Tables[0].Rows[0]["TACGIA"].ToString();
                lt_noidung.Text = ds.Tables[0].Rows[0]["NOIDUNG"].ToString();
                Page.Title = ds.Tables[0].Rows[0]["TIEUDE"].ToString();

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}