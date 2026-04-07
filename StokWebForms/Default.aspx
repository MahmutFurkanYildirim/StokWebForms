<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs"
    Inherits="StokWebForms.Default"
    ContentType="text/html; charset=utf-8" %>

<%@ Register Assembly="DevExpress.Web.v25.2, Version=25.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Dashboard</title>
    <style>
        body { font-family: Arial, sans-serif; background: #f4f4f4; margin: 0; padding: 20px; }
        .dashboard { max-width: 1200px; margin: 0 auto; }
        h1 { color: #333; margin-bottom: 20px; }
        .cards { display: flex; gap: 20px; margin-bottom: 30px; }
        .card { background: white; border-radius: 8px; padding: 20px; flex: 1; box-shadow: 0 2px 4px rgba(0,0,0,0.1); text-align: center; }
        .card h2 { margin: 0 0 10px 0; font-size: 16px; color: #666; }
        .card .sayi { font-size: 48px; font-weight: bold; color: #4a90e2; }
        .section { background: white; border-radius: 8px; padding: 20px; margin-bottom: 20px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
        .section h2 { margin: 0 0 15px 0; color: #333; font-size: 18px; }
        .nav { margin-bottom: 20px; }
        .nav a { display: inline-block; margin-right: 10px; padding: 8px 16px; background: #4a90e2; color: white; text-decoration: none; border-radius: 4px; }
        .nav a:hover { background: #357abd; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="dashboard">
            <h1>📦 Stok Yönetim Sistemi</h1>
            
            <div class="nav">
                <a href="Pages/Urunler.aspx">Ürünler</a>
                <a href="Pages/Kategoriler.aspx">Kategoriler</a>
            </div>

            <div class="cards">
                <div class="card">
                    <h2>Toplam Ürün</h2>
                    <div class="sayi"><asp:Label ID="lblToplamUrun" runat="server" /></div>
                </div>
                <div class="card">
                    <h2>Toplam Kategori</h2>
                    <div class="sayi"><asp:Label ID="lblToplamKategori" runat="server" /></div>
                </div>
            </div>

            <div class="section">
                <h2>⚠️ En Düşük Stoklu Ürünler</h2>
                <dx:ASPxGridView ID="gridDusukStok" runat="server"
                                 AutoGenerateColumns="False"
                                 Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Ad" Caption="Ürün Adı" Width="200px" />
                        <dx:GridViewDataTextColumn FieldName="KategoriAdi" Caption="Kategori" Width="150px" />
                        <dx:GridViewDataTextColumn FieldName="StokMiktari" Caption="Stok" Width="80px" />
                        <dx:GridViewDataTextColumn FieldName="Fiyat" Caption="Fiyat" Width="100px" />
                    </Columns>
                </dx:ASPxGridView>
            </div>

            <div class="section">
                <h2>📊 Kategoriye Göre Ürün Dağılımı</h2>
                <dx:ASPxGridView ID="gridKategoriDagilim" runat="server"
                                 AutoGenerateColumns="False"
                                 Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="KategoriAdi" Caption="Kategori" Width="200px" />
                        <dx:GridViewDataTextColumn FieldName="UrunSayisi" Caption="Ürün Sayısı" Width="120px" />
                    </Columns>
                </dx:ASPxGridView>
            </div>
        </div>
    </form>
</body>
</html>