using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV
{
    public partial class Dangnhap : System.Web.UI.Page
    {
        DAO_NGUOIDUNG DAO_NGUOIDUNG = new DAO_NGUOIDUNG();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_dangnhap_Click(object sender, EventArgs e)
        {
            string tendn = txt_tendn.Text.Trim();
            string matkhau = txt_matkhau.Text;

            // Kiểm tra người dùng đã nhập đủ chưa
            if (tendn == "" || matkhau == "")
            {
                lb_thongbao.Text = "Vui lòng nhập tên đăng nhập và mật khẩu";
                return;
            }

            DataSet ds;
            ds = DAO_NGUOIDUNG.DangNhap(tendn, matkhau);

            if (ds.Tables[0].Rows.Count == 0)
            {
                lb_thongbao.Text = "Sai tên đăng nhập hoặc mật khẩu";
            }
            else
            {
                // Lưu thông tin người dùng vào Session
                Session["ID_NGUOIDUNG"] = Convert.ToInt32(ds.Tables[0].Rows[0]["ID_NGUOIDUNG"]);
                Session["TENDN"] = ds.Tables[0].Rows[0]["TENDN"].ToString();
                Session["HOTEN"] = ds.Tables[0].Rows[0]["HOTEN"].ToString();
                Session["VAITRO"] = ds.Tables[0].Rows[0]["TEN_VAITRO"].ToString();

                // Sinh viên vào trang chủ, quản trị vào trang quản trị
                if (Session["VAITRO"].ToString() == "Sinh viên")
                {
                    Response.Redirect("Pages/Trangchu.aspx");
                }
                else
                {
                    Response.Redirect("Admin/Default.aspx");
                }
            }
        }
    }
}