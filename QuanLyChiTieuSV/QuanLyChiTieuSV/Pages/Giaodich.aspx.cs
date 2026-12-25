using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Giaodich : System.Web.UI.Page
    {
        DAO_GIAODICH DAO_GIAODICH = new DAO_GIAODICH();
        DAO_DANHMUC DAO_DANHMUC = new DAO_DANHMUC();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                // Mặc định lọc theo tháng hiện tại
                DateTime dauthang = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime cuoithang = dauthang.AddMonths(1).AddDays(-1);
                txt_tungay.Text = dauthang.ToString("yyyy-MM-dd");
                txt_denngay.Text = cuoithang.ToString("yyyy-MM-dd");
                txt_ngay.Text = DateTime.Now.ToString("yyyy-MM-dd");

                HienthiDanhmucLoc();
                HienthiDanhmucThem();
                HienthiGiaodich();
            }
        }
        protected void HienthiDanhmucLoc()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_DANHMUC.DS_TheoNguoiDung(idnd, "");
                ddl_loc_danhmuc.DataSource = ds;
                ddl_loc_danhmuc.DataTextField = "TEN_DANHMUC";
                ddl_loc_danhmuc.DataValueField = "ID_DANHMUC";
                ddl_loc_danhmuc.DataBind();

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void HienthiDanhmucThem()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            string loai = ddl_them_loai.SelectedValue;
            DataSet ds;
            try
            {
                ds = DAO_DANHMUC.DS_TheoNguoiDung(idnd, loai);
                ddl_them_danhmuc.DataSource = ds;
                ddl_them_danhmuc.DataTextField = "TEN_DANHMUC";
                ddl_them_danhmuc.DataValueField = "ID_DANHMUC";
                ddl_them_danhmuc.DataBind();

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        protected void HienthiGiaodich()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DateTime tungay;
            DateTime denngay;

            // Để trống ô ngày thì lấy mọi ngày
            if (txt_tungay.Text == "")
            {
                tungay = new DateTime(1900, 1, 1);
            }
            else
            {
                tungay = DateTime.Parse(txt_tungay.Text);
            }
            if (txt_denngay.Text == "")
            {
                denngay = new DateTime(9999, 12, 31);
            }
            else
            {
                denngay = DateTime.Parse(txt_denngay.Text);
            }

            int iddm = Convert.ToInt32(ddl_loc_danhmuc.SelectedValue);
            string loai = ddl_loc_loai.SelectedValue;

            DataSet ds;
            try
            {
                ds = DAO_GIAODICH.DS(idnd, tungay, denngay, iddm, loai);
                if (ds.Tables[0].Rows.Count == 0)
                {
                    grv_giaodich.Visible = false;
                    lb_ketqua.Text = "Không có giao dịch nào phù hợp.";
                }
                else
                {
                    grv_giaodich.Visible = true;
                    lb_ketqua.Text = "Tìm thấy " + ds.Tables[0].Rows.Count + " giao dịch.";
                    grv_giaodich.DataSource = ds;
                    grv_giaodich.DataBind();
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


        protected void grv_giaodich_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[2].Text == "Thu")
                {
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Green;
                    e.Row.Cells[3].ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
                    e.Row.Cells[3].ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void grv_giaodich_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int idgd = Convert.ToInt32(grv_giaodich.DataKeys[e.RowIndex].Value.ToString());
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            try
            {
                DAO_GIAODICH.Xoa(idgd, idnd);
                HienthiGiaodich();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void grv_giaodich_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int idgd = Convert.ToInt32(grv_giaodich.DataKeys[e.NewEditIndex].Value.ToString());
            Response.Redirect("Sua_Giaodich.aspx?nIdgiaodich=" + idgd);
        }

        protected void ddl_them_loai_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienthiDanhmucThem();
        }

        protected void btn_loc_Click(object sender, EventArgs e)
        {
            HienthiGiaodich();
        }

        protected void btn_them_Click(object sender, EventArgs e)
        {
            lb_thongbao.Text = "";

            if (ddl_them_danhmuc.Items.Count == 0)
            {
                BaoLoi("Chưa có danh mục nào cho loại này.");
                return;
            }

            decimal sotien;
            bool hople = decimal.TryParse(txt_sotien.Text, out sotien);
            if (hople == false)
            {
                BaoLoi("Số tiền không hợp lệ, hãy nhập số.");
                return;
            }
            if (sotien <= 0)
            {
                BaoLoi("Số tiền phải lớn hơn 0.");
                return;
            }
            if (txt_ngay.Text == "")
            {
                BaoLoi("Vui lòng chọn ngày giao dịch.");
                return;
            }

            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            int iddm = Convert.ToInt32(ddl_them_danhmuc.SelectedValue);
            DateTime ngay = DateTime.Parse(txt_ngay.Text);
            string ghichu = txt_ghichu.Text.Trim();

            try
            {
                int kq = DAO_GIAODICH.Them(idnd, iddm, sotien, ngay, ghichu);
                if (kq == 1)
                {
                    BaoThanhCong("Đã thêm giao dịch.");
                    txt_sotien.Text = "";
                    txt_ghichu.Text = "";
                    HienthiGiaodich();
                }
                else
                {
                    BaoLoi("Không thêm được giao dịch.");
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}