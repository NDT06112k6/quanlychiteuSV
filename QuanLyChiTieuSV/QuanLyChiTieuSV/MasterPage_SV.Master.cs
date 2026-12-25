using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV
{
    public partial class MasterPage_SV : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // Chưa đăng nhập thì quay về trang đăng nhập
            if (Session["ID_NGUOIDUNG"] == null)
            {
                Response.Redirect("~/Dangnhap.aspx");
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["HOTEN"] != null)
            {
                lb_hoten.Text = Session["HOTEN"].ToString();
            }
        }
        protected void lkb_thoat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Dangnhap.aspx");
        }
    }
}