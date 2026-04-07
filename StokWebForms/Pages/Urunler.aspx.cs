using DevExpress.Web;
using DevExpress.Web.Data;
using StokWebForms.Data;
using StokWebForms.Models;
using System;

namespace StokWebForms.Pages
{
    public partial class Urunler : System.Web.UI.Page
    {
        private readonly UrunRepository _urunRepo = new UrunRepository();
        private readonly KategoriRepository _kategoriRepo = new KategoriRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            KategoriComboYukle();
            GridVeriYukle();
        }

        private void GridVeriYukle()
        {
            gridUrunler.DataSource = _urunRepo.GetAll();
            gridUrunler.DataBind();
        }

        private void KategoriComboYukle()
        {
            var col = gridUrunler.Columns["KategoriId"] as GridViewDataComboBoxColumn;
            var kategoriler = _kategoriRepo.GetAll();
            col.PropertiesComboBox.DataSource = kategoriler;
            col.PropertiesComboBox.ValueField = "Id";
            col.PropertiesComboBox.TextField = "Ad";
        }

        protected void gridUrunler_CancelRowEditing(object sender, ASPxStartRowEditingEventArgs e)
        {
            GridVeriYukle();
        }

        protected void gridUrunler_RowUpdating(object sender, ASPxDataUpdatingEventArgs e)
        {
            var urun = new Urun
            {
                Id = Convert.ToInt32(e.Keys["Id"]),
                Ad = e.NewValues["Ad"].ToString(),
                KategoriId = Convert.ToInt32(e.NewValues["KategoriId"]),
                Fiyat = Convert.ToDecimal(e.NewValues["Fiyat"]),
                StokMiktari = Convert.ToInt32(e.NewValues["StokMiktari"])
            };
            _urunRepo.Update(urun);
            e.Cancel = true;
            gridUrunler.CancelEdit();
            GridVeriYukle();
        }

        protected void gridUrunler_RowInserting(object sender, ASPxDataInsertingEventArgs e)
        {
            var urun = new Urun
            {
                Ad = e.NewValues["Ad"].ToString(),
                KategoriId = Convert.ToInt32(e.NewValues["KategoriId"]),
                Fiyat = Convert.ToDecimal(e.NewValues["Fiyat"]),
                StokMiktari = Convert.ToInt32(e.NewValues["StokMiktari"])
            };
            _urunRepo.Add(urun);
            e.Cancel = true;
            gridUrunler.CancelEdit();
            GridVeriYukle();
        }

        protected void gridUrunler_RowDeleting(object sender, ASPxDataDeletingEventArgs e)
        {
            _urunRepo.Delete(Convert.ToInt32(e.Keys["Id"]));
            e.Cancel = true;
            GridVeriYukle();
        }
    }
}