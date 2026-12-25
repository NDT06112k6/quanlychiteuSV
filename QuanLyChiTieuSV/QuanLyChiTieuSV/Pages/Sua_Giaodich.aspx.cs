using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Sua_Giaodich : System.Web.UI.Page
    {
        DAO_GIAODICH DAO_GIAODICH = new DAO_GIAODICH();
        DAO_DANHMUC DAO_DANHMUC = new DAO_DANHMUC();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["nIdgiaodich"] == null)
            {
                Response.Redirect("Giaodich.aspx");
            }
            if (!Page.IsPostBack)
            {
                HienthiChitiet();
            }
        }
        protected void HienthiDanhmuc(string loai)
        {
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_DANHMUC.DS_TheoNguoiDung(idnd, loai);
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

        protected void HienthiChitiet()
        {
            int idgd = Convert.ToInt32(Request.QueryString["nIdgiaodich"].ToString());
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            DataSet ds;
            try
            {
                ds = DAO_GIAODICH.ChiTiet(idgd, idnd);

                // Không tìm thấy (hoặc giao dịch của người khác) thì quay về danh sách
                if (ds.Tables[0].Rows.Count == 0)
                {
                    Response.Redirect("Giaodich.aspx");
                }

                string loai = ds.Tables[0].Rows[0]["LOAI"].ToString();
                ddl_loai.SelectedValue = loai;
                HienthiDanhmuc(loai);
                ddl_danhmuc.SelectedValue = ds.Tables[0].Rows[0]["ID_DANHMUC"].ToString();

                txt_sotien.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["SOTIEN"]).ToString("0");
                txt_ngay.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["NGAYGD"]).ToString("yyyy-MM-dd");
                txt_ghichu.Text = ds.Tables[0].Rows[0]["GHICHU"].ToString();

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void ddl_loai_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienthiDanhmuc(ddl_loai.SelectedValue);
        }

        protected void btn_sua_Click(object sender, EventArgs e)
        {
            if (ddl_danhmuc.Items.Count == 0)
            {
                lb_thongbao.Text = "Chưa có danh mục nào cho loại này.";
                return;
            }

            decimal sotien;
            bool hople = decimal.TryParse(txt_sotien.Text, out sotien);
            if (hople == false)
            {
                lb_thongbao.Text = "Số tiền không hợp lệ, hãy nhập số.";
                return;
            }
            if (sotien <= 0)
            {
                lb_thongbao.Text = "Số tiền phải lớn hơn 0.";
                return;
            }
            if (txt_ngay.Text == "")
            {
                lb_thongbao.Text = "Vui lòng chọn ngày giao dịch.";
                return;
            }

            int idgd = Convert.ToInt32(Request.QueryString["nIdgiaodich"].ToString());
            int idnd = Convert.ToInt32(Session["ID_NGUOIDUNG"].ToString());
            int iddm = Convert.ToInt32(ddl_danhmuc.SelectedValue);
            DateTime ngay = DateTime.Parse(txt_ngay.Text);
            string ghichu = txt_ghichu.Text.Trim();

            try
            {
                DAO_GIAODICH.Sua(idgd, idnd, iddm, sotien, ngay, ghichu);
                Response.Redirect("Giaodich.aspx");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}