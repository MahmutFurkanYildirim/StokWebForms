using DevExpress.Web.Data;
using StokWebForms.Data;
using StokWebForms.Models;
using System;

namespace StokWebForms.Pages
{
    public partial class Kategoriler : System.Web.UI.Page
    {
        private readonly KategoriRepository _kategoriRepo = new KategoriRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            GridVeriYukle();
        }

        private void GridVeriYukle()
        {
            gridKategoriler.DataSource = _kategoriRepo.GetAll();
            gridKategoriler.DataBind();
        }

        protected void gridKategoriler_StartRowEditing(object sender, ASPxStartRowEditingEventArgs e)
        {
            
        }

        protected void gridKategoriler_CancelRowEditing(object sender, ASPxStartRowEditingEventArgs e)
        {          
            GridVeriYukle();
        }

        protected void gridKategoriler_RowUpdating(object sender, ASPxDataUpdatingEventArgs e)
        {
            var kategori = new Kategori
            {
                Id = Convert.ToInt32(e.Keys["Id"]),
                Ad = e.NewValues["Ad"].ToString(),
                Aciklama = e.NewValues["Aciklama"]?.ToString() ?? ""
            };
            _kategoriRepo.Update(kategori);
            e.Cancel = true;
            gridKategoriler.CancelEdit();
            GridVeriYukle();
        }

        protected void gridKategoriler_RowInserting(object sender, ASPxDataInsertingEventArgs e)
        {
            var kategori = new Kategori
            {
                Ad = e.NewValues["Ad"].ToString(),
                Aciklama = e.NewValues["Aciklama"]?.ToString() ?? ""
            };
            _kategoriRepo.Add(kategori);
            e.Cancel = true;
            gridKategoriler.CancelEdit();
            GridVeriYukle();
        }

        protected void gridKategoriler_RowDeleting(object sender, ASPxDataDeletingEventArgs e)
        {
            _kategoriRepo.Delete(Convert.ToInt32(e.Keys["Id"]));
            e.Cancel = true;
            GridVeriYukle();
        }
    }
}
