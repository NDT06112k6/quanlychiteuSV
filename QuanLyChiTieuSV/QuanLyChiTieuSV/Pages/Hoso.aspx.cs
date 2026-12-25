using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Hoso : System.Web.UI.Page
    {
        DAO_NGUOIDUNG DAO_NGUOIDUNG = new DAO_NGUOIDUNG();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HienthiHoso();

                // Sau khi lưu thông tin, trang được tải lại và hiện thông báo thành công
                if (Request.QueryString["kq"] == "capnhat")
                {
                    lb_thongbao_hoso.CssClass = "thongbao-ok";
                    lb_thongbao_hoso.Text = "Đã cập nhật thông tin.";
                }
            }
        }

        protected void HienthiHoso()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_NGUOIDUNG.ChiTiet(idnd);
                lb_tendn.Text = ds.Tables[0].Rows[0]["TENDN"].ToString();
                lb_vaitro.Text = ds.Tables[0].Rows[0]["TEN_VAITRO"].ToString();
                txt_hoten.Text = ds.Tables[0].Rows[0]["HOTEN"].ToString();
                txt_masv.Text = ds.Tables[0].Rows[0]["MASV"].ToString();
                txt_lop.Text = ds.Tables[0].Rows[0]["LOP"].ToString();
                txt_email.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void BaoLoiHoso(string noidung)
        {
            lb_thongbao_hoso.CssClass = "thongbao-loi";
            lb_thongbao_hoso.Text = noidung;
        }

        protected void BaoLoiMatkhau(string noidung)
        {
            lb_thongbao_matkhau.CssClass = "thongbao-loi";
            lb_thongbao_matkhau.Text = noidung;
        }

        protected void btn_luu_Click(object sender, EventArgs e)
        {
            string hoten = txt_hoten.Text.Trim();
            string masv = txt_masv.Text.Trim();
            string lop = txt_lop.Text.Trim();
            string email = txt_email.Text.Trim();

            if (hoten == "")
            {
                BaoLoiHoso("Họ và tên không được để trống.");
                return;
            }
            if (email != "" && email.Contains("@") == false)
            {
                BaoLoiHoso("Email không hợp lệ.");
                return;
            }

            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            try
            {
                DAO_NGUOIDUNG.CapNhatHoSo(idnd, hoten, masv, lop, email);

                // Cập nhật tên hiển thị trên đầu trang rồi tải lại trang
                Session["HOTEN"] = hoten;
                Response.Redirect("Hoso.aspx?kq=capnhat");
            }
            catch (Exception )
            {
                throw;
            }
        }

        protected void btn_doimk_Click(object sender, EventArgs e)
        {
            string matkhaucu = txt_matkhaucu.Text;
            string matkhaumoi = txt_matkhaumoi.Text;
            string nhaplai = txt_nhaplai.Text;

            if (matkhaucu == "" || matkhaumoi == "" || nhaplai == "")
            {
                BaoLoiMatkhau("Vui lòng nhập đầy đủ các ô mật khẩu.");
                return;
            }
            if (matkhaumoi.Length < 6)
            {
                BaoLoiMatkhau("Mật khẩu mới phải có ít nhất 6 ký tự.");
                return;
            }
            if (matkhaumoi != nhaplai)
            {
                BaoLoiMatkhau("Mật khẩu mới nhập lại không khớp.");
                return;
            }
            if (matkhaumoi == matkhaucu)
            {
                BaoLoiMatkhau("Mật khẩu mới phải khác mật khẩu hiện tại.");
                return;
            }

            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            try
            {
                int kq = DAO_NGUOIDUNG.DoiMatKhau(idnd, matkhaucu, matkhaumoi);
                if (kq == 1)
                {
                    lb_thongbao_matkhau.CssClass = "thongbao-ok";
                    lb_thongbao_matkhau.Text = "Đã đổi mật khẩu thành công.";
                    txt_matkhaucu.Text = "";
                    txt_matkhaumoi.Text = "";
                    txt_nhaplai.Text = "";
                }
                else
                {
                    BaoLoiMatkhau("Mật khẩu hiện tại không đúng.");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}