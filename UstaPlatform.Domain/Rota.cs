using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;


namespace UstaPlatform.Domain;

// Bir uzmanın günlük ziyaret edeceği adreslerin sırası 
public class Rota : IEnumerable<(int X, int Y)>
{
    private readonly List<(int X, int Y)> _adresler = new();

    // Koleksiyon başlatıcıları desteklemek için public Add metodu 
    public void Add(int x, int y)
    {
        _adresler.Add((x, y));
    }

    public IEnumerator<(int X, int Y)> GetEnumerator()
    {
        return _adresler.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}