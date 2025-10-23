using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace UstaPlatform.Domain;

public class Cizelge
{
    private readonly List<IsEmri> _isEmirleri = new();

    public void Ekle(IsEmri isEmri)
    {
        _isEmirleri.Add(isEmri);
    }

    // Dizinleyici (Indexer) implementasyonu
    public List<IsEmri> this[DateOnly gun]
    {
        get
        {
            return _isEmirleri
                .Where(ie => DateOnly.FromDateTime(ie.PlanlananZaman) == gun)
                .ToList();
        }
    }
}