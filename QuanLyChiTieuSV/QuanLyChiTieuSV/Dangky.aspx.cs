using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV
{
    public partial class Dangky : System.Web.UI.Page
    {
        DAO_NGUOIDUNG DAO_NGUOIDUNG = new DAO_NGUOIDUNG();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BaoLoi(string noidung)
        {
            lb_thongbao.CssClass = "thongbao-loi";
            lb_thongbao.Text = noidung;
        }

        protected void btn_dangky_Click(object sender, EventArgs e)
        {
            string tendn = txt_tendn.Text.Trim();
            string matkhau = txt_matkhau.Text;
            string nhaplai = txt_nhaplai.Text;
            string hoten = txt_hoten.Text.Trim();
            string masv = txt_masv.Text.Trim();
            string lop = txt_lop.Text.Trim();
            string email = txt_email.Text.Trim();

            // Kiểm tra dữ liệu nhập
            if (tendn == "" || matkhau == "" || hoten == "")
            {
                BaoLoi("Vui lòng nhập tên đăng nhập, mật khẩu và họ tên.");
                return;
            }
            if (tendn.Length < 4)
            {
                BaoLoi("Tên đăng nhập phải có ít nhất 4 ký tự.");
                return;
            }
            // Chỉ cho phép chữ cái không dấu, chữ số và dấu gạch dưới
            if (Regex.IsMatch(tendn, "^[a-zA-Z0-9_]+$") == false)
            {
                BaoLoi("Tên đăng nhập chỉ gồm chữ không dấu, chữ số và dấu gạch dưới.");
                return;
            }
            if (matkhau.Length < 6)
            {
                BaoLoi("Mật khẩu phải có ít nhất 6 ký tự.");
                return;
            }
            if (matkhau != nhaplai)
            {
                BaoLoi("Mật khẩu nhập lại không khớp.");
                return;
            }
            if (email != "" && email.Contains("@") == false)
            {
                BaoLoi("Email không hợp lệ.");
                return;
            }

            try
            {
                int kq = DAO_NGUOIDUNG.DangKy(tendn, matkhau, hoten, masv, lop, email);
                if (kq == 1)
                {
                    lb_thongbao.CssClass = "thongbao-ok";
                    lb_thongbao.Text = "Đăng ký thành công. Bạn có thể đăng nhập ngay.";
                    txt_tendn.Text = "";
                    txt_hoten.Text = "";
                    txt_masv.Text = "";
                    txt_lop.Text = "";
                    txt_email.Text = "";
                }
                else
                {
                    BaoLoi("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}