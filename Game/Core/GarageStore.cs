using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bellflower;

public sealed class GarageStore
{
    static readonly JsonSerializerOptions Json = new() {
        Converters={new JsonStringEnumConverter(allowIntegerValues:false)}, RespectNullableAnnotations=true,
        DefaultIgnoreCondition=JsonIgnoreCondition.WhenWritingNull, IgnoreReadOnlyProperties=true,
        MaxDepth=32, WriteIndented=false
    };
    public string FileName { get; }
    public string Backup => FileName+".bak";
    public bool Exists => File.Exists(FileName) || File.Exists(Backup);
    public string Notice { get; private set; }="";
    bool _preserveBackup;
    public GarageStore(string fileName) => FileName=fileName;

    public static void Validate(Career c)
    {
        if(c.Version!=Career.Format) throw new InvalidDataException("Unknown save version.");
        if(c.ClockSeconds is < Career.Wake*60 or > Career.LastCall*60)throw new InvalidDataException("Invalid garage clock.");
        if(c.GarageWater is {} water && (!Catalogue.Models.ContainsKey(water.ModelId) ||
            water.Age is <0 or >=WashWater.Lifetime || water.DripTime<0 || water.DripTime>water.Age))
            throw new InvalidDataException("Invalid wash history.");
        if (c.Day<0 || c.Day>2000000 || c.Cash<0 || c.Rivals.Count!=13 || c.Standings.Length!=3 || c.Standings.Any(n=>n is <0 or >4))
            throw new InvalidDataException("Incomplete career.");
        if (c.Cars.Count>0 && c.Active==null || c.Cars.Count==0 && !c.Ads.Any(a=>a.Car!=null))
            throw new InvalidDataException("No car to display.");
        if (c.Options.Weather is <0 or >2 || c.Options.Quality is <0 or >2 || c.Options.Volume is <0 or >100 || !Enum.IsDefined(c.Options.Shifts))
            throw new InvalidDataException("Invalid settings.");
        if (c.Slips.Any(s=>s==null || !Enum.IsDefined(s.Kind) || !Enum.IsDefined(s.Route) || !Enum.IsDefined(s.Light)) ||
            c.News.Any(n=>n==null) || c.Learned.Any(s=>!Enum.IsDefined(s)))
            throw new InvalidDataException("Invalid logbook.");
        HashSet<Guid> ids=[];
        void Unique(Guid id) {
            if (!ids.Add(id) || id==Guid.Empty) throw new InvalidDataException("Duplicate item.");
        }
        void Inspect(Part p) {
            Unique(p.Id);
            if (!Catalogue.Parts.ContainsKey(p.Code) || p.Damage<0 || p.Wear<0 || p.Miles<0 ||
                p.SinceService<0 || p.Rebuilds<0 || !Enum.IsDefined(p.Check))
                throw new InvalidDataException("Invalid part.");
            if (p.Attached.Count==0) return;
            if (p.Slot!=Slot.Block) throw new InvalidDataException("Loose parts must be on the shelf.");
            HashSet<Slot> occupied=[];
            foreach(var sub in p.Attached) {
                Inspect(sub);
                if (!sub.Slot.OnEngine() || sub.Slot==Slot.Block || !occupied.Add(sub.Slot))
                    throw new InvalidDataException("Invalid engine assembly.");
            }
        }
        static bool Paint(string value) => value.Length==6 && value.All(Uri.IsHexDigit);
        void CheckCar(Car car) {
            Unique(car.Id);
            if (!Catalogue.Models.ContainsKey(car.ModelId) || !car.Fitted.ContainsKey(Slot.Block))
                throw new InvalidDataException("Missing car data.");
            if (car.Panels?.Levels is not {} levels || levels.Length!=BodyDamage.Zones.Length ||
                levels.Any(x=>!double.IsFinite(x)||x is <0 or >1))throw new InvalidDataException("Invalid body damage.");
            if (car.Livery<0 || car.Livery>(car.ModelId=="210"?5:4) || !Paint(car.Finish) || !Paint(car.Roof) || !Paint(car.Trim)
                || car.Tune is not { Idle: >0, Shift: >0, Pressure: >0, Launch: >0 })
                throw new InvalidDataException("Invalid paint or tune.");
            foreach(var (slot,p) in car.Fitted) {
                Inspect(p);
                if (p.Slot!=slot || p.Attached.Count!=0) throw new InvalidDataException("Invalid installed part.");
            }
            foreach (var p in car.Fitted.Values)
                if (car.FitIssue(p.Spec)!="") throw new InvalidDataException("Incompatible part.");
        }
        foreach (var car in c.Cars) CheckCar(car);
        if(c.Salvage is {} yard) {
            if(yard.Day!=c.Day || yard.Cars.Count!=SalvageLot.Capacity)
                throw new InvalidDataException("Invalid salvage yard.");
            foreach(var donor in yard.Cars) {
                CheckCar(donor);
                if(donor.Fitted.ContainsKey(Slot.Cleaner) && !donor.Fitted.ContainsKey(Slot.Carb))
                    throw new InvalidDataException("Missing carburetor on a donor car.");
            }
        }
        foreach (var p in c.Shelf) Inspect(p);
        for (int i=0;i<c.Rivals.Count;i++) {
            var rival=c.Rivals[i];
            if (rival.Club!=i/4 || rival.Rank!=i%4 || rival.Upgrades is <0 or >6 ||
                !Enum.IsDefined(rival.Route) || string.IsNullOrWhiteSpace(rival.Name))
                throw new InvalidDataException("Invalid rival.");
            CheckCar(rival.Car);
        }
        if(c.OrbitVisits<0)throw new InvalidDataException("Invalid drive-in visit count.");
        foreach(var (model,guest) in c.Guests) {
            var profile=OrbitGuest.All.FirstOrDefault(g=>g.Model==model);
            if(profile==null||guest.Car.ModelId!=model||guest.Club!=-1||guest.Rank!=profile.Rank||
                guest.Pink||guest.WaitingForRace||guest.Meetings<1||guest.Name!=profile.Name||guest.Route!=profile.Route)
                throw new InvalidDataException("Invalid drive-in guest.");
            CheckCar(guest.Car);
        }
        var advertised=new HashSet<Guid>();
        var callers=new HashSet<int>();
        foreach(var sale in c.MyAds) {
            if(sale==null || !advertised.Add(sale.Item) || c.QuickPrice(sale.Item)==0 ||
               sale.Ask is <1 or >Career.MaxAsk || sale.Posted<0 || sale.Posted>c.Day)
                throw new InvalidDataException("Invalid classified ad.");
            if(sale.Call is {} call && (call.Driver is <-1 or >=12 || call.Offer<1 ||
               call.Offer>sale.Ask || call.Offer>call.Limit || string.IsNullOrWhiteSpace(call.Name) ||
               call.Driver>=0 && (!callers.Add(call.Driver) || !c.Cars.Any(car=>car.Id==sale.Item))))
                throw new InvalidDataException("Invalid buyer.");
        }
        foreach (var ad in c.Ads) {
            Unique(ad.Id);
            if (ad.Owner< -1 || ad.Owner>=c.Rivals.Count || ad.Price<0 || ad.Floor<0 || !Enum.IsDefined(ad.Source)
                || ad.Car!=null && ad.Part!=null)
                throw new InvalidDataException("Invalid seller or price.");
            if (ad.Car!=null) CheckCar(ad.Car);
            else if(ad.Part!=null) Inspect(ad.Part);
            else throw new InvalidDataException("Missing listing.");
        }
    }
    static void Upgrade(Career c)
    {
        if(c.Version!=1)return;
        // Only re-identify parts fitted to the truck. Inventory still fits
        // its original cars. Preserve tune, wear, identity, finish and price.
        void Truck(Car car) {
            if(car.ModelId!="f100")return;
            foreach(var p in car.Fitted.Values) {
                if(!Catalogue.Parts.TryGetValue(p.Code,out var spec)||spec.Fit!="Ford compact")continue;
                p.Code=(spec with {Fit=Model.FordPickup}).Id;
            }
        }
        foreach(var car in c.Cars)Truck(car);
        foreach(var ad in c.Ads)if(ad.Car is {} car)Truck(car);
        foreach(var rival in c.Rivals)Truck(rival.Car);
        c.Version=2;
    }
    public Career? Load()
    {
        Notice="";
        foreach(var file in new[]{FileName, Backup}) {
            if (!File.Exists(file)) continue;
            try {
                var c=JsonSerializer.Deserialize<Career>(File.ReadAllBytes(file),Json) ?? throw new InvalidDataException();
                Upgrade(c);
                Validate(c);
                Registration.Restore(c);
                Market.RestoreDistinctPitches(c);
                _preserveBackup=file==Backup;
                if(_preserveBackup) Notice="Recovered the previous save.";
                return c;
            } catch(Exception ex) when (ex is IOException or JsonException or InvalidDataException or KeyNotFoundException or NullReferenceException or UnauthorizedAccessException or ArgumentException) {
                Notice="Couldn’t read this career. The original save is still on disk.";
            }
        }
        return null;
    }
    public void Write(Career career)
    {
        Validate(career);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(FileName))!);
        var tmp=FileName+".tmp";
        using (FileStream stream=new(tmp,FileMode.Create,FileAccess.Write,FileShare.None)) {
            JsonSerializer.Serialize(stream,career,Json);
            stream.Flush(true);
        }
        if (File.Exists(FileName) && !_preserveBackup) File.Replace(tmp,FileName,Backup);
        else File.Move(tmp,FileName,true);
        _preserveBackup=false;
        Notice="";
    }
    public void Archive()
    {
        var folder=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(FileName))!,"History");
        Directory.CreateDirectory(folder);
        foreach(var path in new[]{FileName,Backup}) if(File.Exists(path))
            File.Copy(path,Path.Combine(folder,DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-ffff")+"-"+Path.GetFileName(path)));
    }
}
