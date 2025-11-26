<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Order_List.aspx.cs" Inherits="Order.Order_List" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        /* 參加表單*/
        .form_join {
            position: absolute;
            left: 5%;
            width: 100%;
            top: 15%;
            max-width: 550px;
        }

        /*菜單*/
        .menu_right {
            position: absolute;
            right: 5%;
            max-width: 850px;
            overflow-x: auto;
        }

        /*總價格文字*/
        .total_number {
            position: absolute;
            right: 30px;
            bottom: 10px;
            font-weight: bold;
        }

        /*圖片放大*/
        #Show_img_Max {
            position: absolute;
            top: 1px;
            display: none;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.5);
        }

            #Show_img_Max > div {
                text-align: center;
                margin-top: 100px;
            }

        /*郵件通知選項間距*/
        input[type=checkbox] {
            margin-right: 5px;
        }

        /*開門動畫*/
        .content {
            width: 320px;
            height: 240px;
            margin: 40px auto 0;
            perspective: 500px;
            position: relative;
            display: flex;
        }

        .leftDoor, .rightDoor {
            width: 50%;
            height: 100%;
            background-color: rgba(157,94,31,1);
            transition: 1.2s;
            z-index: 2;
            display: flex;
            justify-content: center;
            align-items: center;
            border: 1px solid #cde;
        }

        .leftDoor {
            transform-origin: left;
        }

        .rightDoor {
            transform-origin: right;
        }

        .content:hover .leftDoor {
            transform: rotateY(-130deg);
        }

        .content:hover .rightDoor {
            transform: rotateY(130deg);
        }

        .middle {
            position: absolute;
            z-index: 1;
            width: 100%;
            height: 100%;
            background-color: rgba(255,223,150);
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 10px;
        }

        .box-footer {
            padding: 20px 0px;
            text-align: center;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div style="padding: 10px 50px 0px 50px;">
                <%--跟團的單號--%>
                <asp:HiddenField ID="HiddenField_Group_SEQ" runat="server" />
                <%--跟團截止時間--%>
                <asp:HiddenField ID="HiddenField_Group_EndTime" runat="server" />
                <%--修改訂單的單號--%>
                <asp:HiddenField ID="HiddenField_Change_SEQ" runat="server" />

                <div class="row" style="margin-top: 2%;">
                    <div class="tabs_bar">
                        <asp:Button ID="Tab_Buy_Group" runat="server" Text="我要開團" OnClick="Tab_Buy_Group_Click" />
                        <asp:Button ID="Tab_Order_List" runat="server" Text="進行中訂單" OnClick="Tab_Order_List_Click" />
                        <asp:Button ID="Tab_Order_History" runat="server" Text="歷史訂單" OnClick="Tab_Order_History_Click" />
                    </div>
                </div>
                <div style="margin-top: 1%;">
                    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
                        <asp:View ID="View_Buy_Group" runat="server">
                            <div class="tab_table_border" style="width: 60%; margin-top: 30px;">
                                <div class="pop_modal">
                                    <asp:Label ID="Label_Order_Theme" runat="server" Text="訂單名稱" CssClass="required-star"></asp:Label>
                                    <asp:TextBox ID="TextBox_Order_Theme" runat="server" PlaceHolder="輸入訂單名稱" CssClass="form-control"></asp:TextBox>
                                    <asp:Label ID="Label_Order_Shop" runat="server" Text="店家選擇" CssClass="required-star"></asp:Label>
                                    <asp:DropDownList ID="DropDownList_Order_Shop" runat="server" CssClass="form-control"
                                        DataTextField="SHOP_NAME" DataValueField="shop_seq">
                                    </asp:DropDownList>
                                    <asp:Label ID="Label_Order_Time_End" runat="server" Text="截止時間" CssClass="required-star"></asp:Label>
                                    <asp:TextBox ID="TextBox_Order_Time_End" runat="server" TextMode="DateTimeLocal" CssClass="form-control"></asp:TextBox>
                                    <asp:Label ID="Label_Order_Reason" runat="server" Text="開團說明(150字內)"></asp:Label>
                                    <asp:TextBox ID="TextBox_Order_Reason" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control"></asp:TextBox>
                                    <asp:Label ID="Label_Another_Word" runat="server" Text="帶一段話(非必填，150字內)"></asp:Label>
                                    <asp:TextBox ID="TextBox_Another_Person" runat="server" CssClass="form-control" PlaceHolder="填入是誰的話"></asp:TextBox>
                                    <asp:TextBox ID="TextBox_Another_Word" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" PlaceHolder="填入要帶的話"></asp:TextBox>
                                    <div class="modal-footer">
                                        <asp:Button ID="Button_Shop_Save" runat="server" CssClass="btn_special02_s" Text="開團" OnClick="Button_Shop_Save_Click" />
                                    </div>
                                </div>
                            </div>
                        </asp:View>
                        <asp:View ID="View_Order_List" runat="server">
                            <asp:GridView ID="GridView_Order" runat="server" AutoGenerateColumns="False"
                                DataKeyNames="ORDER_SEQ, MENU_URL, END_TIME, ANOTHER_PERSON, ANOTHER_WORD"
                                OnRowDataBound="GridView_Order_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="修改">
                                        <ItemTemplate>
                                            <asp:Button ID="Button_Del_Order" runat="server" Text="刪除" CssClass="btn_danger_s"
                                                OnClientClick="return confirm('確定要刪除嗎?')" OnClick="Button_Del_Order_Click"
                                                CommandArgument='<%# Eval("OWNER") + "^" + Eval("ORDER_SEQ") %>' />
                                            <asp:Button ID="Button_Edit_Order" runat="server" Text="編輯訂單" CssClass="btn_special01_s"
                                                OnClick="Button_Edit_Order_Click" CommandArgument='<%# Eval("OWNER") + "^" + Eval("ORDER_SEQ") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="查看詳情">
                                        <ItemTemplate>
                                            <asp:Button ID="Button_Open_Order" runat="server" Text="展開" CssClass="btn_special01_s"
                                                OnClientClick="$('#Detail_Order_Modal').modal('show');" OnClick="Button_Open_Order_Click"
                                                CommandArgument='<%# Eval("ORDER_SEQ")%>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="跟單">
                                        <ItemTemplate>
                                            <asp:Button ID="Button_Join_Order" runat="server" Text="參加" CssClass="btn_special02_s"
                                                OnClick="Button_Join_Order_Click" CommandArgument='<%# Container.DataItemIndex%>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ORDER_THEME" HeaderText="開團主題" />
                                    <asp:BoundField DataField="ORDER_SHOP" HeaderText="店家" />
                                    <asp:BoundField DataField="USER_CNAME" HeaderText="團主" />
                                    <asp:BoundField DataField="ORDER_REASON" HeaderText="說明" />
                                    <asp:BoundField DataField="END_TIME" HeaderText="截止時間" />
                                </Columns>
                                <EmptyDataTemplate>
                                    尚無進行中訂單，要不你自行開團?
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </asp:View>
                        <asp:View ID="View_Order_History" runat="server">
                            <asp:GridView ID="GridView_History_Order" runat="server" AutoGenerateColumns="False" DataKeyNames="ORDER_SEQ"
                                OnDataBound="GridView_History_Order_DataBound" OnRowDataBound="GridView_History_Order_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="明細">
                                        <ItemTemplate>
                                            <asp:Button ID="Button_Download_Detail" runat="server" Text="下載"
                                                CssClass="btn_special01_s" OnClick="Button_Download_Detail_Click"
                                                CommandArgument='<%#  Eval("ORDER_SEQ") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="通知">
                                        <ItemTemplate>
                                            <asp:Button ID="Button_TeaTime_Arrival" runat="server" Text="到貨"
                                                CssClass="btn_secondary01_s" OnClick="Button_TeaTime_Arrival_Click"
                                                CommandArgument='<%#  Eval("ORDER_SEQ") %>' />
                                            <asp:Button ID="Button_Give_Money" runat="server" Text="催款"
                                                CssClass="btn_danger_s" OnClick="Button_Give_Money_Click"
                                                OnClientClick="$('#Send_Email_Modal').modal('show');"
                                                CommandArgument='<%#  Eval("ORDER_SEQ") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="收款碼">
                                        <ItemTemplate>
                                            <asp:Image ID="Img_code" runat="server" ImageUrl='<%# ResolveUrl("~"+Eval("CODE_URL").ToString()) %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ORDER_THEME" HeaderText="開團主題" />
                                    <asp:BoundField DataField="ORDER_SHOP" HeaderText="店家" />
                                    <asp:BoundField DataField="USER_CNAME" HeaderText="團主" />
                                    <asp:BoundField DataField="END_TIME" HeaderText="截止時間" />
                                </Columns>
                                <EmptyDataTemplate>
                                    尚無歷史訂單資訊
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </asp:View>
                    </asp:MultiView>
                </div>
            </div>
            <div id="Show_img_Max" onclick="divClick()">
                <div>
                    <img src="" class="Show_imgStyle" />
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <%--參加訂單彈出式視窗--%>
    <div class="modal fade" id="Order_Modal" tabindex="-1">
        <div class="modal-dialog modal-lg form_join" style="z-index: 50;">
            <div class="modal-content" style="width: 90%; margin: auto;">
                <div class="modal-header" style="background: #0959A2; font-weight: bold;">
                    <h5 class="modal-title" style="color: #ffffff;">選擇品項並填入正確資訊</h5>
                </div>
                <asp:UpdatePanel ID="UpdatePanel_Order" runat="server">
                    <ContentTemplate>
                        <div class="pop_modal">
                            <asp:Label ID="Label_Order_Name" runat="server" Text="姓名" CssClass="required-star"></asp:Label>
                            <asp:TextBox ID="TextBox_Order_Name" runat="server" PlaceHolder="名字" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Order_Item" runat="server" Text="品項" CssClass="required-star"></asp:Label>
                            <asp:TextBox ID="TextBox_Order_Item" runat="server" PlaceHolder="品項" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Order_Price" runat="server" Text="價格(總價)" CssClass="required-star"></asp:Label>
                            <asp:TextBox ID="TextBox_Order_Price" runat="server" PlaceHolder="請自行輸入價格" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Order_Mount" runat="server" Text="份數" CssClass="required-star"></asp:Label>
                            <input type="number" class="form-control" min="1" max="10" step="1" runat="server" id="order_number" />
                            <asp:Label ID="Label_Order_Note" runat="server" Text="備註"></asp:Label>
                            <asp:TextBox ID="TextBox_Order_Note" runat="server" PlaceHolder="糖度冰塊請寫在這裡" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Message" runat="server" Text="註:請遵守良好跟團公民原則，不論發生任何狀況，不得指責團主" Style="color: red;"></asp:Label>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="Button_Shop_Close" runat="server" CssClass="btn_noeffect_s" data-bs-dismiss="modal" Text="Close" />
                            <asp:Button ID="Button_Order" runat="server" CssClass="btn_special02_s" Text="Save" OnClick="Button_Order_Click" />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
            <ContentTemplate>
                <div class="menu_right">
                    <asp:Image ID="Img_Menu" runat="server" AlternateText="菜單" />
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <%--訂單詳情--%>
    <div class="modal fade" id="Detail_Order_Modal" tabindex="-1">
        <div class="modal-dialog modal-lg modal-dialog-centered" style="left: -10%;">
            <div class="modal-content" style="min-width: 1200px;">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <div style="padding: 15px; border-radius: 5px; overflow-x: auto;">
                            <asp:GridView ID="GridView_Order_Detail" runat="server" AutoGenerateColumns="False" DataKeyNames="DETAIL_INDEX">
                                <Columns>
                                    <asp:TemplateField HeaderText="修改">
                                        <ItemTemplate>
                                            <asp:Button ID="Button_Del_Order_Detail" runat="server" Text="刪除" CssClass="btn_danger_s"
                                                OnClick="Button_Del_Order_Detail_Click" CommandArgument='<%# Eval("ORDER_SEQ") +"^" +Eval("DETAIL_INDEX")%>'
                                                OnClientClick="return confirm('確定要刪除嗎?')" />
                                            <asp:Button ID="Button_Edit_Order_Detail" runat="server" Text="修改" CssClass="btn_special01_s"
                                                OnClick="Button_Edit_Order_Detail_Click" CommandArgument='<%# Eval("ORDER_SEQ") +"^" +Eval("DETAIL_INDEX")%>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="姓名">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TextBox_Detail_Name" runat="server" Text='<%# Eval("ORDER_NAME")%>'
                                                CssClass="input_non-editable" Style="width: 100px" ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="品項">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TextBox_Detail_Item" runat="server" Text='<%# Eval("ORDER_ITEM")%>'
                                                CssClass="input_non-editable" Style="width: 200px" ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="份數">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TextBox_Detail_Mount" runat="server" Text='<%# Eval("ORDER_MOUNT")%>'
                                                CssClass="input_non-editable" Style="width: 50px" ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="備註">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TextBox_Detail_Note" runat="server" Text='<%# Eval("NOTE")%>'
                                                CssClass="input_non-editable" Style="width: 300px" ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="價格">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TextBox_Detail_Price" runat="server" Text='<%# Eval("ORDER_PRICE")%>'
                                                CssClass="input_non-editable" Style="width: 50px" ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    尚無人跟團
                                </EmptyDataTemplate>
                            </asp:GridView>
                            <asp:Label ID="Label_Total_Price" runat="server" CssClass="total_number"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--團主編輯訂單--%>
    <div class="modal fade" id="Change_Order_Modal" tabindex="-1">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content" style="max-width: 850px; overflow-x: auto;">
                <div class="modal-header" style="background: #0959A2; font-weight: bold;">
                    <h5 class="modal-title" style="color: #ffffff;">修改訂單資訊</h5>
                </div>
                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                    <ContentTemplate>
                        <div class="pop_modal">
                            <asp:Label ID="Label_Change_Order_Theme" runat="server" Text="訂單名稱" CssClass="required-star"></asp:Label>
                            <asp:TextBox ID="TextBox_Change_Order_Theme" runat="server" PlaceHolder="輸入訂單名稱" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Change_Order_Shop" runat="server" Text="店家選擇" CssClass="required-star"></asp:Label>
                            <asp:DropDownList ID="DropDownList_Change_Order_Shop" runat="server" CssClass="form-control"
                                DataTextField="SHOP_NAME" DataValueField="shop_seq">
                            </asp:DropDownList>
                            <asp:Label ID="Label_Change_Order_Time_End" runat="server" Text="截止時間" CssClass="required-star"></asp:Label>
                            <asp:TextBox ID="TextBox_Change_Order_Time_End" runat="server" TextMode="DateTimeLocal" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Change_Order_Reason" runat="server" Text="開團說明(150字內)"></asp:Label>
                            <asp:TextBox ID="TextBox_Change_Order_Reason" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Change_Another_Word" runat="server" Text="帶一段話(非必填，150字內)"></asp:Label>
                            <asp:TextBox ID="TextBox_Change_Another_Person" runat="server" CssClass="form-control" PlaceHolder="填入是誰的話"></asp:TextBox>
                            <asp:TextBox ID="TextBox_Change_Another_Word" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" PlaceHolder="填入要帶的話"></asp:TextBox>
                            <div class="modal-footer">
                                <asp:Button ID="Button_Change_Order_Save" runat="server" CssClass="btn_special02_s" Text="儲存" OnClick="Button_Change_Order_Save_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--催繳畫面--%>
    <div class="modal fade" id="Send_Email_Modal" tabindex="-1">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content" style="max-width: 850px; overflow-x: auto;">
                <div class="modal-header" style="background: #0959A2; font-weight: bold;">
                    <h5 class="modal-title" style="color: #ffffff;">請勾選欠錢人員</h5>
                </div>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <div>
                            <%--RepeatColumns 設定每行顯示幾個選項， RepeatDirection 設定選項的排列方向--%>
                            <asp:CheckBoxList ID="CheckBoxList_Mail" runat="server" RepeatColumns="5" RepeatDirection="Horizontal"
                                CssClass="CheckBoxList_Mail">
                            </asp:CheckBoxList>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="Button_Send_Money_Back" runat="server" CssClass="btn_special02_s" Text="一鍵催繳"
                                OnClick="Button_Send_Money_Back_Click" />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--一段話畫面--%>
    <div class="modal fade" id="Message_Modal" tabindex="-1" data-bs-backdrop="static" data-bs-keyboard="false">
        <div class="modal-dialog">
            <div class="modal-content">
                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                    <ContentTemplate>
                        <div class="modal-header" style="background: #0959A2; font-weight: bold;">
                            <asp:Label ID="Label_Person" runat="server" ForeColor="#ffffff"></asp:Label>
                        </div>
                        <div class="content">
                            <div class="leftDoor"></div>
                            <div class="rightDoor"></div>
                            <div class="middle">
                                <asp:Label ID="Label_Word" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="box-footer">
                            <asp:Button ID="Button_Seen" runat="server" CssClass="btn_special02_s" data-bs-dismiss="modal"
                                Text="已閱讀" OnClick="Button_Seen_Click" />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <script>
        // 關閉視窗
        function closeModal() {
            $('#Order_Modal').modal('hide');
        }

        // 點擊圖片放大
        function CellClick(ImgUrl) {
            $(".Show_imgStyle").attr("src", ImgUrl);
            $("#Show_img_Max").css("display", "block");
        }

        function divClick() {
            $("#Show_img_Max").css("display", "none");
        }
    </script>

</asp:Content>


