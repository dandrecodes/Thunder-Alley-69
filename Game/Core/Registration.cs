namespace Bellflower;

// July 1969. DMV Appendix 1E specifies the 1963 black base for both classes.
// Prefixes approximate issue batches. Branch inventory and first registration
// dates varied, so these ranges guide new numbers, never invalidate an old one.
public static class Registration
{
    const string LastLetters="ABCDEFGHJKLMNPRSTUVWXYZ";
    public static bool Commercial(Model m)=>m.Shape is "truck" or "buck" or "panel" or "ute";

    public static string Prefixes(Model m)=>Commercial(m)
        ? m.Year<=1963 ? "ABCDEFGHJKLM" : "MNPQR"
        : m.Year switch {
            <=1963=>"ABCDEFGHIJKL", 1964=>"LMN", 1965=>"NOPQR",
            1966=>"RST", 1967=>"TUVW", 1968=>"VWX", _=>"XYZ"
        };

    public static bool Valid(Model m,string s)
    {
        if(Commercial(m))
            return s.Length==8 && s[1]==' ' && s[4]==' ' && s[0] is >= 'A' and <= 'Z' and not ('I' or 'O')
                && s[2] is >= '1' and <= '9' && char.IsAsciiDigit(s[3]) && s[5..].All(char.IsAsciiDigit);
        return s.Length==7 && s[3]==' ' && char.IsAsciiLetterUpper(s[0]) && char.IsAsciiLetterUpper(s[1])
            && LastLetters.Contains(s[2]) && s[4..].All(char.IsAsciiDigit)
            && s[..3] is not ("DPW" or "DPX" or "DPY" or "DPZ" or "VET" or "VTN" or "VTR" or "WWW" or "WXX" or "WYY" or "XXX" or "XYY" or "YYY" or "ZZZ");
    }

    public static HashSet<string> InUse(Career c)=>Vehicles(c).Concat(c.VisitingCars).Select(car=>car.Plate).ToHashSet();
    static IEnumerable<Car> Vehicles(Career c)=>c.Cars.Concat(c.Rivals.Select(r=>r.Car))
        .Concat(c.Guests.Values.Select(r=>r.Car))
        .Concat(c.Ads.Select(ad=>ad.Car).OfType<Car>());

    public static string Issue(Model m,Random rng,HashSet<string> taken)
    {
        var series=Prefixes(m);
        while(true) {
            char initial=series[rng.Next(series.Length)];
            string number=Commercial(m)
                ? $"{initial} {rng.Next(1,10)}{rng.Next(10)} {rng.Next(1000):D3}"
                : $"{initial}{(char)rng.Next('A','Z'+1)}{LastLetters[rng.Next(LastLetters.Length)]} {rng.Next(1000):D3}";
            if(Valid(m,number) && taken.Add(number))return number;
        }
    }

    // Older saves used passenger numbers on trucks and repeated catalogue
    // numbers. Keep the player's plate first. Do not change vehicle identity.
    public static void Restore(Career c)
    {
        var reserved=InUse(c);
        HashSet<string> seen=[];
        foreach(var car in Vehicles(c)) {
            if(Valid(car.Model,car.Plate) && seen.Add(car.Plate))continue;
            car.Plate=Issue(car.Model,new Random(car.Id.GetHashCode()),reserved);
        }
    }
}
