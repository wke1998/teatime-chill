<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="Order.Menu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        /*隱藏檔案上傳*/
        .hidden {
            display: none;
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

        /*搜尋輸入*/
        .searchContent {
            color: #333;
            border: #B9B9B9 solid 1px;
            padding: 0px 8px;
            outline: none;
            border-radius: 5px;
            margin-left: 20px;
        }
        /*for datatable 套件的調整*/
        .dt-length {
            width: auto;
            white-space: nowrap;
            margin-bottom: 15px;
            text-align: right;
        }

        /*上方功能列*/
        .row_bar {
            position: absolute;
            left: 50px;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="HiddenField_Row_Index" runat="server" />
            <asp:HiddenField ID="HiddenField_Shop_Seq" runat="server" />
            <div class="row_bar">
                <asp:Button ID="Button_Add_New_Menu" runat="server" Text="新增店家"
                    OnClientClick="$('#Shop_Modal').modal('show');" CssClass="btn_primary" />
                <asp:RadioButton ID="RadioButton_Tea" runat="server" GroupName="Group_Type" Text="只看茶飲" AutoPostBack="true" OnCheckedChanged="RadioButton_Type_CheckedChanged" />
                <asp:RadioButton ID="RadioButton_Food" runat="server" GroupName="Group_Type" Text="只看點心" AutoPostBack="true" OnCheckedChanged="RadioButton_Type_CheckedChanged" />
                <input type="text" id="inputSearch" placeholder="店家名稱搜尋" class="searchContent" />
                <asp:Button ID="Button_Random_Choose" runat="server" Text="隨機抽選" CssClass="btn_special01_s"
                    OnClientClick="$('#Shop_Random_Modal').modal('show');" />
            </div>
            <div style="padding: 10px 50px 30px 50px;">
                <asp:GridView ID="GridView_Menu" runat="server" AutoGenerateColumns="False" OnRowDataBound="GridView_Menu_RowDataBound"
                    OnPreRender="GridView_Menu_PreRender" OnRowCommand="GridView_Menu_RowCommand" DataKeyNames="SHOP_SEQ">
                    <Columns>
                        <asp:TemplateField HeaderText="下架">
                            <ItemTemplate>
                                <asp:Button ID="Button_Shop_Close" runat="server" Text="倒了" CommandName="Close"
                                    CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' CssClass="btn btn-danger" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="店家名稱">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" Text='<%# Eval("SHOP_NAME") %>' ID="btn_Shop_Name"
                                    OnClientClick="$('#Shop_Change_Modal').modal('show');" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'
                                    CommandName="EditShop">                               
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="SHOP_TEL" HeaderText="電話" />
                        <asp:BoundField DataField="SHOP_BRANCH" HeaderText="分店名稱" />
                        <asp:BoundField DataField="SHOP_RULE" HeaderText="店家備註" />
                        <asp:TemplateField HeaderText="評論">
                            <ItemTemplate>
                                <div>
                                    <span>店家分數：<%# Eval("SCORE") %></span>
                                </div>
                                <asp:LinkButton ID="LinkButton_Comment" runat="server"
                                    CommandArgument='<%# Eval("SHOP_SEQ")%>' OnClick="LinkButton_Comment_Click">
                                    <i class="fa fa-commenting-o btn_secondary02_s"></i>
                                </asp:LinkButton>
                                <asp:Button ID="Button_SHOP_COMMENT" runat="server" Text="評分" CssClass="btn_secondary01_s"
                                    CommandArgument='<%# Eval("SHOP_SEQ")%>' OnClick="Button_SHOP_COMMENT_Click" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="菜單">
                            <ItemTemplate>
                                <asp:Image ID="Img_Menu" runat="server" ImageUrl='<%# ResolveUrl("~"+Eval("MENU_URL").ToString()) %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="UPDATE_TIME" HeaderText="最後更新時間" />
                        <asp:BoundField DataField="FILE_NAME" HeaderText="檔案名稱" />
                        <asp:BoundField DataField="SHOP_TYPE" HeaderText="店家類型" />
                    </Columns>
                    <EmptyDataTemplate>
                        尚無資料可顯示
                    </EmptyDataTemplate>
                </asp:GridView>
            </div>
            <div id="Show_img_Max" onclick="divClick()">
                <div>
                    <img src="" class="Show_imgStyle" />
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--新增店家彈出式視窗--%>
    <div class="modal fade" id="Shop_Modal" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content" style="width: 70%; margin: auto;">
                <div class="modal-header" style="background: #0959A2; font-weight: bold;">
                    <h5 class="modal-title" style="color: #ffffff;">請輸入要新增的店家，並上傳菜單(檔案大小限制4MB)</h5>
                </div>
                <asp:UpdatePanel ID="UpdatePanel_Shop" runat="server">
                    <ContentTemplate>
                        <div class="pop_modal">
                            <asp:Label ID="Label_Shop_Name" runat="server" Text="店家名稱" CssClass="required-star"></asp:Label>
                            <asp:TextBox ID="TextBox_Shop_Name" runat="server" PlaceHolder="輸入店家名稱" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Shop_Tel" runat="server" Text="店家電話" CssClass="required-star"></asp:Label>
                            <asp:TextBox ID="TextBox_Shop_Tel" runat="server" PlaceHolder="輸入店家電話" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Shop_Branch" runat="server" Text="分店名稱"></asp:Label>
                            <asp:TextBox ID="TextBox_Shop_Branch" runat="server" PlaceHolder="輸入分店名稱" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Choose_Type" runat="server" Text="選擇類型" CssClass="required-star"></asp:Label>
                            <asp:DropDownList ID="DropDownList_Choose_Type" runat="server" CssClass="form-control">
                                <asp:ListItem Value="" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="FOOD">食物</asp:ListItem>
                                <asp:ListItem Value="DRINK">飲品</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Label ID="Label_Shop_Rule" runat="server" Text="備註事項"></asp:Label>
                            <asp:TextBox ID="TextBox_Shop_Rule" runat="server" PlaceHolder="備註事項" TextMode="MultiLine" Rows="4" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Shop_FileName" runat="server" Text="菜單上傳" CssClass="required-star"></asp:Label>
                            <div>
                                <asp:FileUpload ID="FileUpload_Menu" runat="server" onchange="showFileName('new')"
                                    CssClass="hidden" ClientIDMode="Static" />
                                <asp:TextBox ID="TextBox_FileName" runat="server" ReadOnly="true" ClientIDMode="Static"
                                    CssClass="input_non-editable" PlaceHolder="僅接受jpg及png(4MB)" Width="300px"></asp:TextBox>
                                <asp:Button ID="Choose_Button" runat="server" Text="選擇檔案" CssClass="btn_primary_s"
                                    OnClientClick="document.getElementById('FileUpload_Menu').click();return false" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="Button_Shop_Close" runat="server" CssClass="btn_noeffect_s" data-bs-dismiss="modal" Text="Close" />
                            <asp:Button ID="Button_Shop_Save" runat="server" CssClass="btn_special02_s" Text="Save" OnClick="Button_Shop_Save_Click" />
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="Button_Shop_Save" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--修改店家彈出式視窗--%>
    <div class="modal fade" id="Shop_Change_Modal" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content" style="width: 70%; margin: auto;">
                <div class="modal-header" style="background: #0959A2; font-weight: bold;">
                    <h5 class="modal-title" style="color: #ffffff;">店家資料修改(菜單檔案大小限制4MB)</h5>
                </div>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <div class="pop_modal">
                            <asp:Label ID="LabelChange_Shop_Name" runat="server" Text="店家名稱" CssClass="required-star"></asp:Label>
                            <asp:TextBox ID="TextBox_Change_Shop_Name" runat="server" PlaceHolder="輸入店家名稱" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Change_Shop_Tel" runat="server" Text="店家電話" CssClass="required-star"></asp:Label>
                            <asp:TextBox ID="TextBox_Change_Shop_Tel" runat="server" PlaceHolder="輸入店家電話" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Change_Shop_Branch" runat="server" Text="分店名稱"></asp:Label>
                            <asp:TextBox ID="TextBox_Change_Shop_Branch" runat="server" PlaceHolder="輸入分店名稱" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Choose_Change_Type" runat="server" Text="選擇類型" CssClass="required-star"></asp:Label>
                            <asp:DropDownList ID="DropDownList_Choose_Change_Type" runat="server" CssClass="form-control">
                                <asp:ListItem Value="" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="FOOD">食物</asp:ListItem>
                                <asp:ListItem Value="DRINK">飲品</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Label ID="Label_Change_Shop_Rule" runat="server" Text="備註事項"></asp:Label>
                            <asp:TextBox ID="TextBox_Change_Shop_Rule" runat="server" PlaceHolder="備註事項" TextMode="MultiLine" Rows="4" CssClass="form-control"></asp:TextBox>
                            <asp:Label ID="Label_Change_FileName" runat="server" Text="菜單上傳"></asp:Label>
                            <div>
                                <asp:FileUpload ID="FileUpload_Change_Menu" runat="server" onchange="showFileName('edit')"
                                    CssClass="hidden" ClientIDMode="Static" />
                                <asp:TextBox ID="TextBox_Change_FileName" runat="server" ReadOnly="true" ClientIDMode="Static"
                                    CssClass="input_non-editable" PlaceHolder="僅接受jpg及png(4MB)" Width="300px"></asp:TextBox>
                                <asp:Button ID="Choose_Change_Button" runat="server" Text="選擇檔案" CssClass="btn_primary_s"
                                    OnClientClick="document.getElementById('FileUpload_Change_Menu').click();return false" />
                            </div>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="Button_Change_Shop_Close" runat="server" CssClass="btn_noeffect_s" data-bs-dismiss="modal" Text="Close" />
                            <asp:Button ID="Button_Change_Shop_Save" runat="server" CssClass="btn_special02_s" Text="Save" OnClick="Button_Change_Shop_Save_Click" />
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="Button_Change_Shop_Save" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--隨機抽選店家彈出式視窗--%>
    <div class="modal fade" id="Shop_Random_Modal" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content" style="width: 70%; margin: auto;">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <div class="modal-header" style="background: #0959A2; font-weight: bold;">
                            <h5 class="modal-title" style="color: #ffffff;">隨機開團店家抽取</h5>
                        </div>
                        <div style="padding: 10px;">
                            選擇抽取類別：
                            <asp:RadioButton ID="RadioButton_Random_Tea" runat="server" GroupName="Random_Type" Text="茶飲" Checked="true" />
                            <asp:RadioButton ID="RadioButton_Random_Snack" runat="server" GroupName="Random_Type" Text="點心" />
                            <div>
                                <asp:Label ID="Label_Get_Random_Shop" runat="server" Text="您此次抽中的店家為："></asp:Label>
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="Button_Random_Get" runat="server" Text="抽選" CssClass="btn_special02_s" OnClick="Button_Random_Get_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--評論店家彈出式視窗--%>
    <div class="modal fade" id="Shop_Score_Modal" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content" style="width: 70%; margin: auto;">
                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                    <ContentTemplate>
                        <div class="modal-header" style="background: #0959A2; font-weight: bold;">
                            <h5 class="modal-title" style="color: #ffffff;">請留下您的評論(評分為1~5分)</h5>
                        </div>
                        <div class="pop_modal">
                            <asp:Label ID="Label_Score" runat="server" Text="給予評分(1~5)" CssClass="required-star"></asp:Label>
                            <input type="number" class="form-control" min="1" max="5" step="1" runat="server" id="score_number" />
                            <asp:Label ID="Label_Shop_Comment" runat="server" Text="評論"></asp:Label>
                            <asp:TextBox ID="TextBox_Shop_Comment" runat="server" PlaceHolder="請填寫意見"
                                CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
                            <div class="modal-footer">
                                <asp:Button ID="Button_Save_Score" runat="server" CssClass="btn_special02_s" Text="Save" OnClick="Button_Save_Score_Click" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <%--查看店家評論彈出式視窗--%>
    <div class="modal fade" id="Shop_Comment_Modal" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content" style="width: 80%; margin: auto; max-height: 400px; overflow-y: auto;">
                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                    <ContentTemplate>
                        <div style="padding: 20px;">
                            <asp:Repeater ID="Repeater_Comment" runat="server">
                                <ItemTemplate>
                                    <div style="padding-bottom: 15px;">
                                        <div>
                                            <span><%# Eval("USER_CNAME") %></span>
                                            &nbsp;
                                            <span style="color: gray"><%# Eval("UPDATE_DATE","{0:yyyy-MM-dd}") %></span>
                                        </div>
                                        <div style="padding: 10px; background-color: #dfdfdf;">
                                            <span>評分：<%# Eval("SCORE") %></span>
                                            <div>評論：<%# Eval("SHOP_COMMENT") %></div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%# (Repeater_Comment.Items.Count == 0)? "<div>尚無人評論此店家</div>":"" %>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <script>
        <%--檔案名稱顯示及檢查檔案大小--%>
        function showFileName(status) {
            var fileInput, fileInfo;
            if (status == 'new') {
                fileInput = document.getElementById('FileUpload_Menu');
                fileInfo = document.getElementById('TextBox_FileName');
            } else {
                fileInput = document.getElementById('FileUpload_Change_Menu');
                fileInfo = document.getElementById('TextBox_Change_FileName');
            }

            var file = fileInput.files[0];

            if (file) {
                var validFiles = ['jpg', 'jpeg', 'png'];
                var fileFormat = file.name.split('.').pop().toLowerCase(); /*用 pop 取出陣列的最後一個元素，也就是副檔名*/
                if (!validFiles.includes(fileFormat)) {
                    alert('僅接受 jpg 及 png 檔案!');
                    fileInput.value = "";
                    fileInfo.value = "";
                    return;
                }

                var maxsize = 4 * 1024 * 1024;
                if (file.size > maxsize) {
                    alert('檔案大小不能超過4MB!');
                    fileInput.value = "";
                    fileInfo.value = "";
                    return;
                }
                fileInfo.value = file.name;

            } else {
                fileInfo.value = "";
            }
        }
        // 點擊圖片放大
        function CellClick(ImgUrl) {
            $(".Show_imgStyle").attr("src", ImgUrl);
            $("#Show_img_Max").css("display", "block");
        }
        function divClick() {
            $("#Show_img_Max").css("display", "none");
        }

        // datable 套用
        function searchTable() {
            let table = $('#<%=GridView_Menu.ClientID%>');
            // 如果沒有 thead 代表沒有資料，則不使用套件
            if (table.find('thead').length === 0) {
                return;
            }

            if (table.length > 0) {
                table = $('#<%=GridView_Menu.ClientID%>').DataTable({
                    dom: 'lrtip', // 移除 Datatable 的預設搜尋框
                    paging: true,
                    searching: true, // 開啟搜尋
                    ordering: false, // 關閉排序
                    info: true, // 總筆數顯示
                    lengthMenu: [[10, 15, 25], [10, 15, 25]], // 一頁呈現幾筆
                    language: {
                        "lengthMenu": "每頁顯示 _MENU_ 筆資料",
                        "info": "顯示第 _START_ 至 _END_ 筆，共 _TOTAL_ 筆資料"
                    },
                    stateSave: true, // 讓 DataTable 保存表格當前狀態，包含分頁位置等等
                    destory: true // 確保重新初始化前清除舊的 DataTable
                });

                $('#inputSearch').on('keyup', function () {
                    table.search(this.value).draw();
                })
            }
        }
        /*pageLoad is executed after every postback*/
        function pageLoad() {
            searchTable();
        }

    </script>
</asp:Content>
