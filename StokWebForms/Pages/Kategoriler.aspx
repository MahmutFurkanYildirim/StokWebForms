<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Kategoriler.aspx.cs"
    Inherits="StokWebForms.Pages.Kategoriler" %>

<%@ Register Assembly="DevExpress.Web.v25.2, Version=25.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Kategori Listesi</title>
</head>
<body>
    <form id="form1" runat="server">

        <dx:ASPxGridView ID="gridKategoriler" runat="server"
            AutoGenerateColumns="False"
            Width="100%"
            KeyFieldName="Id"
            OnRowDeleting="gridKategoriler_RowDeleting"
            OnRowUpdating="gridKategoriler_RowUpdating"
            OnRowInserting="gridKategoriler_RowInserting"
            OnCancelRowEditing="gridKategoriler_CancelRowEditing">
            <SettingsEditing Mode="Inline" />
            <Columns>
                <dx:GridViewDataTextColumn FieldName="Id" Caption="ID" Width="50px"
                    ReadOnly="True"
                    VisibleIndex="0">
                    <EditFormSettings Visible="False" />
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Ad" Caption="Kategori Adi" Width="200px" />
                <dx:GridViewDataTextColumn FieldName="Aciklama" Caption="Aciklama" Width="300px" />
                <dx:GridViewCommandColumn ShowNewButtonInHeader="True"
                    ShowEditButton="True"
                    ShowDeleteButton="True"
                    Width="120px"
                    />
            </Columns>
        </dx:ASPxGridView>

    </form>
</body>
</html>
