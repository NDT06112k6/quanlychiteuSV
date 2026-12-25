using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Sua_Danhmuc : System.Web.UI.Page
    {
        DAO_DANHMUC DAO_DANHMUC = new DAO_DANHMUC();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["nIdDanhmuc"] == null)
            {
                Response.Redirect("Danhmuc.aspx");
            }
            if (!Page.IsPostBack)
            {
                HienthiChitiet();
            }
        }
        protected void HienthiChitiet()
        {
            int iddm = Convert.ToInt32(Request.QueryString["nIdDanhmuc"].ToString());
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_DANHMUC.ChiTiet_NguoiDung(iddm, idnd);

                // Không tìm thấy (danh mục hệ thống hoặc của người khác) thì quay về danh sách
                if (ds.Tables[0].Rows.Count == 0)
                {
                    Response.Redirect("Danhmuc.aspx");
                }

                txt_ten.Text = ds.Tables[0].Rows[0]["TEN_DANHMUC"].ToString();
                if (ds.Tables[0].Rows[0]["LOAI"].ToString() == "THU")
                {
                    lb_loai.Text = "Thu nhập";
                }
                else
                {
                    lb_loai.Text = "Chi tiêu";
                }

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void btn_sua_Click(object sender, EventArgs e)
        {
            string ten = txt_ten.Text.Trim();
            if (ten == "")
            {
                lb_thongbao.Text = "Vui lòng nhập tên danh mục.";
                return;
            }

            int iddm = Convert.ToInt32(Request.QueryString["nIdDanhmuc"].ToString());
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                // Lấy lại loại cũ trong database để giữ nguyên
                ds = DAO_DANHMUC.ChiTiet_NguoiDung(iddm, idnd);
                string loai = ds.Tables[0].Rows[0]["LOAI"].ToString();

                ds.Tables.Clear();
                ds.Clear();

                DAO_DANHMUC.Sua(iddm, idnd, ten, loai);
                Response.Redirect("Danhmuc.aspx");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}