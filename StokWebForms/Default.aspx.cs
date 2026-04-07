using System;
using StokWebForms.Data;

namespace StokWebForms
{
    public partial class Default : System.Web.UI.Page
    {
        private readonly UrunRepository _urunRepo = new UrunRepository();
        private readonly KategoriRepository _kategoriRepo = new KategoriRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblToplamUrun.Text = _urunRepo.ToplamUrunSayisi().ToString();
                lblToplamKategori.Text = _kategoriRepo.ToplamKategoriSayisi().ToString();

                gridDusukStok.DataSource = _urunRepo.EnDusukStoklu(5);
                gridDusukStok.DataBind();

                gridKategoriDagilim.DataSource = _urunRepo.KategoriyeGoreUrunSayisi();
                gridKategoriDagilim.DataBind();
            }
        }
    }
}