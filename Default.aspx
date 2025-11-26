<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Order._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <asp:Image ID="Image_Teatime" runat="server" ImageUrl="~/image/powerwang.gif" Style="width: 40%" />
    </div>
    <div style="width:80%;margin:30px 20px 30px 20px;">
        <h2>開團中訂單</h2>
        <asp:GridView ID="GridView_Order" runat="server" AutoGenerateColumns="False" DataKeyNames="ORDER_SEQ">
            <Columns>
                <asp:TemplateField HeaderText="前往跟單">
                    <ItemTemplate>
                        <asp:Button ID="Button_Join_Order" runat="server" Text="前往" CssClass="btn_special02_s"
                            OnClick="Button_Join_Order_Click" />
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
    </div>
</asp:Content>
