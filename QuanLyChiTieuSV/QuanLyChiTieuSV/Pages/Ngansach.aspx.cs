using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Ngansach : System.Web.UI.Page
    {
        DAO_NGANSACH DAO_NGANSACH = new DAO_NGANSACH();
        DAO_DANHMUC DAO_DANHMUC = new DAO_DANHMUC();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HienthiNam();

                // Mặc định là tháng hiện tại. Có thể nhận tháng/năm từ địa chỉ trang (khi quay về từ trang sửa)
                int thang = DateTime.Now.Month;
                int nam = DateTime.Now.Year;
                if (Request.QueryString["thang"] != null)
                {
                    thang = Convert.ToInt32(Request.QueryString["thang"].ToString());
                }
                if (Request.QueryString["nam"] != null)
                {
                    nam = Convert.ToInt32(Request.QueryString["nam"].ToString());
                }
                ddl_thang.SelectedValue = thang.ToString();
                if (ddl_nam.Items.FindByValue(nam.ToString()) != null)
                {
                    ddl_nam.SelectedValue = nam.ToString();
                }
                else
                {
                    ddl_nam.SelectedValue = DateTime.Now.Year.ToString();
                }

                HienthiDanhmuc();
                HienthiNgansach();
            }
        }

        // Danh sách năm: 2 năm trước đến 1 năm sau năm hiện tại
        protected void HienthiNam()
        {
            int namhientai = DateTime.Now.Year;
            for (int n = namhientai - 2; n <= namhientai + 1; n++)
            {
                ddl_nam.Items.Add(n.ToString());
            }
        }

        // Chỉ cho đặt hạn mức cho danh mục chi tiêu
        protected void HienthiDanhmuc()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_DANHMUC.DS_TheoNguoiDung(idnd, "CHI");
                ddl_danhmuc.DataSource = ds;
                ddl_danhmuc.DataTextField = "TEN_DANHMUC";
                ddl_danhmuc.DataValueField = "ID_DANHMUC";
                ddl_danhmuc.DataBind();

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void HienthiNgansach()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            int thang = Convert.ToInt32(ddl_thang.SelectedValue);
            int nam = Convert.ToInt32(ddl_nam.SelectedValue);
            DataSet ds;
            try
            {
                ds = DAO_NGANSACH.DS(idnd, thang, nam);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    grv_ngansach.Visible = false;
                    lb_ketqua.Text = "Chưa đặt hạn mức nào cho tháng " + thang + "/" + nam + ".";
                }
                else
                {
                    grv_ngansach.Visible = true;
                    lb_ketqua.Text = "";
                    grv_ngansach.DataSource = ds;
                    grv_ngansach.DataBind();
                }

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void BaoLoi(string noidung)
        {
            lb_thongbao.CssClass = "thongbao-loi";
            lb_thongbao.Text = noidung;
        }

        protected void BaoThanhCong(string noidung)
        {
            lb_thongbao.CssClass = "thongbao-ok";
            lb_thongbao.Text = noidung;
        }

        protected void btn_xem_Click(object sender, EventArgs e)
        {
            lb_thongbao.Text = "";
            HienthiNgansach();
        }

        protected void btn_them_Click(object sender, EventArgs e)
        {
            lb_thongbao.Text = "";

            if (ddl_danhmuc.Items.Count == 0)
            {
                BaoLoi("Chưa có danh mục chi tiêu nào.");
                return;
            }

            decimal hanmuc;
            bool hople = decimal.TryParse(txt_hanmuc.Text, out hanmuc);
            if (hople == false)
            {
                BaoLoi("Hạn mức không hợp lệ, hãy nhập số.");
                return;
            }
            if (hanmuc <= 0)
            {
                BaoLoi("Hạn mức phải lớn hơn 0.");
                return;
            }

            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            int iddm = Convert.ToInt32(ddl_danhmuc.SelectedValue);
            int thang = Convert.ToInt32(ddl_thang.SelectedValue);
            int nam = Convert.ToInt32(ddl_nam.SelectedValue);

            try
            {
                int kq = DAO_NGANSACH.Them(idnd, iddm, thang, nam, hanmuc);
                if (kq == 1)
                {
                    BaoThanhCong("Đã thêm hạn mức.");
                    txt_hanmuc.Text = "";
                    HienthiNgansach();
                }
                else
                {
                    BaoLoi("Danh mục này đã có hạn mức trong tháng " + thang + "/" + nam + ".");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void grv_ngansach_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int idns = Convert.ToInt32(grv_ngansach.DataKeys[e.NewEditIndex].Value.ToString());
            Response.Redirect("Sua_Ngansach.aspx?nIdNgansach=" + idns);
        }

        protected void grv_ngansach_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int idns = Convert.ToInt32(grv_ngansach.DataKeys[e.RowIndex].Value.ToString());
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            try
            {
                DAO_NGANSACH.Xoa(idns, idnd);
                HienthiNgansach();
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Vẽ thanh tiến độ: xanh dưới 80%, cam từ 80% đến 100%, đỏ khi vượt hạn mức
        protected void grv_ngansach_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView dong = (DataRowView)e.Row.DataItem;
                decimal phantram = Convert.ToDecimal(dong["PHANTRAM"]);
                Panel pnl_tiendo = (Panel)e.Row.FindControl("pnl_tiendo");

                // Thanh không dài quá 100%
                int chieurong = Convert.ToInt32(phantram);
                if (chieurong > 100)
                {
                    chieurong = 100;
                }
                pnl_tiendo.Width = Unit.Percentage(chieurong);

                if (phantram > 100)
                {
                    pnl_tiendo.BackColor = System.Drawing.Color.Red;
                    e.Row.Cells[3].ForeColor = System.Drawing.Color.Red;
                }
                else if (phantram >= 80)
                {
                    pnl_tiendo.BackColor = System.Drawing.Color.Orange;
                }
                else
                {
                    pnl_tiendo.BackColor = System.Drawing.Color.Green;
                }
            }
        }
    }
}