using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Admin
{
    public partial class MasterPage_QTri : System.Web.UI.MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // Chưa đăng nhập thì về trang đăng nhập
            if (Session["ID_NGUOIDUNG"] == null)
            {
                Response.Redirect("~/Dangnhap.aspx");
            }

            string vaitro = Session["VAITRO"].ToString();

            // Sinh viên không được vào khu quản trị
            if (vaitro == "Sinh viên")
            {
                Response.Redirect("~/Pages/Trangchu.aspx");
            }

            // Quản lý không được vào các trang của Admin (người dùng, giao dịch)
            string trang = System.IO.Path.GetFileName(Request.Path).ToLower();
            if (vaitro == "Quản lý")
            {
                if (trang.Contains("nguoidung") || trang.Contains("giaodich"))
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            lb_hoten.Text = Session["HOTEN"].ToString();
            lb_vaitro.Text = Session["VAITRO"].ToString();

            // Chỉ Admin mới thấy hai mục menu dành riêng cho Admin
            if (Session["VAITRO"].ToString() == "Admin")
            {
                pnl_menu_admin.Visible = true;
            }
            else
            {
                pnl_menu_admin.Visible = false;
            }
        }
        protected void lkb_thoat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Dangnhap.aspx");
        }
    }
}