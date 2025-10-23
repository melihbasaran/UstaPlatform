using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Abstractions;
using UstaPlatform.Domain;

namespace UstaPlatform.PricingRules;

public class HaftasonuEkUcretiKurali : IPricingRule
{
    public string KuralAdi => "Hafta Sonu Ek Ücreti";

    public decimal Hesapla(IsEmri isEmri, decimal mevcutFiyat)
    {
        if (isEmri.PlanlananZaman.DayOfWeek == DayOfWeek.Saturday ||
            isEmri.PlanlananZaman.DayOfWeek == DayOfWeek.Sunday)
        {
            return mevcutFiyat * 1.25m; // %25 ek ücret
        }
        return mevcutFiyat;
    }
}