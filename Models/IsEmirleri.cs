using System;
using System.Collections.Generic;

namespace CeraKurumsal.Models;

public partial class IsEmirleri
{
    public int IsId { get; set; }

    public string ProjeKodu { get; set; } = null!;

    public string MusteriAdi { get; set; } = null!;

    public string IsAdi { get; set; } = null!;

    public string? Aciklama { get; set; }

    public string? Oncelik { get; set; }

    public string? Durum { get; set; }

    public DateTime? BaslangicTarihi { get; set; }

    public DateTime? PlanlananBitisTarihi { get; set; }

    public int? OlusturanPersonelId { get; set; }

    public virtual Personeller? OlusturanPersonel { get; set; }

    public virtual ICollection<UretimHareketleri> UretimHareketleris { get; set; } = new List<UretimHareketleri>();
}
