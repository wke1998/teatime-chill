using Oracle.ManagedDataAccess.Client;
using Order.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Order
{
    public partial class Menu : BasePage
    {
        public class ShopInfo
        {
            public string SEQ { get; set; }
            public string ShopName { get; set; }
            public string ShopTel { get; set; }
            public string ShopBranch { get; set; }
            public string ShopRule { get; set; }
            public string MenuFilePath { get; set; }
            public string ShopType { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                if (Session["cname"] == null || Session["cname"].ToString() == "")
                {
                    Response.Redirect("Default.aspx");
                    return;
                }
                CreateMenuView();
            }
        }
        // 創建菜單表
        private void CreateMenuView()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Select M.*, SUBSTR(MENU_URL,11) AS FILE_NAME, T.SCORE ").Append(Environment.NewLine);
            sb.Append("From CRM_T_TEATIME_MENU M ").Append(Environment.NewLine);
            sb.Append("LEFT JOIN ").Append(Environment.NewLine);
            sb.Append(" (SELECT SHOP_SEQ, ROUND(AVG(SCORE),2) AS SCORE ").Append(Environment.NewLine);
            sb.Append(" FROM CRM_T_TEATIME_SCORE GROUP BY SHOP_SEQ) T ON M.SHOP_SEQ = T.SHOP_SEQ ").Append(Environment.NewLine);
            sb.Append("WHERE M.ACTIVE = 'Y' ").Append(Environment.NewLine);
            DataTable dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1);

            if (dt.Rows.Count > 0)
            {
                GridView_Menu.DataSource = dt;
                GridView_Menu.DataBind();
                Session["menuView"] = dt;
            }
            else
            {
                GridView_Menu.DataSource = new DataTable();
                GridView_Menu.DataBind();
            }

        }
        // 新增店家
        protected void Button_Shop_Save_Click(object sender, EventArgs e)
        {
            if (TextBox_Shop_Name.Text == "")
            {
                PopMsg("請輸入店家名稱！", "error");
                return;
            }


            if (TextBox_Shop_Tel.Text == "")
            {
                PopMsg("請輸入店家電話！", "error");
                return;
            }

            if (DropDownList_Choose_Type.SelectedValue == "")
            {
                PopMsg("請選擇店家類型！", "error");
                return;
            }

            if (FileUpload_Menu.HasFile)
            {
                try
                {
                    // 檢查檔案格式
                    string[] validExtensions = { ".jpg", ".jpeg", ".png" };
                    string fileExtension = System.IO.Path.GetExtension(FileUpload_Menu.FileName).ToLower();
                    if (!validExtensions.Contains(fileExtension))
                    {
                        PopMsg("檔案格式錯誤！", "error");
                        return;
                    }

                    // 檢查檔案大小 (4MB)
                    int maxSize = 4 * 1024 * 1024; // 4MB in bytes
                    if (FileUpload_Menu.PostedFile.ContentLength > maxSize)
                    {
                        PopMsg("檔案大小不得超過 4MB！", "error");
                        return;
                    }

                    // 開始存放檔案
                    string filePath = Server.MapPath("~/ShopMenu/");
                    if (!Directory.Exists(filePath))
                    {
                        Directory.CreateDirectory(filePath);
                    }

                    // 建立新檔名避免覆蓋
                    string fileNameOnly = Path.GetFileNameWithoutExtension(FileUpload_Menu.FileName);
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string newFileName = $"{fileNameOnly}_{timestamp}{fileExtension}";
                    // 相對路徑儲存
                    string relativePath = "/ShopMenu/" + newFileName;
                    string fullSavePath = Path.Combine(filePath, newFileName);
                    // 儲存檔案
                    FileUpload_Menu.SaveAs(fullSavePath);

                    var shopInfo = new ShopInfo
                    {
                        ShopName = TextBox_Shop_Name.Text.Trim(),
                        ShopTel = TextBox_Shop_Tel.Text,
                        ShopBranch = TextBox_Shop_Branch.Text,
                        ShopRule = TextBox_Shop_Rule.Text,
                        ShopType = DropDownList_Choose_Type.SelectedValue,
                        MenuFilePath = relativePath // 存進資料庫要使用相對路徑
                    };

                    // 存進資料庫
                    if (CreateNewShop(shopInfo))
                    {
                        TextBox_Shop_Name.Text = "";
                        TextBox_Shop_Tel.Text = "";
                        TextBox_Shop_Branch.Text = "";
                        TextBox_Shop_Rule.Text = "";
                        TextBox_FileName.Text = "";
                        DropDownList_Choose_Type.SelectedValue = "";
                        PopMsg("上傳新店家成功！感謝您的貢獻", "success");
                        CreateMenuView();
                    }
                    else
                    {
                        PopMsg("上傳失敗！請等待管理員處理", "error");
                    }
                }
                catch (Exception ex)
                {
                    SendErrorEmail("CRM系統錯誤", ex);
                    PopMsg("上傳失敗！請等待管理員處理", "error");
                }
            }
            else
            {
                PopMsg("請先選擇檔案再按儲存 !", "error");
            }
        }
        // 新增店家
        public bool CreateNewShop(ShopInfo info)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(" Insert into crm_t_teatime_menu ").Append(Environment.NewLine);
            sb.Append(" (SHOP_SEQ, SHOP_NAME, SHOP_TEL, SHOP_BRANCH, SHOP_RULE, ").Append(Environment.NewLine);
            sb.Append(" MENU_URL, UPDATE_TIME, ACTIVE, SHOP_TYPE ) ").Append(Environment.NewLine);
            sb.Append(" VALUES ").Append(Environment.NewLine);
            sb.Append(" (CRM_TEATIME_SEQ.NEXTVAL, :SHOP_NAME, :SHOP_TEL, :SHOP_BRANCH, :SHOP_RULE, ").Append(Environment.NewLine);
            sb.Append(" :MENU_URL, SYSDATE, 'Y', :SHOP_TYPE ) ").Append(Environment.NewLine);

            var parms = new
            {
                SHOP_NAME = info.ShopName,
                SHOP_TEL = info.ShopTel,
                SHOP_BRANCH = info.ShopBranch,
                SHOP_RULE = info.ShopRule,
                SHOP_TYPE = info.ShopType,
                MENU_URL = info.MenuFilePath
            };
            return repo.ExecuteNonQuery(sb.ToString(), oracleConnOQ1, parms);

        }
        // 賦予菜單點擊放大功能
        protected void GridView_Menu_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Image imgMenu = e.Row.FindControl("Img_Menu") as Image;
                if (imgMenu != null)
                {
                    imgMenu.Width = 70;
                    imgMenu.Height = 50;
                    // 獲取當前行圖片的路徑
                    string imgUrl = imgMenu.ImageUrl;
                    // 賦予點擊事件
                    e.Row.Cells[6].Attributes.Add("onclick", "CellClick('" + imgUrl + "')");
                }
            }

        }
        // 搭配 DATATABLE 使用
        protected void GridView_Menu_PreRender(object sender, EventArgs e)
        {
            // 預防 <thead> 元素不見造成 jquery datatable 錯誤，在 prerender 事件中再次補上
            if (GridView_Menu.HeaderRow != null)
            {
                GridView_Menu.UseAccessibleHeader = true;
                GridView_Menu.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            // 隱藏檔案名稱及店家類型
            GridView_Menu.Columns[8].Visible = false;
            GridView_Menu.Columns[9].Visible = false;

        }
        // 店家修改或下架
        protected void GridView_Menu_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditShop")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = GridView_Menu.Rows[index];
                // 先顯示原始資料出來
                LinkButton shopName = (LinkButton)row.Cells[1].FindControl("btn_Shop_Name");
                if (shopName != null)
                {
                    TextBox_Change_Shop_Name.Text = shopName.Text;
                }
                TextBox_Change_Shop_Tel.Text = row.Cells[2].Text;
                TextBox_Change_Shop_Branch.Text = row.Cells[3].Text;
                TextBox_Change_Shop_Rule.Text = row.Cells[4].Text;
                TextBox_Change_FileName.Text = row.Cells[8].Text;
                DropDownList_Choose_Change_Type.SelectedValue = row.Cells[9].Text;
                HiddenField_Row_Index.Value = GridView_Menu.DataKeys[index].Value.ToString();
            }

            if (e.CommandName == "Close")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                string seq = GridView_Menu.DataKeys[index].Value.ToString();
                var shopInfo = new ShopInfo
                {
                    SEQ = seq
                };
                if (UpdateShopInfo(shopInfo, "Close"))
                {
                    PopMsg("店家已下架完成", "success");
                    CreateMenuView();
                }
                else
                {
                    PopMsg("Sorry! 下架時發生問題", "error");
                }

            }

        }
        // 更新店家
        public bool UpdateShopInfo(ShopInfo info, string action, string menu = null)
        {
            StringBuilder sb = new StringBuilder();
            // 店家下架
            if (action == "Close")
            {
                sb.Append(" Update crm_t_teatime_menu Set ").Append(Environment.NewLine);
                sb.Append(" Active = 'N' ,").Append(Environment.NewLine);
                sb.Append(" UPDATE_TIME = SYSDATE ").Append(Environment.NewLine);
                sb.Append(" WHERE SHOP_SEQ = :SEQ ").Append(Environment.NewLine);
            }
            else
            {
                sb.Append(" Update crm_t_teatime_menu Set ").Append(Environment.NewLine);
                sb.Append(" SHOP_NAME = :SHOP_NAME, ").Append(Environment.NewLine);
                sb.Append(" SHOP_TEL = :SHOP_TEL, ").Append(Environment.NewLine);
                sb.Append(" SHOP_BRANCH = :SHOP_BRANCH, ").Append(Environment.NewLine);
                sb.Append(" SHOP_RULE = :SHOP_RULE, ").Append(Environment.NewLine);
                if (menu != null)
                {
                    sb.Append(" MENU_URL = :MENU_URL, ").Append(Environment.NewLine);
                }
                sb.Append(" SHOP_TYPE = :SHOP_TYPE, ").Append(Environment.NewLine);
                sb.Append(" UPDATE_TIME = SYSDATE ").Append(Environment.NewLine);
                sb.Append(" WHERE SHOP_SEQ = :SEQ ").Append(Environment.NewLine);
            }
            var parms = new
            {
                SEQ = info.SEQ,
                SHOP_NAME = info.ShopName,
                SHOP_TEL = info.ShopTel,
                SHOP_BRANCH = info.ShopBranch,
                SHOP_RULE = info.ShopRule,
                SHOP_TYPE = info.ShopType,
                MENU_URL = info.MenuFilePath
            };
            return repo.ExecuteNonQuery(sb.ToString(), oracleConnOQ1, parms);

        }
        // 修改視窗的儲存
        protected void Button_Change_Shop_Save_Click(object sender, EventArgs e)
        {
            if (TextBox_Change_Shop_Name.Text == "")
            {
                PopMsg("請輸入店家名稱！", "error");
                return;
            }


            if (TextBox_Change_Shop_Tel.Text == "")
            {
                PopMsg("請輸入店家電話！", "error");
                return;
            }

            if (DropDownList_Choose_Change_Type.SelectedValue == "")
            {
                PopMsg("請選擇店家類型！", "error");
                return;
            }
            string status = null;
            var shopInfo = new ShopInfo()
            {
                SEQ = HiddenField_Row_Index.Value,
                ShopName = TextBox_Change_Shop_Name.Text.Trim(),
                ShopTel = TextBox_Change_Shop_Tel.Text,
                ShopBranch = TextBox_Change_Shop_Branch.Text,
                ShopRule = TextBox_Change_Shop_Rule.Text,
                ShopType = DropDownList_Choose_Change_Type.SelectedValue
            };
            // 修改店家並更新菜單
            if (FileUpload_Change_Menu.HasFile)
            {
                // 代表有菜單
                status = "yes";
                try
                {
                    // 檢查檔案格式
                    string[] validExtensions = { ".jpg", ".jpeg", ".png" };
                    string fileExtension = System.IO.Path.GetExtension(FileUpload_Change_Menu.FileName).ToLower();
                    if (!validExtensions.Contains(fileExtension))
                    {
                        PopMsg("檔案格式錯誤！", "error");
                        return;
                    }

                    // 檢查檔案大小 (4MB)
                    int maxSize = 4 * 1024 * 1024; // 4MB in bytes
                    if (FileUpload_Change_Menu.PostedFile.ContentLength > maxSize)
                    {
                        PopMsg("檔案大小不得超過 4MB！", "error");
                        return;
                    }

                    // 開始存放檔案
                    string filePath = Server.MapPath("~/ShopMenu/");
                    if (!Directory.Exists(filePath))
                    {
                        Directory.CreateDirectory(filePath);
                    }

                    // 建立新檔名避免覆蓋
                    string fileNameOnly = Path.GetFileNameWithoutExtension(FileUpload_Change_Menu.FileName);
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string newFileName = $"{fileNameOnly}_{timestamp}{fileExtension}";
                    // 相對路徑儲存
                    string relativePath = "/ShopMenu/" + newFileName;
                    string fullSavePath = Path.Combine(filePath, newFileName);
                    // 儲存檔案
                    FileUpload_Change_Menu.SaveAs(fullSavePath);
                    shopInfo.MenuFilePath = relativePath; // 存進資料庫要使用相對路徑
                }
                catch (Exception ex)
                {
                    SendErrorEmail("CRM系統錯誤", ex);
                    PopMsg("修改失敗！請等待管理員處理", "error");
                }
            }

            if (UpdateShopInfo(shopInfo, "Change", status))
            {
                TextBox_Change_Shop_Name.Text = "";
                TextBox_Change_Shop_Tel.Text = "";
                TextBox_Change_Shop_Branch.Text = "";
                TextBox_Change_Shop_Rule.Text = "";
                TextBox_Change_FileName.Text = "";
                DropDownList_Choose_Change_Type.SelectedValue = "";
                HiddenField_Row_Index.Value = "";
                PopMsg("修改店家成功！感謝您的貢獻", "success");
                CreateMenuView();
            }
            else
            {
                PopMsg("修改失敗！請等待管理員處理", "error");
            }
        }
        // 選擇只看茶飲或點心
        protected void RadioButton_Type_CheckedChanged(object sender, EventArgs e)
        {
            DataTable dt = Session["menuView"] as DataTable;
            if (dt == null)
            {
                return;
            }
            DataView view = dt.DefaultView;
            string filter = "";

            RadioButton rb = (RadioButton)sender;

            if (rb.ID == "RadioButton_Tea")
            {
                filter = "SHOP_TYPE = 'DRINK'";
            }

            if (rb.ID == "RadioButton_Food")
            {
                filter = "SHOP_TYPE = 'FOOD'";
            }

            view.RowFilter = filter;

            GridView_Menu.DataSource = view;
            GridView_Menu.DataBind();
        }
        // 隨機抽選店家
        protected void Button_Random_Get_Click(object sender, EventArgs e)
        {
            DataTable dt = Session["menuView"] as DataTable;
            if (dt == null)
            {
                Label_Get_Random_Shop.Text = "抱歉，抽選功能發生失誤";
                return;
            }
            DataView dv = dt.DefaultView;
            string filter;

            if (RadioButton_Random_Tea.Checked)
            {
                filter = "SHOP_TYPE = 'DRINK'";
            }
            else
            {
                filter = "SHOP_TYPE = 'FOOD'";
            }
            dv.RowFilter = filter;

            Random random = new Random();
            int randomIndex = random.Next(0, dv.Count); // 從 0 到 count-1 間隨機抽選一個數字，對應索引值
            DataRowView row = dv[randomIndex];
            Label_Get_Random_Shop.Text = $"您此次抽中的店家為：{row["SHOP_NAME"]}";
        }
        // 店家評分
        protected void Button_Save_Score_Click(object sender, EventArgs e)
        {
            if (score_number.Value == "")
            {
                PopMsg("請輸入評分", "error");
                return;
            }

            if (Convert.ToInt32(score_number.Value) > 5 || Convert.ToInt32(score_number.Value) < 1)
            {
                PopMsg("評分只能在1到5之間", "error");
                return;
            }

            if (HiddenField_Shop_Seq.Value == "")
            {
                PopMsg("Sorry，新增評論時發生問題", "error");
                return;
            }
            // 如果已有同人評論則更新，沒有則插入
            StringBuilder sb = new StringBuilder();
            sb.Append(" Merge into crm_t_teatime_score sc ").Append(Environment.NewLine);
            sb.Append(" Using ( select :SHOP_SEQ as seq , :WID as wid from dual) src").Append(Environment.NewLine);
            sb.Append(" On (sc.shop_seq = src.seq and sc.wid = src.wid) ").Append(Environment.NewLine);
            sb.Append(" when matched then ").Append(Environment.NewLine);
            sb.Append(" update set  ").Append(Environment.NewLine);
            sb.Append(" sc.score = :SCORE , sc.shop_comment = :SHOP_COMMENT, sc.update_date = sysdate ").Append(Environment.NewLine);
            sb.Append(" when not matched then ").Append(Environment.NewLine);
            sb.Append(" INSERT (SHOP_SEQ, SCORE, SHOP_COMMENT, WID) ").Append(Environment.NewLine);
            sb.Append(" VALUES ").Append(Environment.NewLine);
            sb.Append(" (:SHOP_SEQ, :SCORE, :SHOP_COMMENT, :WID) ").Append(Environment.NewLine);

            var parms = new
            {
                SHOP_SEQ = HiddenField_Shop_Seq.Value,
                SCORE = Convert.ToInt32(score_number.Value),
                SHOP_COMMENT = TextBox_Shop_Comment.Text,
                WID = Session["wid"]
            };
            if (repo.ExecuteNonQuery(sb.ToString(), oracleConnOQ1, parms))
            {
                PopMsg("新增評論成功", "success");
                score_number.Value = "";
                TextBox_Shop_Comment.Text = "";
                HiddenField_Shop_Seq.Value = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "closeScoreModal", " $('#Shop_Score_Modal').modal('hide');", true);
                CreateMenuView();
            }
            else
            {
                PopMsg("Sorry，新增評論時發生問題", "error");
            }
        }
        protected void Button_SHOP_COMMENT_Click(object sender, EventArgs e)
        {
            // 打開視窗
            ScriptManager.RegisterStartupScript(this, this.GetType(), "openScoreModal", " $('#Shop_Score_Modal').modal('show');", true);
            Button btn = (Button)sender;
            string seq = btn.CommandArgument.ToString();
            HiddenField_Shop_Seq.Value = seq;
        }
        // 查看評論視窗
        protected void LinkButton_Comment_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "openCommentModal", "$('#Shop_Comment_Modal').modal('show');", true);
            LinkButton btn = (LinkButton)sender;
            string seq = btn.CommandArgument.ToString();

            StringBuilder sb = new StringBuilder();
            sb.Append(" Select s.* , e.user_cname ").Append(Environment.NewLine);
            sb.Append(" from crm_t_teatime_score s ").Append(Environment.NewLine);
            sb.Append(" left join em.er_t_user_info e on s.wid = e.hs_id ").Append(Environment.NewLine);
            sb.Append(" where s.shop_seq = :SEQ ").Append(Environment.NewLine);
            sb.Append(" order by s.update_date desc ").Append(Environment.NewLine);

            var parms = new
            {
                SEQ = seq
            };
            var dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1, parms);
            Repeater_Comment.DataSource = dt;
            Repeater_Comment.DataBind();
        }
    }
}