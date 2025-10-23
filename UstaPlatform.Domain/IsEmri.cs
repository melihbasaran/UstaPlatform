using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain;

// Onaylanmış ve ustaya atanmış iş 
public class IsEmri
{
    public int Id { get; init; }
    public required Talep KaynakTalep { get; set; }
    public required Usta AtanmisUsta { get; set; }
    public DateTime PlanlananZaman { get; set; }
    public decimal Fiyat { get; set; }
}
