using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QuanLyChiTieuSV.Pages
{
    public partial class Meotaichinh : System.Web.UI.Page
    {
        DAO_BAIVIET DAO_BAIVIET = new DAO_BAIVIET();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HienthiBaiviet();
            }
        }

        protected void HienthiBaiviet()
        {
            DataSet ds;
            try
            {
                ds = DAO_BAIVIET.DS_HienThi();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    dtl_baiviet.Visible = false;
                    lb_ketqua.Text = "Chưa có bài viết nào.";
                }
                else
                {
                    dtl_baiviet.Visible = true;
                    lb_ketqua.Text = "";
                    dtl_baiviet.DataSource = ds;
                    dtl_baiviet.DataBind();
                }

                ds.Tables.Clear();
                ds.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        // Bài nào có ảnh thì hiện ảnh, không có thì ẩn khung ảnh
        protected void dtl_baiviet_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                DataRowView dong = (DataRowView)e.Item.DataItem;
                Image img_baiviet = (Image)e.Item.FindControl("img_baiviet");
                string hinhanh = dong["HINHANH"].ToString();

                if (hinhanh == "")
                {
                    img_baiviet.Visible = false;
                }
                else
                {
                    img_baiviet.ImageUrl = "~/AnhBaiviet/" + hinhanh;
                }
            }
        }
    }
}