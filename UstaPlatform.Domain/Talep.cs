using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain;

public class Talep
{
    public int Id { get; init; }
    public required string Aciklama { get; set; }
    public required string Adres { get; set; }
    public DateTime KayitZamani { get; init; } = DateTime.Now;
}