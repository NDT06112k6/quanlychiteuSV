using System;
using System.Configuration;

/// <summary>
/// Lớp cơ sở: giữ chuỗi kết nối lấy từ Web.config.
/// Mọi lớp DAO_xxx đều kế thừa lớp này.
/// </summary>
public class BasePage
{
    public string Connection = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

    public BasePage()
    {
    }
}
