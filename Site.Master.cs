
using Dapper;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Order
{
    public partial class SiteMaster : MasterPage
    {
        protected readonly string oracleConnOQ1 = ConfigurationManager.AppSettings["DB_Development"].ToString();

        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["cname"] == null || Session["cname"].ToString() == "")
            {
                Session["cname"] = "";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label_Person.Text = Session["cname"].ToString();
                person.Attributes.Add("onclick", "$('#QR-code').modal('show')");
            }
        }

        protected void Button_QRCODE_Save_Click(object sender, EventArgs e)
        {
            // 修改店家並更新菜單
            if (FileUpload_Qrcode.HasFile)
            {
                try
                {
                    // 檢查檔案格式
                    string[] validExtensions = { ".jpg", ".jpeg", ".png" };
                    string fileExtension = System.IO.Path.GetExtension(FileUpload_Qrcode.FileName).ToLower();
                    if (!validExtensions.Contains(fileExtension))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "errorMessage", "alert('檔案格式錯誤！')", true);
                        return;
                    }

                    // 檢查檔案大小 (4MB)
                    int maxSize = 4 * 1024 * 1024; // 4MB in bytes
                    if (FileUpload_Qrcode.PostedFile.ContentLength > maxSize)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "errorMessage", "alert('檔案大小不得超過 4MB！')", true);
                        return;
                    }

                    // 開始存放檔案
                    string filePath = Server.MapPath("~/LinePayQRCode/");
                    if (!Directory.Exists(filePath))
                    {
                        Directory.CreateDirectory(filePath);
                    }

                    // 建立新檔名避免覆蓋
                    string fileNameOnly = Path.GetFileNameWithoutExtension(FileUpload_Qrcode.FileName);
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string newFileName = $"{fileNameOnly}_{timestamp}{fileExtension}";
                    // 相對路徑儲存
                    string relativePath = "/LinePayQRCode/" + newFileName;
                    string fullSavePath = Path.Combine(filePath, newFileName);
                    // 儲存檔案
                    FileUpload_Qrcode.SaveAs(fullSavePath);

                    // 先刪除原本的付款 QR-code
                    StringBuilder sb = new StringBuilder();
                    sb.Append(" delete from crm_t_teatime_qrcode  ").Append(Environment.NewLine);
                    sb.Append(" where wid = :wid ").Append(Environment.NewLine);
                    var newParm = new
                    {
                        wid = Session["wid"]
                    };

                    if (!ExecuteNonQuery(sb.ToString(), oracleConnOQ1, newParm))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "errorMessage", "alert('收款碼上傳失敗！')", true);
                        return;
                    }
                    // 開始上傳新 QR-code
                    sb.Clear();
                    sb.Append(" Insert into crm_t_teatime_qrcode  ").Append(Environment.NewLine);
                    sb.Append(" (WID, CODE_URL) ").Append(Environment.NewLine);
                    sb.Append(" VALUES ").Append(Environment.NewLine);
                    sb.Append(" (:WID, :CODE_URL) ").Append(Environment.NewLine);

                    var parms = new
                    {
                        WID = Session["wid"],
                        CODE_URL = relativePath,
                    };

                    if (ExecuteNonQuery(sb.ToString(), oracleConnOQ1, parms))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "errorMessage", "alert('收款碼上傳成功！')", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "errorMessage", "alert('上傳發生問題！')", true);
                    }
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "errorMessage", "alert('上傳發生問題！')", true);
                }
            }
        }

        private bool ExecuteNonQuery(string sql, string connStr, object objParms = null)
        {
            try
            {
                using (var conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        int affectedRows = conn.Execute(sql, objParms, tran);
                        tran.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}