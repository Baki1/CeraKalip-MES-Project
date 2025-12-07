using System;
using System.Collections.Generic;

namespace CeraKurumsal.Models;

public partial class Personeller
{
    public int PersonelId { get; set; }

    public string AdSoyad { get; set; } = null!;

    public string KullaniciAdi { get; set; } = null!;

    public string Sifre { get; set; } = null!;

    public int? DepartmanId { get; set; }

    public string Rol { get; set; } = null!;

    public bool? AktifMi { get; set; }

    public virtual Departmanlar? Departman { get; set; }

    public virtual ICollection<IsEmirleri> IsEmirleris { get; set; } = new List<IsEmirleri>();

    public virtual ICollection<UretimHareketleri> UretimHareketleris { get; set; } = new List<UretimHareketleri>();
}
