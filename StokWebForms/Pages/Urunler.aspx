<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Urunler.aspx.cs"
    Inherits="StokWebForms.Pages.Urunler" %>

<%@ Register Assembly="DevExpress.Web.v25.2, Version=25.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Ürün Listesi</title>
</head>
<body>
    <form id="form1" runat="server">
        <dx:ASPxGridView ID="gridUrunler" runat="server"
            AutoGenerateColumns="False"
            Width="100%"
            KeyFieldName="Id"
            OnRowDeleting="gridUrunler_RowDeleting"
            OnRowUpdating="gridUrunler_RowUpdating"
            OnRowInserting="gridUrunler_RowInserting"
            OnCancelRowEditing="gridUrunler_CancelRowEditing">
            <SettingsEditing Mode="Inline" NewItemRowPosition="Top" />
            <Columns>
                <dx:GridViewDataTextColumn FieldName="Id" Caption="ID" Width="50px" ReadOnly="True">
                    <EditFormSettings Visible="False" />
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Ad" Caption="Ürün Adı" Width="200px" />
                <dx:GridViewDataComboBoxColumn FieldName="KategoriId" Caption="Kategori" Width="150px">
                    <PropertiesComboBox ValueField="Id" TextField="Ad" ValueType="System.Int32" />
                </dx:GridViewDataComboBoxColumn>
                <dx:GridViewDataTextColumn FieldName="Fiyat" Caption="Fiyat" Width="100px" />
                <dx:GridViewDataTextColumn FieldName="StokMiktari" Caption="Stok" Width="80px" />
                <dx:GridViewDataTextColumn FieldName="EklenmeTarihi" Caption="Tarih" Width="150px" ReadOnly="True">
                    <EditFormSettings Visible="False" />
                </dx:GridViewDataTextColumn>
                <dx:GridViewCommandColumn ShowNewButtonInHeader="True"
                    ShowEditButton="True"
                    ShowDeleteButton="True"
                    Width="120px" />
            </Columns>
        </dx:ASPxGridView>
    </form>
</body>
</html>
