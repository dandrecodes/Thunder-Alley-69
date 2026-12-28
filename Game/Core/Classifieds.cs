namespace Bellflower;

// Point to the actual vehicle or shelf item. Never serialize a second copy.
public sealed class SaleAd
{
    public Guid Item { get; set; }
    public int Ask { get; set; }
    public int Posted { get; set; }
    public BuyerCall? Call { get; set; }
}

public sealed class BuyerCall
{
    public string Name { get; set; }="";
    public int Driver { get; set; }=-1;
    public int Offer { get; set; }
    public int Limit { get; set; }
    public int Appraisal { get; set; }
    public bool Countered { get; set; }
}

public sealed partial class Career
{
    public List<SaleAd> MyAds { get; set; }=[];
    public const int MaxAsk=99999;
    public SaleAd? AdFor(Guid item)=>MyAds.FirstOrDefault(a=>a.Item==item);
    public void Withdraw(Guid item)=>MyAds.RemoveAll(a=>a.Item==item);
    public int AdFee(Guid item)=>Cars.Any(c=>c.Id==item)?5:1;
    public int QuickPrice(Guid item)=>Cars.FirstOrDefault(c=>c.Id==item)?.SalePrice ??
        Shelf.FirstOrDefault(p=>p.Id==item)?.Value ?? 0;

    public string SaleIssue(Guid item)
    {
        var car=Cars.FirstOrDefault(c=>c.Id==item);
        if(car==null)return Shelf.Any(p=>p.Id==item)?"":"That item is no longer available.";
        if(Cars.Count<2 || car.Running && Running<2)return "Keep your last running car.";
        return "";
    }

    public string Advertise(Guid item,int ask)
    {
        var issue=SaleIssue(item);
        if(issue!="")return issue;
        if(ask is <1 or >MaxAsk)return "Choose a price between $1 and $99,999.";
        var ad=AdFor(item);
        if(ad==null) {
            int fee=AdFee(item);
            if(Cash<fee)return "You need more cash to place this ad.";
            Cash-=fee;
            ad=new SaleAd{Item=item};
            MyAds.Add(ad);
        } else if(ad.Ask==ask)return "That ad is already running.";
        ad.Ask=ask; ad.Posted=Day; ad.Call=null;
        return "";
    }

    public void RefreshAds()
    {
        MyAds.RemoveAll(a=>!Cars.Any(c=>c.Id==a.Item) && !Shelf.Any(p=>p.Id==a.Item));
        foreach(var ad in MyAds) {
            if(ad.Call is not {} call)continue;
            var car=Cars.FirstOrDefault(c=>c.Id==ad.Item);
            if(SaleIssue(ad.Item)!="" || call.Appraisal!=QuickPrice(ad.Item) ||
               call.Driver>=0 && car?.Running!=true)ad.Call=null;
        }
    }

    void UpdateCalls()
    {
        RefreshAds();
        var rng=new Random(unchecked(MarketSeed+Day*31337));
        foreach(var ad in MyAds) {
            if(ad.Call!=null || Day<=ad.Posted || SaleIssue(ad.Item)!="")continue;
            var car=Cars.FirstOrDefault(c=>c.Id==ad.Item);
            var part=Shelf.FirstOrDefault(p=>p.Id==ad.Item);
            int value=QuickPrice(ad.Item);
            bool popular=car!=null ? car.Running && (car.Model.Price>=1500 || car.Wins>0 ||
                car.Fitted.Values.Count(p=>p.Spec.Grade>0 && p.Health>.7)>=3) :
                Market.Special(part!.Spec) || part.Spec.Grade>=2;
            double premium=popular?.58:.40;
            int limit=(int)Math.Ceiling(value*(1+premium+rng.NextDouble()*.16));
            if(ad.Ask>limit*1.25 || ad.Ask>value*1.3 && rng.NextDouble()>(popular?.85:.48))continue;
            // A driver buys with trade-in funds. Rival.Cash is the separate parts budget.
            int driver=-1;
            if(car?.Running==true) {
                driver=Enumerable.Range(0,12)
                    .Where(i=>!Rivals[i].WaitingForRace && !MyAds.Any(a=>a.Call?.Driver==i))
                    .OrderBy(i=>Rivals[i].BoughtFromPlayer).ThenBy(_=>rng.Next()).FirstOrDefault(-1);
            }
            string[] locals=["Lou from Artesia","Pat from Lakewood","Joe from Downey","Nora from Norwalk","Ray from Long Beach"];
            ad.Call=new BuyerCall {
                Driver=driver,Name=driver>=0?Rivals[driver].Name:locals[rng.Next(locals.Length)],
                Appraisal=value,Limit=limit,
                Offer=Math.Min(limit,Math.Max(1,(int)(ad.Ask*(.82+rng.NextDouble()*.13))))
            };
        }
    }

    public string Counter(Guid item,int price)
    {
        RefreshAds();
        var ad=AdFor(item);
        if(ad?.Call is not {} call || call.Countered)return "No counteroffer available.";
        if(price<=call.Offer || price>ad.Ask)return "Counter between the offer and your asking price.";
        call.Offer=Math.Min(price,call.Limit);
        call.Countered=true;
        return "";
    }

    public string AcceptCall(Guid item)
    {
        RefreshAds();
        var ad=AdFor(item);
        if(ad?.Call is not {} call)return "That offer is no longer available.";
        var car=Cars.FirstOrDefault(c=>c.Id==item);
        var part=Shelf.FirstOrDefault(p=>p.Id==item);
        string name=car?.Model.Short??part!.Spec.Name;
        string issue=car!=null?Sell(car,call.Offer):Sell(part!,call.Offer);
        if(issue!="")return issue;
        if(call.Driver>=0) {
            var rival=Rivals[call.Driver];
            rival.Car=car!;
            rival.BoughtCarId=car!.Id;
            rival.WaitingForRace=true;
            rival.Upgrades=0;
            rival.LastTrade="";
        }
        Announce($"{call.Name} bought your {name} for ${call.Offer}.");
        RefreshAds();
        return "";
    }
}
