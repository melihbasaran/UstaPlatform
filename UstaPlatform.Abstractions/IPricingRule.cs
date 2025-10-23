using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Domain;

namespace UstaPlatform.Abstractions;

// Fiyatı dinamik olarak değiştiren kural 
public interface IPricingRule
{
    string KuralAdi { get; }
    decimal Hesapla(IsEmri isEmri, decimal mevcutFiyat);
}
