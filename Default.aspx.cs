using Newtonsoft.Json;
using Order.API;
using Order.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Order
{
    public partial class _Default : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 取得身分
                string eName = User.Identity.Name.Replace("your_domain", "").Replace("\\", "");
                StringBuilder sb = new StringBuilder();
                sb.Append(" select * from em.er_t_user_info ").Append(Environment.NewLine);
                sb.Append(" where nt_id = :NT_ID ").Append(Environment.NewLine);

                var parms = new
                {
                    NT_ID = eName
                };
                var dt = repo.ExecuteQuery(sb.ToString(), oracleConnOP1, parms);

                if (dt.Rows.Count > 0)
                {
                    Session["cname"] = dt.Rows[0]["USER_CNAME"];
                    Session["wid"] = dt.Rows[0]["HS_ID"];
                    CreateOrderListView();
                }

                if (Session["cname"].ToString() == "")
                {
                    PopMsg("Sorry! 你似乎無法登入", "error");
                    return;
                }
            }
        }
        // 前往跟單
        protected void Button_Join_Order_Click(object sender, EventArgs e)
        {
            Response.Redirect("Order_List.aspx?view=1");
        }
        private void CreateOrderListView()
        {
            DateTime now = DateTime.Now;
            StringBuilder sb = new StringBuilder();
            sb.Append(" Select o.*, m.shop_name as order_shop, m.menu_url, e.user_cname ").Append(Environment.NewLine);
            sb.Append(" from crm_t_teatime_order_main o ").Append(Environment.NewLine);
            sb.Append(" left join crm_t_teatime_menu m on o.shop_seq = m.shop_seq ").Append(Environment.NewLine);
            sb.Append(" left join em.er_t_user_info e on o.owner = e.hs_id ").Append(Environment.NewLine);
            sb.Append(" where o.end_time > :NowTime ").Append(Environment.NewLine);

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
    }
}