using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Order.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Security.Policy;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Order
{
    public partial class Order_List : BasePage
    {
        public class OrderInfo
        {
            public string ORDER_SEQ { get; set; }
            public string SHOP_SEQ { get; set; }
            public string OWNER { get; set; }
            public string END_TIME { get; set; }
            public string ORDER_THEME { get; set; }
            public string ORDER_REASON { get; set; }
            public string ANOTHER_PERSON { get; set; }
            public string ANOTHER_WORD { get; set; }

        }

        public class OrderDetailInfo
        {
            public string ORDER_SEQ { get; set; }
            public string DETAIL_INDEX { get; set; }
            public string WID { get; set; }
            public string ORDER_ITEM { get; set; }
            public string NOTE { get; set; }
            public string ORDER_MOUNT { get; set; }
            public string ORDER_PRICE { get; set; }
            public string ORDER_NAME { get; set; }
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

                string index = Request.QueryString["view"];
                int viewIndex;
                if (int.TryParse(index, out viewIndex))
                {
                    MultiView1.ActiveViewIndex = 1;
                    SetTabClass("2");
                    CreateOrderListView();
                }
                else
                {
                    // 顯示頁籤
                    SetTabClass("1");
                }
                // 創建店家下拉式選單
                CreateShopList();
            }
        }
        #region "頁籤切換"
        private void SetTabClass(string index)
        {
            switch (index)
            {
                case "1":
                    Tab_Buy_Group.CssClass = "Clicked";
                    Tab_Order_List.CssClass = "default";
                    Tab_Order_History.CssClass = "default";
                    break;
                case "2":
                    Tab_Buy_Group.CssClass = "default";
                    Tab_Order_List.CssClass = "Clicked";
                    Tab_Order_History.CssClass = "default";
                    break;
                case "3":
                    Tab_Buy_Group.CssClass = "default";
                    Tab_Order_List.CssClass = "default";
                    Tab_Order_History.CssClass = "Clicked";
                    break;
            }
        }

        protected void Tab_Buy_Group_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 0;
            SetTabClass("1");
        }

        protected void Tab_Order_List_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 1;
            SetTabClass("2");
            CreateOrderListView();
        }

        protected void Tab_Order_History_Click(object sender, EventArgs e)
        {
            MultiView1.ActiveViewIndex = 2;
            SetTabClass("3");
            CreateHistoryView();
        }
        #endregion
        #region "開團"
        // 下拉式店家顯示
        private void CreateShopList()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(" Select shop_seq, shop_name || '(' || shop_branch || ')' as shop_name ").Append(Environment.NewLine);
            sb.Append(" from crm_t_teatime_menu").Append(Environment.NewLine);
            sb.Append(" where active = 'Y' ").Append(Environment.NewLine);

            DataTable dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1);
            DropDownList_Order_Shop.Items.Clear();
            DropDownList_Change_Order_Shop.Items.Clear();
            if (dt.Rows.Count > 0)
            {
                DropDownList_Order_Shop.DataSource = dt;
                DropDownList_Order_Shop.DataBind();
                DropDownList_Change_Order_Shop.DataSource = dt;
                DropDownList_Change_Order_Shop.DataBind();
            }
            else
            {
                DropDownList_Order_Shop.DataSource = new DataTable();
                DropDownList_Order_Shop.DataBind();
                DropDownList_Change_Order_Shop.DataSource = new DataTable();
                DropDownList_Change_Order_Shop.DataBind();
            }
        }
        // 開團按鈕
        protected void Button_Shop_Save_Click(object sender, EventArgs e)
        {
            if (TextBox_Order_Theme.Text == "")
            {
                PopMsg("請輸入訂單名稱", "error");
                return;
            }
            if (TextBox_Order_Time_End.Text == "")
            {
                PopMsg("請設定截止時間", "error");
                return;
            }

            if (Convert.ToDateTime(TextBox_Order_Time_End.Text) < DateTime.Now)
            {
                PopMsg("截止時間不得早於當前時間", "error");
                return;
            }

            OrderInfo info = new OrderInfo
            {
                // 訂單序號
                ORDER_SEQ = DateTime.Now.ToString("yyyyMMddHHmmss"),
                SHOP_SEQ = DropDownList_Order_Shop.SelectedValue,
                OWNER = Session["wid"].ToString(),
                ORDER_THEME = TextBox_Order_Theme.Text,
                ORDER_REASON = TextBox_Order_Reason.Text,
                END_TIME = TextBox_Order_Time_End.Text,
                ANOTHER_PERSON = TextBox_Another_Person.Text,
                ANOTHER_WORD = TextBox_Another_Word.Text
            };
            if (OpenOrder(info, "new"))
            {
                PopMsg("已成功開團! 請至進行中訂單查看<br>提醒您可點擊右上角頭像綁定LinePay收款碼", "success");
                TextBox_Order_Time_End.Text = "";
                TextBox_Order_Theme.Text = "";
                TextBox_Order_Reason.Text = "";
                TextBox_Another_Person.Text = "";
                TextBox_Another_Word.Text = "";
            }
            else
            {
                PopMsg("Sorry! 開團發生問題，晚點再吃吧", "error");
            }

        }
        // 開團 function
        private bool OpenOrder(OrderInfo info, string type)
        {
            StringBuilder sb = new StringBuilder();
            // 新單
            if (type == "new")
            {
                sb.Append(" Insert into crm_t_teatime_order_main ").Append(Environment.NewLine);
                sb.Append(" (ORDER_SEQ, SHOP_SEQ, OWNER, END_TIME, ORDER_THEME, ORDER_REASON,").Append(Environment.NewLine);
                sb.Append("  ANOTHER_PERSON, ANOTHER_WORD ) ").Append(Environment.NewLine);
                sb.Append(" VALUES ").Append(Environment.NewLine);
                sb.Append(" (:ORDER_SEQ, :SHOP_SEQ, :OWNER, :END_TIME, :ORDER_THEME, :ORDER_REASON, ").Append(Environment.NewLine);
                sb.Append(" :ANOTHER_PERSON, :ANOTHER_WORD) ").Append(Environment.NewLine);
            }
            // 修改單
            else
            {
                sb.Append(" Update crm_t_teatime_order_main Set ").Append(Environment.NewLine);
                sb.Append(" SHOP_SEQ = :SHOP_SEQ, ").Append(Environment.NewLine);
                sb.Append(" END_TIME = :END_TIME, ").Append(Environment.NewLine);
                sb.Append(" ORDER_THEME = :ORDER_THEME, ").Append(Environment.NewLine);
                sb.Append(" ORDER_REASON = :ORDER_REASON, ").Append(Environment.NewLine);
                sb.Append(" ANOTHER_PERSON = :ANOTHER_PERSON, ").Append(Environment.NewLine);
                sb.Append(" ANOTHER_WORD = :ANOTHER_WORD ").Append(Environment.NewLine);
                sb.Append(" where ORDER_SEQ = :ORDER_SEQ ").Append(Environment.NewLine);
            }

            var parms = new
            {
                ORDER_SEQ = info.ORDER_SEQ,
                SHOP_SEQ = info.SHOP_SEQ,
                OWNER = info.OWNER,
                END_TIME = Convert.ToDateTime(info.END_TIME),
                ORDER_THEME = info.ORDER_THEME,
                ORDER_REASON = info.ORDER_REASON,
                ANOTHER_PERSON = info.ANOTHER_PERSON,
                ANOTHER_WORD = info.ANOTHER_WORD
            };
            return repo.ExecuteNonQuery(sb.ToString(), oracleConnOQ1, parms);
        }
        #endregion
        #region"進行中訂單"
        // 顯示開團中的訂單
        private void CreateOrderListView()
        {
            DateTime now = DateTime.Now;
            StringBuilder sb = new StringBuilder();
            sb.Append(" Select o.*, m.shop_name as order_shop, m.menu_url, e.user_cname ").Append(Environment.NewLine);
            sb.Append(" from crm_t_teatime_order_main o ").Append(Environment.NewLine);
            sb.Append(" left join crm_t_teatime_menu m on o.shop_seq = m.shop_seq ").Append(Environment.NewLine);
            sb.Append(" left join em.er_t_user_info e on o.owner = e.hs_id ").Append(Environment.NewLine);
            sb.Append(" where o.end_time >= :NowTime ").Append(Environment.NewLine);
            sb.Append(" order by o.end_time desc ").Append(Environment.NewLine);

            var data = new
            {
                NowTime = now
            };

            DataTable dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1, data);

            if (dt.Rows.Count > 0)
            {
                GridView_Order.DataSource = dt;
                GridView_Order.DataBind();
            }
            else
            {
                GridView_Order.DataSource = new DataTable();
                GridView_Order.DataBind();
            }
        }
        // 跟單送出按鈕
        protected void Button_Order_Click(object sender, EventArgs e)
        {
            if (TextBox_Order_Name.Text == "")
            {
                PopMsg("請輸入訂購人姓名", "error");
                return;
            }
            if (TextBox_Order_Item.Text == "")
            {
                PopMsg("請輸入訂購品項及要求", "error");
                return;
            }
            if (TextBox_Order_Price.Text == "")
            {
                PopMsg("請自行輸入價格", "error");
                return;
            }
            else if (!int.TryParse(TextBox_Order_Price.Text, out int price) || price < 0)
            {
                PopMsg("請確認價格輸入為正整數", "error");
                return;
            }

            if (Convert.ToDateTime(HiddenField_Group_EndTime.Value) < DateTime.Now)
            {
                PopMsg("已超過跟團截止時間，若有需求請聯繫團主", "error");
                return;
            }


            OrderDetailInfo info = new OrderDetailInfo
            {
                ORDER_SEQ = HiddenField_Group_SEQ.Value,
                DETAIL_INDEX = DateTime.Now.ToString("yyyyMMddHHmmss"),
                ORDER_ITEM = TextBox_Order_Item.Text,
                ORDER_MOUNT = order_number.Value,
                ORDER_PRICE = TextBox_Order_Price.Text,
                ORDER_NAME = TextBox_Order_Name.Text,
                NOTE = TextBox_Order_Note.Text,
                WID = Session["wid"].ToString()
            };
            if (JoinOrder(info))
            {
                PopMsg("已收到跟單資訊", "success");
                TextBox_Order_Name.Text = "";
                TextBox_Order_Item.Text = "";
                TextBox_Order_Price.Text = "";
                order_number.Value = "";
                TextBox_Order_Note.Text = "";
                HiddenField_Group_SEQ.Value = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "closeModal", "closeModal()", true);
            }
            else
            {
                PopMsg("Sorry! 跟單發生問題，晚點再吃吧", "error");
            }
        }
        // 跟單 function
        private bool JoinOrder(OrderDetailInfo info)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(" Insert into crm_t_teatime_order_detail ").Append(Environment.NewLine);
            sb.Append(" (ORDER_SEQ, DETAIL_INDEX, WID, ORDER_ITEM, NOTE, ORDER_MOUNT, ORDER_PRICE, ORDER_NAME ) ").Append(Environment.NewLine);
            sb.Append(" VALUES ").Append(Environment.NewLine);
            sb.Append(" (:ORDER_SEQ, :DETAIL_INDEX, :WID, :ORDER_ITEM, :NOTE, :ORDER_MOUNT, :ORDER_PRICE, :ORDER_NAME ) ").Append(Environment.NewLine);

            var parms = new
            {
                ORDER_SEQ = info.ORDER_SEQ,
                DETAIL_INDEX = info.DETAIL_INDEX,
                WID = info.WID,
                ORDER_ITEM = info.ORDER_ITEM,
                NOTE = info.NOTE,
                ORDER_MOUNT = info.ORDER_MOUNT,
                ORDER_PRICE = info.ORDER_PRICE,
                ORDER_NAME = info.ORDER_NAME
            };
            return repo.ExecuteNonQuery(sb.ToString(), oracleConnOQ1, parms);
        }
        // 顯示目前的跟單明細
        private void CreateOrderDetailView(string seq)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(" Select * FROM crm_t_teatime_order_detail ").Append(Environment.NewLine);
            sb.Append(" where order_seq = :order_seq ").Append(Environment.NewLine);

            var data = new
            {
                order_seq = seq
            };

            DataTable dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1, data);

            if (dt.Rows.Count > 0)
            {
                GridView_Order_Detail.DataSource = dt;
                GridView_Order_Detail.DataBind();
                int price = 0;
                int mount = 0;
                foreach (DataRow row in dt.Rows)
                {
                    price += Convert.ToInt32(row["ORDER_PRICE"]);
                    mount += Convert.ToInt32(row["ORDER_MOUNT"]);
                }
                Label_Total_Price.Text = $"總共有{mount}份，總價為:{price}元";
            }
            else
            {
                GridView_Order_Detail.DataSource = new DataTable();
                GridView_Order_Detail.DataBind();
                Label_Total_Price.Text = "";
            }
        }
        // 展開訂單詳情
        protected void Button_Open_Order_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string seq = btn.CommandArgument.ToString();
            CreateOrderDetailView(seq);
        }
        // 編輯訂單打開 (只有團主有此功能)
        protected void Button_Edit_Order_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string args = btn.CommandArgument.ToString();
            string owner = args.Split('^')[0];
            string seq = args.Split('^')[1];
            if (owner != Session["wid"].ToString())
            {
                PopMsg("只有開團者有編輯訂單的權限 !", "error");
                return;
            }
            // 打開訂單
            ScriptManager.RegisterStartupScript(this, this.GetType(), "openDetailModal", " $('#Change_Order_Modal').modal('show');", true);
            StringBuilder sb = new StringBuilder();
            sb.Append(" Select * FROM crm_t_teatime_order_main ").Append(Environment.NewLine);
            sb.Append(" where order_seq = :order_seq ").Append(Environment.NewLine);

            var data = new
            {
                order_seq = seq
            };

            DataTable dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1, data);
            HiddenField_Change_SEQ.Value = seq;

            if (dt.Rows.Count > 0)
            {
                TextBox_Change_Order_Theme.Text = dt.Rows[0]["ORDER_THEME"].ToString();
                DropDownList_Change_Order_Shop.SelectedValue = dt.Rows[0]["SHOP_SEQ"].ToString();
                DateTime endTime = Convert.ToDateTime(dt.Rows[0]["END_TIME"]);
                TextBox_Change_Order_Time_End.Text = endTime.ToString("yyyy-MM-ddTHH:mm"); // 還原成 DateTimeLocal可接受的時間格式
                TextBox_Change_Order_Reason.Text = dt.Rows[0]["ORDER_REASON"].ToString();
                TextBox_Change_Another_Person.Text = dt.Rows[0]["ANOTHER_PERSON"].ToString();
                TextBox_Change_Another_Word.Text = dt.Rows[0]["ANOTHER_WORD"].ToString();
            }
        }
        // 團主修改訂單
        protected void Button_Change_Order_Save_Click(object sender, EventArgs e)
        {
            if (TextBox_Change_Order_Theme.Text == "")
            {
                PopMsg("請輸入訂單名稱", "error");
                return;
            }
            if (TextBox_Change_Order_Time_End.Text == "")
            {
                PopMsg("請設定截止時間", "error");
                return;
            }

            if (Convert.ToDateTime(TextBox_Change_Order_Time_End.Text) < DateTime.Now)
            {
                PopMsg("截止時間不得早於當前時間", "error");
                return;
            }

            OrderInfo info = new OrderInfo
            {
                ORDER_SEQ = HiddenField_Change_SEQ.Value,
                SHOP_SEQ = DropDownList_Change_Order_Shop.SelectedValue,
                ORDER_THEME = TextBox_Change_Order_Theme.Text,
                ORDER_REASON = TextBox_Change_Order_Reason.Text,
                END_TIME = TextBox_Change_Order_Time_End.Text,
                ANOTHER_PERSON = TextBox_Change_Another_Person.Text,
                ANOTHER_WORD = TextBox_Change_Another_Word.Text
            };
            if (OpenOrder(info, "change"))
            {
                PopMsg("已修改成功 !", "success");
                HiddenField_Change_SEQ.Value = "";
                TextBox_Change_Order_Time_End.Text = "";
                TextBox_Change_Order_Theme.Text = "";
                TextBox_Change_Order_Reason.Text = "";
                TextBox_Change_Another_Person.Text = "";
                TextBox_Change_Another_Word.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "openDetailModal", " $('#Change_Order_Modal').modal('hide');", true);
                CreateOrderListView();
            }
            else
            {
                PopMsg("Sorry! 修改發生問題，自己克服吧", "error");
            }
        }
        // 訂購人編輯自己的餐點
        protected void Button_Edit_Order_Detail_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string args = btn.CommandArgument.ToString();
            string orderSEQ = args.Split('^')[0];
            string detailSEQ = args.Split('^')[1];
            GridViewRow row = (GridViewRow)btn.NamingContainer;

            TextBox name = (TextBox)row.FindControl("TextBox_Detail_Name");
            TextBox item = (TextBox)row.FindControl("TextBox_Detail_Item");
            TextBox note = (TextBox)row.FindControl("TextBox_Detail_Note");
            TextBox price = (TextBox)row.FindControl("TextBox_Detail_Price");
            TextBox mount = (TextBox)row.FindControl("TextBox_Detail_Mount");
            // 用陣列裝起來
            TextBox[] textBoxes = new TextBox[]
            {
                name, item, note, price, mount
            };

            if (btn.Text == "修改")
            {
                btn.Text = "儲存";
                btn.CssClass = "btn_special02_s";

                foreach (var tb in textBoxes)
                {
                    tb.ReadOnly = false;
                    tb.CssClass = "form-control";
                }
            }
            // 儲存
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(" Update crm_t_teatime_order_detail Set ").Append(Environment.NewLine);
                sb.Append(" ORDER_NAME = :P_NAME, ").Append(Environment.NewLine);
                sb.Append(" ORDER_ITEM = :P_ITEM, ").Append(Environment.NewLine);
                sb.Append(" NOTE = :P_NOTE, ").Append(Environment.NewLine);
                sb.Append(" ORDER_MOUNT = :P_ORDER_MOUNT, ").Append(Environment.NewLine);
                sb.Append(" ORDER_PRICE = :P_ORDER_PRICE ").Append(Environment.NewLine);
                sb.Append(" WHERE DETAIL_INDEX = :P_INDEX ").Append(Environment.NewLine);

                var data = new
                {
                    P_NAME = name.Text,
                    P_ITEM = item.Text,
                    P_NOTE = note.Text,
                    P_ORDER_MOUNT = mount.Text,
                    P_ORDER_PRICE = price.Text,
                    P_INDEX = detailSEQ
                };

                if (repo.ExecuteNonQuery(sb.ToString(), oracleConnOQ1, data))
                {
                    PopMsg("修改成功 !", "success");
                    CreateOrderDetailView(orderSEQ);
                    foreach (var tb in textBoxes)
                    {
                        tb.ReadOnly = true;
                        tb.CssClass = "input_non-editable";
                    }
                    btn.Text = "修改";
                }
                else
                {
                    PopMsg("Sorry! 出現問題了", "error");
                }
            }
        }
        // 訂購人刪除餐點
        protected void Button_Del_Order_Detail_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string args = btn.CommandArgument.ToString();
            string orderSEQ = args.Split('^')[0];
            string detailSEQ = args.Split('^')[1];
            StringBuilder sb = new StringBuilder();
            sb.Append(" delete FROM crm_t_teatime_order_detail ").Append(Environment.NewLine);
            sb.Append(" where detail_index = :seq ").Append(Environment.NewLine);

            var data = new
            {
                seq = detailSEQ
            };

            if (repo.ExecuteNonQuery(sb.ToString(), oracleConnOQ1, data))
            {
                PopMsg("刪除成功 !", "success");
                CreateOrderDetailView(orderSEQ);
            }
            else
            {
                PopMsg("發生錯誤 !", "error");
            }
        }
        // 團主刪除訂單
        protected void Button_Del_Order_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string args = btn.CommandArgument.ToString();
            string owner = args.Split('^')[0];
            string seq = args.Split('^')[1];
            if (owner != Session["wid"].ToString())
            {
                PopMsg("只有開團者有刪除訂單的權限 !", "error");
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(" Delete from crm_t_teatime_order_main ").Append(Environment.NewLine);
            sb.Append(" where order_seq = :order_seq ").Append(Environment.NewLine);

            var data = new
            {
                order_seq = seq
            };

            if (repo.ExecuteNonQuery(sb.ToString(), oracleConnOQ1, data))
            {
                PopMsg("刪除成功 !", "success");
                CreateOrderListView();
            }
            else
            {
                PopMsg("刪除發生失誤 !", "error");
            }


        }
        // 若非團主，隱藏編輯訂單及刪除按鈕
        protected void GridView_Order_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string owner = DataBinder.Eval(e.Row.DataItem, "OWNER").ToString();
                Button del = (Button)e.Row.FindControl("Button_Del_Order");
                Button edit = (Button)e.Row.FindControl("Button_Edit_Order");

                if (owner != Session["wid"].ToString())
                {
                    del.Visible = false;
                    edit.Visible = false;
                }
            }
        }
        // 跟單按鈕
        protected void Button_Join_Order_Click(object sender, EventArgs e)
        {
            // 先檢測有沒有一段話，如果有的話，還要判斷是否已看過，看過->不顯示並且直接打開點餐視窗，沒看過->加入 session
            // 沒有一段話，則直接顯示點窗視窗
            Button btn = (Button)sender;
            int index = Convert.ToInt32(btn.CommandArgument);
            DataKey key = GridView_Order.DataKeys[index];
            string anotherWord = FormatDBNull(key["ANOTHER_WORD"]);
            string seq = FormatDBNull(key["ORDER_SEQ"]);
            //List<string> seenList = Session["seen"] as List<string> ?? new List<string>();


            // 沒有話，則直接打開跟單視窗
            if (anotherWord == string.Empty)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "openModal", "$('#Order_Modal').modal('show');", true);
            }
            else
            {
                //// 有話但看過
                //if (seenList.Contains(seq))
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "openModal", "$('#Order_Modal').modal('show');", true);
                //}
                //else // 有話但沒看過
                //{
                //seenList.Add(seq);
                //Session["seen"] = seenList;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "openMessageModal", "$('#Message_Modal').modal('show');", true);
                string person = FormatDBNull(key["ANOTHER_PERSON"]);
                Label_Person.Text = $"{person}要給大家的一段話";
                Label_Word.Text = anotherWord;
                //}
            }
            // 設定隱藏值
            string src = FormatDBNull(key["MENU_URL"]);
            Img_Menu.ImageUrl = $"~{src}";
            HiddenField_Group_SEQ.Value = seq;
            HiddenField_Group_EndTime.Value = FormatDBNull(key["END_TIME"]);
        }

        // 已閱讀後展開跟單視窗
        protected void Button_Seen_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "openModal", "$('#Order_Modal').modal('show');", true);
        }

        // 預防 DBNULL 
        protected string FormatDBNull(object val)
        {
            if (val == null || val == DBNull.Value)
            {
                return string.Empty;
            }
            else
            {
                return val.ToString();
            }

        }
        #endregion
        #region"歷史訂單"
        private void CreateHistoryView()
        {
            DateTime now = DateTime.Now;
            StringBuilder sb = new StringBuilder();
            sb.Append(" Select o.*, m.shop_name as order_shop, m.menu_url, e.user_cname, q.code_url ").Append(Environment.NewLine);
            sb.Append(" from crm_t_teatime_order_main o ").Append(Environment.NewLine);
            sb.Append(" left join crm_t_teatime_menu m on o.shop_seq = m.shop_seq ").Append(Environment.NewLine);
            sb.Append(" left join em.er_t_user_info e on o.owner = e.hs_id ").Append(Environment.NewLine);
            sb.Append(" left join crm_t_teatime_qrcode q on o.owner = q.wid ").Append(Environment.NewLine);
            sb.Append(" where o.end_time < :NowTime ").Append(Environment.NewLine);
            sb.Append(" order by o.end_time desc ").Append(Environment.NewLine);

            var data = new
            {
                NowTime = now
            };

            DataTable dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1, data);

            if (dt.Rows.Count > 0)
            {
                GridView_History_Order.DataSource = dt;
                GridView_History_Order.DataBind();
            }
            else
            {
                GridView_History_Order.DataSource = new DataTable();
                GridView_History_Order.DataBind();
            }
        }
        // 明細下載
        protected void Button_Download_Detail_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string seq = btn.CommandArgument.ToString();
            StringBuilder sb = new StringBuilder();
            sb.Append(" select d.*,  m.order_theme || '(' || mn.shop_name || ')'  as filename ").Append(Environment.NewLine);
            sb.Append(" from crm_t_teatime_order_detail d ").Append(Environment.NewLine);
            sb.Append(" left join crm_t_teatime_order_main m on d.order_seq = m.order_seq ").Append(Environment.NewLine);
            sb.Append(" left join crm_t_teatime_menu mn on mn.shop_seq = m.shop_seq ").Append(Environment.NewLine);
            sb.Append(" where d.order_seq = :seq ").Append(Environment.NewLine);
            sb.Append(" order by d.detail_index ").Append(Environment.NewLine);

            var data = new
            {
                seq = seq
            };

            DataTable dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1, data);

            string filePath = Server.MapPath("~/Download/Order_Detail.xlsx");
            XLWorkbook wb = new XLWorkbook(filePath);
            IXLWorksheet sheet = wb.Worksheet(1);
            int currentRow = 2; // 明細資料從第 2 列開始

            foreach (DataRow row in dt.Rows)
            {
                sheet.Cell(currentRow, 1).Value = row["ORDER_NAME"].ToString();
                sheet.Cell(currentRow, 2).Value = row["ORDER_ITEM"].ToString();
                sheet.Cell(currentRow, 3).Value = row["NOTE"].ToString();
                sheet.Cell(currentRow, 4).Value = Convert.ToInt32(row["ORDER_MOUNT"]);
                sheet.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right; // 靠右
                sheet.Cell(currentRow, 4).Style.NumberFormat.Format = "#,##0";
                sheet.Cell(currentRow, 5).Value = Convert.ToInt32(row["ORDER_PRICE"]);
                sheet.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right; // 靠右
                sheet.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0";
                currentRow += 1;
            }

            Response.Clear();
            Response.Buffer = true; // 開啟緩衝輸出
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", $"attachment;filename={dt.Rows[0]["FILENAME"]}.xlsx"); // 指定下載的名稱

            using (MemoryStream ms = new MemoryStream())
            {
                wb.SaveAs(ms); // 將工作簿保存到內存
                ms.WriteTo(Response.OutputStream);
                Response.Flush();
                Response.End();
            }
        }
        protected void GridView_History_Order_DataBound(object sender, EventArgs e)
        {
            foreach (GridViewRow row in GridView_History_Order.Rows)
            {
                Button btn = row.FindControl("Button_Download_Detail") as Button;
                if (btn != null)
                {
                    // 下載按鈕註冊 PostBack，不然無法使用 Response.Write
                    ScriptManager.GetCurrent(this).RegisterPostBackControl(btn);
                }
            }
        }

        // 調整收款碼大小
        protected void GridView_History_Order_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Image imgMenu = e.Row.FindControl("Img_code") as Image;
                if (imgMenu != null)
                {
                    imgMenu.Width = 70;
                    imgMenu.Height = 50;
                    // 獲取當前行圖片的路徑
                    string imgUrl = imgMenu.ImageUrl;
                    // 賦予點擊事件
                    e.Row.Cells[2].Attributes.Add("onclick", "CellClick('" + imgUrl + "')");
                }

                string owner = DataBinder.Eval(e.Row.DataItem, "OWNER").ToString();
                Button money = (Button)e.Row.FindControl("Button_Give_Money");
                Button arrival = (Button)e.Row.FindControl("Button_TeaTime_Arrival");
                if (owner != Session["wid"].ToString())
                {
                    money.Visible = false;
                    arrival.Visible = false;
                }

            }
        }
        // 顯示此次跟團成員清單
        protected void Button_Give_Money_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string seq = btn.CommandArgument.ToString();
            StringBuilder sb = new StringBuilder();
            sb.Append(" select m.order_theme, t.order_name, t.wid, t.order_item, t.order_price ,e.nt_id, q.code_url  ").Append(Environment.NewLine);
            sb.Append(" from crm_t_teatime_order_main m ").Append(Environment.NewLine);
            sb.Append(" left join crm_t_teatime_order_detail t on m.order_seq = t.order_seq ").Append(Environment.NewLine);
            sb.Append(" left join em.er_t_user_info e on t.wid = e.hs_id ").Append(Environment.NewLine);
            sb.Append(" left join crm_t_teatime_qrcode q on m.owner = q.wid ").Append(Environment.NewLine);
            sb.Append(" where t.order_seq = :seq ").Append(Environment.NewLine);
            sb.Append(" order by t.detail_index ").Append(Environment.NewLine);

            var data = new
            {
                seq = seq
            };

            DataTable dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1, data);
            dt.Columns.Add("CombinedValue", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                row["CombinedValue"] = $"{row["order_theme"]}|{row["order_item"]}|" +
                    $"{row["order_price"]}|{row["nt_id"]}|{row["code_url"]}";
            }

            CheckBoxList_Mail.DataSource = dt;
            CheckBoxList_Mail.DataTextField = "order_name";
            CheckBoxList_Mail.DataValueField = "CombinedValue"; // 使用拼接欄位
            CheckBoxList_Mail.DataBind();
        }
        // 寄出催繳信件
        protected void Button_Send_Money_Back_Click(object sender, EventArgs e)
        {
            try
            {
                // 遍歷每個選項檢查是否被勾選，並將勾選值加入郵件收件人
                foreach (System.Web.UI.WebControls.ListItem item in CheckBoxList_Mail.Items)
                {
                    if (item.Selected)
                    {
                        string theme = item.Value.Split('|')[0];
                        string itemName = item.Value.Split('|')[1];
                        string price = item.Value.Split('|')[2];
                        string ename = item.Value.Split('|')[3];
                        string qrcode = item.Value.Split('|')[4];

                        if (ename != null)
                        {
                            SendNotifyEmail(theme, itemName, price, ename + "@hannstar.com", qrcode);
                        }
                    }
                }
                PopMsg("催繳信已成功寄出", "success");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "closeEmail", "$('#Send_Email_Modal').modal('hide');", true);
            }
            catch (Exception ex)
            {
                SendErrorEmail("訂餐系統欠款通知發生問題", ex);
                PopMsg("sorry，寄信時發生錯誤", "error");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "closeEmail", "$('#Send_Email_Modal').modal('hide');", true);
            }
        }
        private void SendNotifyEmail(string theme, string itemName, string price, string receiver, string qrcode)
        {
            try
            {
                bool qrcodePhoto = true;
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("zIT_crm@hannstar.com");
                mail.To.Add(receiver);
                mail.Subject = "【HannStar訂餐系統-跟團訂單欠款通知】";
                mail.Priority = MailPriority.High;
                mail.IsBodyHtml = true; // 啟用HTML才能內嵌圖片

                string qrcodePath = Server.MapPath($"~{qrcode}");
                // 如果找不到 qrcode，則寄信時不顯示
                if (!File.Exists(qrcodePath))
                {
                    qrcodePhoto = false;
                }

                mail.Body = $@"<p>您好，</p>
                <p>你跟團的訂單【{theme}】尚未繳納款項給團主</p>
                <p>訂購品項:{itemName}</p>
                <p>欠款金額:{price}</p>
                <p>團主:{Session["cname"]}</p>";

                if (qrcodePhoto)
                {
                    // 建立連結資源
                    var res = new LinkedResource(qrcodePath, new System.Net.Mime.ContentType("image/jpeg"));
                    mail.Body += $"<p> 下方為 LinePay 收款碼</p>" +
                    $"<img src='cid:{res.ContentId}' alt='Payment QR Code' /> ";
                    // 建立AlternativeView
                    var altView = AlternateView.CreateAlternateViewFromString(
                        mail.Body, null, MediaTypeNames.Text.Html);
                    // 將圖檔資源加入 AlternativeView
                    altView.LinkedResources.Add(res);
                    // 將AlternativeView加入MailMessage
                    mail.AlternateViews.Add(altView);
                }

                // 設定SMTP伺服器
                SmtpClient smtpServer = new SmtpClient();
                smtpServer.Host = "hqsmtp01";
                smtpServer.Send(mail);
            }
            catch (Exception ex)
            {
                SendErrorEmail("訂餐系統欠款通知發生問題", ex);
            }
        }
        // 下午茶到貨通知
        protected void Button_TeaTime_Arrival_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string seq = btn.CommandArgument.ToString();
            StringBuilder sb = new StringBuilder();
            sb.Append(" select distinct(e.nt_id) from crm_t_teatime_order_detail t ").Append(Environment.NewLine);
            sb.Append(" left join em.er_t_user_info e on t.wid = e.hs_id ").Append(Environment.NewLine);
            sb.Append(" where t.order_seq = :seq ").Append(Environment.NewLine);
            sb.Append(" and e.nt_id is not null ").Append(Environment.NewLine);

            var data = new
            {
                seq = seq
            };

            DataTable dt = repo.ExecuteQuery(sb.ToString(), oracleConnOQ1, data);
            List<string> receivers = new List<string>();
            foreach (DataRow row in dt.Rows)
            {
                receivers.Add(row["NT_ID"].ToString() + "@hannstar.com");
            }
            if (SendArrivalEmail(receivers))
            {
                PopMsg("到貨通知已成功寄出", "success");
            }
            else
            {
                PopMsg("寄出信件時發生失誤", "error");
            }
        }
        private bool SendArrivalEmail(List<string> receivers)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("youremail@yourdomain.com");
                mail.IsBodyHtml = true;
                foreach (string receiver in receivers)
                {
                    mail.To.Add(receiver);
                }

                mail.Subject = "【Hannstar】訂餐系統通知：下午茶到囉~";
                mail.Body = "吃點心啦~~~~";
                mail.Priority = MailPriority.Normal;

                // 設定SMTP伺服器
                SmtpClient smtpServer = new SmtpClient();
                smtpServer.Host = "hqsmtp01";
                smtpServer.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                SendErrorEmail("訂餐系統下午茶到貨通知發生問題", ex);
                return false;
            }
        }
        #endregion
    }
}