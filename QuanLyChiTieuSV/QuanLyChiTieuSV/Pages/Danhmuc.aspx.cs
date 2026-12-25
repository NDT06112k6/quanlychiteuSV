using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Danhmuc : System.Web.UI.Page
    {
        DAO_DANHMUC DAO_DANHMUC = new DAO_DANHMUC();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HienthiDanhmuc();
            }
        }
        protected void HienthiDanhmuc()
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_DANHMUC.DS_TheoNguoiDung(idnd, "");
                grv_danhmuc.DataSource = ds;
                grv_danhmuc.DataBind();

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

        protected void btn_them_Click(object sender, EventArgs e)
        {
            string ten = txt_ten.Text.Trim();
            string loai = ddl_loai.SelectedValue;
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());

            if (ten == "")
            {
                BaoLoi("Vui lòng nhập tên danh mục.");
                return;
            }

            try
            {
                DAO_DANHMUC.Them(ten, loai, idnd);
                BaoThanhCong("Đã thêm danh mục.");
                txt_ten.Text = "";
                HienthiDanhmuc();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void grv_danhmuc_RowEditing(object sender, GridViewEditEventArgs e)
        {
            int iddm = Convert.ToInt32(grv_danhmuc.DataKeys[e.NewEditIndex].Value.ToString());
            Response.Redirect("Sua_Danhmuc.aspx?nIdDanhmuc=" + iddm);
        }

        protected void grv_danhmuc_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView dong = (DataRowView)e.Row.DataItem;
                int suaduoc = Convert.ToInt32(dong["SUA_DUOC"]);

                if (suaduoc == 0)
                {
                    ImageButton ibtn_sua = (ImageButton)e.Row.FindControl("ibtn_sua");
                    ImageButton ibtn_xoa = (ImageButton)e.Row.FindControl("ibtn_xoa");
                    ibtn_sua.Visible = false;
                    ibtn_xoa.Visible = false;
                }
            }
        }

        protected void grv_danhmuc_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int iddm = Convert.ToInt32(grv_danhmuc.DataKeys[e.RowIndex].Value.ToString());
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            try
            {
                int kq = DAO_DANHMUC.Xoa(iddm, idnd);
                if (kq == 1)
                {
                    BaoThanhCong("Đã xóa danh mục.");
                }
                else
                {
                    BaoLoi("Không xóa được: danh mục đang được dùng trong giao dịch hoặc ngân sách.");
                }
                HienthiDanhmuc();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}