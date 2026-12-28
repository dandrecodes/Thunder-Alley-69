using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class Main
{
    int CallCount=>_game.MyAds.Count(ad=>ad.Call!=null);
    string SalesLabel=>CallCount switch {0=>"My ads",1=>"1 buyer call",_=>$"{CallCount} buyer calls"};
    int _saleTab,_price;
    Guid _selling;
    Guid[] SaleItems(int tab)=>tab switch {
        0=>_game.Cars.Select(c=>c.Id).ToArray(),
        1=>_game.Shelf.Select(p=>p.Id).ToArray(),
        _=>_game.MyAds.OrderByDescending(a=>a.Call!=null).Select(a=>a.Item).ToArray()
    };

    void Sales(Guid? item=null,int? tab=null)
    {
        _toast="";
        _game.RefreshAds();
        _saleTab=tab??(item.HasValue?(_game.Cars.Any(c=>c.Id==item)?0:1):
            _game.MyAds.Count>0?2:_game.Cars.Count==1 && _game.Shelf.Count>0?1:0);
        _selling=item??SaleItems(_saleTab).FirstOrDefault();
        var ad=_game.AdFor(_selling);
        var car=_game.Cars.FirstOrDefault(c=>c.Id==_selling);
        var part=_game.Shelf.FirstOrDefault(p=>p.Id==_selling);
        int value=_game.QuickPrice(_selling);
        _price=ad?.Ask??Math.Min(Career.MaxAsk,(int)Math.Ceiling(value*1.25));
        SetPage(Page.MyAds);
        if(part!=null)OpenTable(part.Spec,part,Money(value),false);
        else {
            var bay=Workshop(car??Owned);
            bay.Yaw=.91f;bay.Offset=.32f;bay.Framing=1.48f;bay.Update(0,true);
        }
    }

    void DrawMyAds()
    {
        CashTag();
        Fill(R(957,99,617,777),Coal,8,8);
        HeadingAt("Bellflower Ledger","My classifieds",989,120,542);
        int x=988;
        string[] tabs=["Cars","Shelf parts",$"Ads ({_game.MyAds.Count})"];
        for(int i=0;i<3;i++) {
            int n=i;
            Button(R(x+i*188,218,178,47),tabs[i],()=>Sales(tab:n),GroupKeys[i],active:i==_saleTab,size:20);
        }
        BackButton(Home,"Garage",x,805,178);
        Cmd(1176,805,177,"Ledger",Key.N,Ledger,size:20);
        Cmd(1364,805,181,"Sleep",Key.W,()=>Confirm("Next morning?","Sleep until 8:00 AM and check for buyer calls. Your ads stay in the Ledger until you sell or withdraw them.","Next morning",()=>{
            _game.NextDay();Save();Sales();
        }),size:20);
        var ids=SaleItems(_saleTab);
        if(ids.Length==0) {
            Paragraph(_saleTab==1?"Remove a part or buy a spare to put it on your shelf.":"Choose a car or shelf part to place an ad. Check for calls when the next Ledger arrives.",x,320,520,25,Cream,Body,5);
            return;
        }
        int index=Array.IndexOf(ids,_selling);
        ArrowButtons(1347,290,ids.Length,index,n=>Sales(ids[Wrap(index+n,ids.Length)],_saleTab),198);
        var car=_game.Cars.FirstOrDefault(c=>c.Id==_selling);
        var part=_game.Shelf.FirstOrDefault(p=>p.Id==_selling);
        var ad=_game.AdFor(_selling);
        var call=ad?.Call;
        string name=car?.Model.Title??part!.Spec.Name;
        string detail=car!=null?car.Plate+"   /   "+(car.Running?car.Badge:car.Issue):PartFit(part!.Spec)+"   /   "+part.Reading;
        string issue=_game.SaleIssue(_selling);
        int fee=ad==null?_game.AdFee(_selling):0;
        Text(call!=null?"BUYER ON THE LINE":ad!=null?"AD IN PRINT":"NEW AD",x,297,22,call!=null?Teal:Gold,Bold,340);
        Text(name,x,345,34,Cream,Bold,551);
        Text(detail,x,392,21,Faint,Medium,550);
        RuleAt(x,433,554);
        void Adjust(int delta)=>_price=Math.Clamp(_price+delta,call==null?1:call.Offer+1,call==null?Career.MaxAsk:ad!.Ask);
        void PriceRow() {
            int step=1;
            int jump=car==null?10:50;
            Shortcut(Key.A,()=>Adjust(-step));Shortcut(Key.D,()=>Adjust(step));
            Button(R(x,565,90,48),"−"+Money(jump),()=>Adjust(-jump),Key.Q,size:17);
            Button(R(x+98,565,90,48),"−"+Money(step),()=>Adjust(-step),Key.A,size:17);
            Centered(Money(_price),x+190,569,176,31,Cream,Bold);
            Button(R(x+368,565,90,48),"+"+Money(step),()=>Adjust(step),Key.D,size:17);
            Button(R(x+466,565,90,48),"+"+Money(jump),()=>Adjust(jump),Key.F,size:17);
        }
        void Update(string message) { Save();Sales(_selling,_saleTab);Tell(message); }
        if(call!=null) {
            Text(call.Name,x,450,28,Cream,Bold,350);
            Right("Asked "+Money(ad!.Ask),1342,453,202,21,Faint,Medium);
            Text((call.Countered?"Final offer   ":"Offer   ")+Money(call.Offer),x,490,28,Teal,Bold,550);
            if(!call.Countered && call.Offer<ad.Ask) {
                Text("Your counteroffer",x,530,20,Faint,Medium);
                PriceRow();
                Cmd(1271,635,274,"Counter",Key.C,_price>call.Offer?()=>{
                    if(Commit(_game.Counter(_selling,_price)))Sales(_selling,_saleTab);
                }:null);
            } else Paragraph(call.Driver>=0?"“I’ll bring it to the Orbit. Want to race it?”":"“That’s as high as I can go.”",x,543,544,23,Cream,Body,2);
            Cmd(x,635,273,"Accept "+Money(call.Offer),Key.E,()=>Confirm("Sell for "+Money(call.Offer)+"?",
                call.Name+" will take your "+name+(car==null?".":", including all installed parts."),"Close the deal",()=>{
                    if(!Commit(_game.AcceptCall(_selling)))return;
                    Home();
                    Tell(call.Driver>=0?call.Name+" bought your car. Meet at the Orbit to race.":"Sold to "+call.Name+" for "+Money(call.Offer)+".",6);
                }),true);
            Cmd(x,702,273,"Decline offer",Key.X,()=>{ad.Call=null;Update("Offer declined. Your ad is still running.");});
        } else {
            Text("Quick sale   "+Money(_game.QuickPrice(_selling)),x,452,22,Faint,Medium,298);
            Right(ad==null?"Ad fee   "+Money(fee):"Listed for "+Money(ad.Ask),1290,452,253,22,Gold,Medium);
            Text("Asking price",x,512,25,Cream,Bold,550);
            PriceRow();
            bool ready=issue=="" && _game.Cash>=fee && ad?.Ask!=_price;
            string action=ad==null?"Place ad for "+Money(fee):ad.Ask==_price?"Waiting for calls":"Change price";
            Cmd(x,635,ad==null?556:273,action,Key.E,ready?()=>{
                if(Commit(_game.Advertise(_selling,_price))) {
                    Sales(_selling,_saleTab);Tell("Ad placed. Check for calls after you sleep.");
                }
            }:null,ready);
            Paragraph(issue!=""?issue:_game.Cash<fee?"You need more cash to place this ad.":
                ad==null?"Keep the item until you accept an offer. Check for calls when you wake up.":
                "No calls yet. Try a lower price or wait another day.",x,703,544,21,Faint,Body,3);
        }
        if(ad!=null)Cmd(1271,call==null?635:702,274,"Withdraw ad",Key.R,()=>Confirm("Withdraw this ad?","You’ll keep the item. The listing fee won’t be refunded.","Withdraw",()=>{
            _game.Withdraw(_selling);Save();Sales(_selling);
        }));
    }
}
