# Teatime Chill - Order System

這是一個下午茶訂購系統，提供開團、跟團、新增店家、以及訂單管理功能。

## 功能特色

- **開團**: 團主可以發起新的訂購活動，設定店家、截止時間等。
- **跟團**: 使用者可以查看進行中的訂單並加入訂購。
- **新增店家**: 所有人都可以新增店家，或者回報店家下架。
- **管理**: 團主可以管理訂單內容，查看統計資訊。
- **歷史紀錄**: 查看過去的訂購紀錄。

## 安裝與設定

### 1. 環境需求
- ASP.NET 4.8
- Oracle Database (需安裝 ODP.NET)

### 2. 設定資料庫連線
請在 `Web.config` 中設定您的資料庫連線資訊：

```xml
<appSettings>
    <add key="DB_Development" value="User ID=your_ID;Password=your_password;Data Source=your_data_source" />
    <add key="DB_Production" value="User ID=your_ID;Password=your_password;Data Source=your_data_source" />
</appSettings>
```

### 3. 設定郵件伺服器
請在 `App_Code/BasePage.cs` 中設定您的 SMTP 伺服器與寄件者資訊：

```csharp
mail.From = new MailAddress("your_email@your_domain.com");
smtpServer.Host = "your_smtp_server";
```

### 4. 資料庫Table
未提供創建Table的SQL，請自行建立。

## 注意事項
本專案已隱藏敏感資訊，請在使用前確保所有設定值已正確填入。
