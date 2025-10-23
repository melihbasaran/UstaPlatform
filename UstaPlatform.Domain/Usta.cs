using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain;

public class Usta
{
    public int Id { get; init; }
    public required string AdSoyad { get; set; }
    public required string UzmanlikAlani { get; set; }
    public int Puan { get; set; }
    public Cizelge Program { get; } = new(); // Ustanın takvimi
}
