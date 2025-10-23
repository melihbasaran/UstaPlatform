using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;
using UstaPlatform.Abstractions;
using UstaPlatform.Domain;

namespace UstaPlatform.Infrastructure;

public class PricingEngine
{
    private readonly List<IPricingRule> _kurallar;

    public PricingEngine(string eklentiKlasoru)
    {
        _kurallar = new List<IPricingRule>();
        LoadRulesFromDirectory(eklentiKlasoru);
    }

    private void LoadRulesFromDirectory(string path)
    {
        if (!Directory.Exists(path)) return;

        var dllDosyalari = Directory.GetFiles(path, "*.dll");
        foreach (var dosya in dllDosyalari)
        {
            var assembly = Assembly.LoadFrom(dosya);
            var kuralTipleri = assembly.GetTypes()
                .Where(t => typeof(IPricingRule).IsAssignableFrom(t) && !t.IsInterface);

            foreach (var tip in kuralTipleri)
            {
                if (Activator.CreateInstance(tip) is IPricingRule kural)
                {
                    _kurallar.Add(kural);
                    Console.WriteLine($"[Plugin] Kural yüklendi: {kural.KuralAdi}");
                }
            }
        }
    }

    public decimal CalculatePrice(IsEmri isEmri)
    {
        decimal temelFiyat = 50.0m; // Örnek temel ücret
        Console.WriteLine($"Temel Fiyat: {temelFiyat:C}");

        // Kuralları ardışık uygula 
        foreach (var kural in _kurallar)
        {
            var oncekiFiyat = temelFiyat;
            temelFiyat = kural.Hesapla(isEmri, temelFiyat);
            Console.WriteLine($" -> Kural '{kural.KuralAdi}' uygulandı. Fiyat: {temelFiyat:C} (+{temelFiyat - oncekiFiyat:C})");
        }

        return temelFiyat;
    }
}
