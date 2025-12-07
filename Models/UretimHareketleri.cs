using System;
using System.Collections.Generic;

namespace CeraKurumsal.Models;

public partial class UretimHareketleri
{
    public int HareketId { get; set; }

    public int IsId { get; set; }

    public int PersonelId { get; set; }

    public DateTime? IslemBaslangic { get; set; }

    public DateTime? IslemBitis { get; set; }

    public string? Notlar { get; set; }

    public virtual IsEmirleri Is { get; set; } = null!;

    public virtual Personeller Personel { get; set; } = null!;
}
