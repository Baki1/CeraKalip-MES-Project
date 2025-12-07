using System;
using System.Collections.Generic;

namespace CeraKurumsal.Models;

public partial class Departmanlar
{
    public int DepartmanId { get; set; }

    public string DepartmanAdi { get; set; } = null!;

    public DateTime? OlusturulmaTarihi { get; set; }

    public virtual ICollection<Personeller> Personellers { get; set; } = new List<Personeller>();
}
