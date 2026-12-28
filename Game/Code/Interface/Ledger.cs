using Godot;
using static Bellflower.Shop;
using static Bellflower.Market;
namespace Bellflower;
public partial class Main
{
    Source _source;
    Listing? _ad;
    int _sheet;
    int _diagnostic;
    Listing[] Listings(Source src)=>_game.Ads.Where(a=>a.Source==src&&!a.Sold).ToArray();
    void Ledger()
    {
        _source=Source.Paper;
        var ads=Listings(_source);
        if(_ad==null||!ads.Contains(_ad))_ad=ads.FirstOrDefault();
        _sheet=_ad==null?0:ads.TakeWhile(a=>a!=_ad).Count(a=>(a.Car!=null)==(_ad.Car!=null))
            /(_ad.Car!=null?CarsPerPage:PartsPerPage);
        SetPage(Page.Ledger);
        _sounds.Play(Cue.NewspaperPageTurn);
    }
    void LeavePaper(){if(_game.Active==null)Title();else Home();}
    void MarkAd(Listing ad)
    {
        ad.Circled=!ad.Circled;
        if(ad.Circled)ad.Expires=Math.Max(ad.Expires,_game.Day+2);
        if(ad.Circled&&ad.Owner<0)Tell("Circled for the next two editions.");
        Save();
    }
    void SleepUntilMorning()
    {
        Confirm("Call it a night?","Sleep until 8:00 AM. Circle any ads you want to keep before the next Ledger arrives.","Next morning",()=>{
            _game.NextDay();
            Save();
            if(_screen==Page.Ledger||_game.Active==null)Ledger();
            else if(_screen==Page.Garage)Home();
            else City();
            Tell("A new Ledger is here.");
        });
    }
    void Circle(Rect2 area,bool strong)
    {
        for(int pass=0;pass<2;pass++) {
            var color=Opacity(Pencil,strong?(pass==0?.95:.63):(pass==0?.65:.39));
            var pts=new Vector2[85];var center=area.GetCenter();
            for(int i=0;i<pts.Length;i++) {
                var a=i*2*Math.PI/80+.15*pass;
                double sin=Math.Sin(a),cos=Math.Cos(a);
                var xx=Math.CopySign(Math.Pow(Math.Abs(cos),.794),cos);
                var yy=Math.CopySign(Math.Pow(Math.Abs(sin),.791),sin);
                pts[i]=center+P(xx*(area.Size.X*.516+2.11*Math.Sin(a*7+pass*1.4)),yy*area.Size.Y*(.535+.0121*Math.Sin(a*6))+cos*4.39+pass*2.38);
            }
            DrawPolyline(pts,color,strong?3.6f:2.38f,true);
        }
    }
    void DrawLedger()
    {
        Photo("Ledger",Full);
        var all=Listings(Source.Paper);
        var cars=all.Where(a=>a.Car!=null).ToArray();
        var pieces=all.Where(a=>a.Part!=null).ToArray();
        var page=cars.Skip(_sheet*CarsPerPage).Take(CarsPerPage).ToArray();
        var parts=pieces.Skip(_sheet*PartsPerPage).Take(PartsPerPage).ToArray();
        int pages=Math.Max((cars.Length+CarsPerPage-1)/CarsPerPage,(pieces.Length+PartsPerPage-1)/PartsPerPage);
        var date=_game.EditionDate;
        static string Roman(int n)
        {
            string value="";
            foreach(var (q,t) in new[]{(100,"C"),(90,"XC"),(50,"L"),(40,"XL"),(10,"X"),(9,"IX"),(5,"V"),(4,"IV"),(1,"I")})
                while(n>=q){n-=q;value+=t;}
            return value;
        }
        Centered("Bellflower Ledger",377,14,774,101,Ink,Mast);
        Bar(365,47,79,Rule,2);Bar(1168,47,79,Rule,2);
        string[] paperLeft=["Local News","Sports","Markets"],paperRight=["Bellflower","California","10 Cents"];
        for(int i=0;i<3;i++) {
            Centered(paperLeft[i],234,50+i*24,126,16,Ink,News);
            Centered(paperRight[i],1178,50+i*24,106,16,Ink,News);
        }
        RuleAt(228,140,1063,Ink,3);RuleAt(228,145,1063,Ink,1);
        Text($"Vol. {Roman(66+Math.Min(99,date.Year-1969))}   No. {date.DayOfYear}",232,150,16,Ink,News,249);
        Centered(date.ToString("dddd, MMMM d, yyyy"),458,147,610,21,Ink,News);
        Right("12 Pages",1094,150,192,16,Ink,News);
        RuleAt(228,176,1063,Rule,2);
        Centered("Classifieds",228,171,1063,74,Ink,Italic);
        RuleAt(224,267,1075,Ink,4);RuleAt(224,274,1075,Ink,1);
        var columns=new[]{(X:224,W:322),(X:566,W:405),(X:990,W:309)};
        for(int j=0;j<3;j++){
            var c=columns[j];
            if(j>0)Bar(c.X-10,282,470,Ink,1.4);
            Centered(j<2?"For Sale — Automobiles":"Speed Parts",c.X,281,c.W,j==1?30:25,Ink,Italic);
            RuleAt(c.X,321,c.W,Ink,1.5); RuleAt(c.X,325,c.W,Ink,1);
        }
        List<(Rect2 Area,bool Strong)> markings=[];
        void Area(Listing a,Rect2 rect) {
            bool over=Hit(rect,a.Id.ToString(),()=>{if(_ad==a)Seller(a);else _ad=a;});
            if(over)Fill(rect,Opacity(ColorOf("a35c23"),.135f));
            if(a==_ad||a.Circled)markings.Add((rect.Grow(-4),a.Circled));
        }
        void Row(Listing a,Rect2 r,bool big) {
            Area(a,r);
            var m=a.Car!.Model;
            var x=r.Position.X+7;var width=r.Size.X-14;var y=r.Position.Y;
            string head=Cap($"{m.Year} {(m.Id=="210"?"Chevy":m.Make)} {m.Name}");
            if(big) {
                bool main=r.Size.Y>201;
                int titleSize=main?44:35;
                var captionTop=y+(main?183:158);
                Centered(head,x,y+5,width,titleSize,Ink,Bold);

                // Trim the studio backdrop while leaving room for the tallest pickups.
                var portrait=Art("Autos/"+m.Id);
                var crop=R(0,52,576,240);
                var imageTop=y+5+titleSize+6;
                var height=captionTop-imageTop-2;
                var imageWidth=height*crop.Size.X/crop.Size.Y;
                var imageArea=R(x+(width-imageWidth)/2,imageTop,imageWidth,height);
                DrawTextureRectRegion(portrait,imageArea,crop,Opacity(Ink,.85));
                DrawTextureRectRegion(portrait,imageArea,crop,new Color(.91f,.856f,.798f,.82f));
                if(main) {
                    Centered(a.Pitch,x,captionTop,width,24,Ink,News);
                    Centered($"{a.Location}.  {Money(a.Price)}",x,y+215,width,27,Ink,News);
                } else Centered(m.Engine.Short+".   "+Money(a.Price),x,captionTop,width,21,Ink,News);
            } else {
                int fontSize=(int)Math.Min(22,r.Size.Y*.36f);
                if(Width(head,fontSize,Bold)>width-60)head=Cap(m.Short);
                Text(head,x,y+4,fontSize,Ink,Bold,width-60);
                Right(Money(a.Price),x+width-60,y+4,60,fontSize,Ink,Bold);
                Text(a.Pitch,x,y+fontSize+5,(int)Math.Min(16,r.Size.Y*.31),Ink,News,width);
            }
            RuleAt(r.Position.X,r.End.Y,r.Size.X,Rule,1);
        }
        void Column(int col,int start,int count,double heroHeight)
        {
            var c=columns[col];
            int n=Math.Min(count,Math.Max(0,page.Length-start));
            if(page.Length>(col==0?1:0))Row(page[col==0?1:0],R(c.X,330,c.W,heroHeight),true);
            else Centered("Space available",c.X,423,c.W,23,Rule,Italic);
            double y=330+heroHeight;
            double step=(748-y)/Math.Max(count,1);
            for(int k=0;k<n;k++)Row(page[start+k],R(c.X,y+step*k,c.W,step),false);
        }
        Column(0,2,3,198);Column(1,5,3,255);
        for(int i=0;i<parts.Length;i++){
            Listing a=parts[i];var p=a.Part!.Spec;
            var r=R(990,330+i*59.52,309,59.52);
            Area(a,r);
            Text(Cap(p.Name),996,r.Position.Y+3,i==0?26:22,Ink,Bold,227);
            Right(Money(a.Price),1234,r.Position.Y+3,60,24,Ink,Bold);
            Text(PartFit(p),996,r.Position.Y+33,15,Ink,News,296);
            RuleAt(991,r.End.Y,308,Rule,1);
        }
        foreach(var (r,strong) in markings)Circle(r,strong);
        RuleAt(222,760,1081,Ink,2);
        void Footer(int x,string heading,string one,string two,int width,Action act)
        {
            if(Hit(R(x,763,width,92),heading,act))Fill(R(x,763,width,92),Opacity(Pencil,.1));
            Text(heading,x+9,768,22,Ink,Italic,width-16);
            Text(one,x+9,800,15,Ink,News,width-16);Text(two,x+9,824,15,Ink,News,width-16);
        }
        Footer(222,"Help Wanted","Fit parts at the speed shop.",$"One shift pays {Money(_game.JobPay)}.",331,StartShift);
        Bar(557,765,84,Ink);
        Footer(562,"Swap Meet","Fairgrounds. Sat. and Sun.","Used parts. Bring cash.",387,()=>Market(Source.Swap));
        Bar(956,765,84,Ink);
        Footer(961,"Auto Wrecking","Project cars and spares.","Alameda yard. Open daily.",341,()=>Market(Source.Yard));
        RuleAt(222,853,1081,Ink,1.6);
        CashTag(false);
        if(_game.Active!=null)Cmd(1341,538,233,SalesLabel,Key.G,()=>Sales(),size:20);
        if(_ad!=null) {
            Cmd(1341,707,233,"Call seller",Key.E,()=>Seller(_ad),true);
            Cmd(1341,765,233,_ad.Circled?"Erase circle":"Circle ad",Key.C,()=>MarkAd(_ad));
        }
        void TurnPage(int n,bool last=false) {
            if(pages>1)_sounds.Play(Cue.NewspaperPageTurn);
            _sheet=Wrap(_sheet+n,pages);
            var ads=cars.Skip(_sheet*CarsPerPage).Take(CarsPerPage)
                .Concat(pieces.Skip(_sheet*PartsPerPage).Take(PartsPerPage));
            _ad=last?ads.Last():ads.First();
        }
        void Move(int n) {
            var visible=page.Concat(parts).ToArray();
            if(visible.Length==0)return;
            int index=Array.IndexOf(visible,_ad)+n;
            if(index<0 || index>=visible.Length)TurnPage(n,n<0);
            else _ad=visible[index];
        }
        _turn=Move;Shortcut(Key.Up,()=>Move(-1));Shortcut(Key.Down,()=>Move(1));
        if(pages>1) {
            Fill(R(1341,602,233,89),Panel,6,4);
            Centered("PgUp  /  PgDn",1344,611,228,19,Cream,Medium);
            ArrowButtons(1344,646,pages,_sheet,n=>TurnPage(n),228);
        }
        BackButton(LeavePaper,_game.Active==null?"Title":"Garage",1341,823,233);
        if(_game.Active!=null)Shortcut(Key.M,City);
        Shortcut(Key.W,StartShift);
    }
    void Market(Source src)
    {
        if(src==Source.Trunk)_garageOffer=false;
        if(src==Source.Swap&&!_game.Weekend){Tell("The fairgrounds open on Saturday and Sunday.");return;}
        if(src is Source.Swap or Source.Yard && Depart(src==Source.Yard?Place.Yard:Place.Fair,()=>Market(src)))return;
        _source=src;
        var list=Listings(src);if(_ad==null||!list.Contains(_ad))_ad=list.FirstOrDefault();
        SetPage(Page.Market);
    }
    void MarketBack()
    {
        if(_source==Source.Paper)Ledger();
        else if(_source==Source.Trunk)ReturnFromOffer();
        else Market(_source);
    }
    void DrawMarket()
    {
        bool swap=_source==Source.Swap, offer=_source==Source.Trunk;
        Fill(Full,Opacity(Dark,.924f));
        var list=Listings(_source);
        HeadingAt(offer?"Orbit Drive-In":swap?"Weekend swap meet":"Alameda Auto Wrecking",offer?"Drive-in parts":swap?"At the fairgrounds":"The salvage yard",110);
        CashTag(false);
        int page=Math.Max(0,Array.IndexOf(list,_ad))/10;
        int shown=Math.Min(10,list.Length-page*10);
        for(int i=0;i<shown;i++) {
            var a=list[page*10+i];var rect=R(109,161+i*63,844,57);
            bool hot=Hit(rect,a.Id.ToString(),()=>{if(_ad==a)Seller(a);else _ad=a;});
            Fill(rect,a==_ad?Active:hot?Over:ButtonColor,4);
            Text(a.Short,130,rect.Position.Y+11,26,Cream,Bold,459);
            Text(a.Detail,604,rect.Position.Y+14,21,Faint,Medium,229);
            Right(Money(a.Price),836,rect.Position.Y+9,92,27,Gold,Bold);
        }
        if(list.Length==0)Text("All sold. Try the next edition of the Ledger.",118,191,25,Cream,Body);
        else if(_ad is {} ad) {
            _turn=n=>_ad=list[Wrap(Array.IndexOf(list,_ad)+n,list.Length)];
            if(offer)Text("SELLER",1027,161,20,Faint,Bold);
            Text(offer?ad.Seller:ad.Location,1022,193,46,Gold,Script,472);
            Paragraph($"“{ad.Pitch}”",1027,285,436,28,Cream,Medium);
            Text(ad.Name,1027,428,31,Cream,Bold,430);
            var (reading,subject)=ad.ConditionReport();
            Text(reading,1027,477,24,ConditionInk(subject),Medium,423);
            if(ad.Part!=null&&_game.Active!=null)FitNote(ad.Part.Spec,1027,531,432);
            Button(R(1026,704,431,63),"Inspect",()=>Seller(ad),Key.E,true);
        }
        if(_source==Source.Yard)
            Button(R(1026,800,431,63),"Walk the yard   /   Experimental",WalkYard,Key.W,list.Length==0,id:"Walk the yard",dark:true);
        BackButton(offer?ReturnFromOffer:_game.Active==null?Ledger:City,offer?"Drive-in":_game.Active==null?"Newspaper":"Map",110,819,222);
    }
    void Seller(Listing ad)
    {
        _ad=ad;_source=ad.Source;_diagnostic=0;
        if(ad.Car!=null){
            var bay=Workshop(ad.Car);
            bay.Yaw=.936f;bay.Offset=.317f;bay.Framing=1.552f;
            bay.Update(0,true);
            SetPage(Page.Seller);
        } else {
            SetPage(Page.Seller);
            OpenTable(ad.Part!.Spec,ad.Part,Money(ad.Price),ad.Source!=Source.Paper);
        }
    }
    string PartFit(Spec s)
    {
        if(s.Slot==Slot.Cleaner)return "Universal fit";
        var active=_game.Active;
        if(active?.FitIssue(s)=="")return "Fits your "+active.Model.Short;
        var other=_game.Cars.FirstOrDefault(c=>c!=active && c.FitIssue(s)=="");
        if(other!=null)return "Fits your "+other.Model.Short;
        string fit=s.Slot switch {
            Slot.Pistons=>Catalogue.Engines[s.Fit].Label,
            Slot.Carb=>s.Fit+"-barrel intake",
            Slot.Block or Slot.Clutch=>s.Fit+" bellhousing",
            _=>s.Mates
        };
        return Special(s)?"Rare   /   "+fit:fit;
    }
    void FitNote(Spec s,double x,double y,double w)
    {
        string problem=Owned.FitIssue(s);
        Text(problem==""?"Fits your "+Owned.Model.Name:problem,x,y,23,problem==""?Teal:Gold,Medium,w);
    }
    void DrawSeller()
    {
        var ad=_ad!;
        bool car=ad.Car!=null;
        bool tested=ad.Part?.Check==Check.Tested||ad.Car?.Fitted.Values.All(p=>p.Check==Check.Tested)==true;
        bool looked=tested||ad.Part?.Check==Check.Visual||ad.Car?.Fitted.Values.Any(p=>p.Check==Check.Visual)==true;
        if(!car)TableKeys();
        Fade(R(873,0,727,900),true,0,.93);
        Fill(R(1068,22,506,856),Coal,8,10);
        Plaque(ad.Name,(ad.Source==Source.Paper?ad.Phone+"   /   ":"")+ad.Location,w:Math.Min(910,Math.Max(404,Width(ad.Name,32,Bold)+72)));
        Fill(R(27,133,197,44),Panel,4);
        Centered("Cash   "+Money(_game.Cash),33,141,185,22,Cream,Medium);
        Fill(R(236,133,143,44),Panel,4);
        Centered(_game.Time,240,141,135,22,Gold,Medium);
        Text(Cap(ad.Seller),1100,56,23,Amber,Bold,272);
        Right(Money(ad.Price),1379,46,162,39,Cream,Bold);
        Paragraph($"“{ad.Pitch}”",1099,110,436,25,Cream,Medium,2);
        RuleAt(1100,185,439);
        var report=ad.Car?.Fitted.Values.OrderBy(p=>!p.Visible).ThenBy(p=>p.Health).ToArray();
        if(car) {
            var vehicle=ad.Car!;
            Text(vehicle.Badge,1100,206,28,Cream,Bold,438);
            Text($"{vehicle.Odometer:N0} mi     /     {vehicle.Plate}     /     {vehicle.Model.Axle:0.00} rear",1100,250,21,Faint,Medium,438);
            if(looked&&report!=null) {
                int pages=(report.Length+5)/6;_diagnostic=Wrap(_diagnostic,pages);
                Text(tested?"TEST RESULTS":"VISUAL CHECK",1100,309,21,Gold,Bold,212);
                ArrowButtons(1354,300,pages,_diagnostic,n=>_diagnostic=Wrap(_diagnostic+n,pages));
                int i=0;
                foreach(var p in report.Skip(_diagnostic*6).Take(6)) {
                    double y=350+i++*38;
                    Text(p.Slot.Label(),1101,y,21,Cream,Medium,247);Right(p.Reading,1352,y,184,21,ConditionInk(p),Medium);
                    RuleAt(1101,y+31,436);
                }
            } else Paragraph("Check the visible parts first. A full test can reveal trouble inside the engine and gearbox.",1100,333,419,23,Faint,Body,4);
            Cmd(28,824,214,_garage!.Hood?"Close hood":"Open hood",Key.H,()=>_garage.Hood=!_garage.Hood);
            Cmd(252,824,224,_garage.Door?"Close door":"Open door",Key.D,()=>_garage.Door=!_garage.Door);
            Cmd(487,824,215,_garage.Trunk?"Close trunk":"Open trunk",Key.T,()=>_garage.Trunk=!_garage.Trunk);
        } else {
            var part=ad.Part!;
            Text(part.Spec.Name,1100,206,29,Cream,Bold,427);
            Text(part.Slot==Slot.Pistons?Catalogue.Engines[part.Spec.Fit].Label:part.Spec.Mates,1100,246,22,Faint,Medium,425);
            Paragraph(part.Spec.Details,1100,295,428,21,Cream,Body,3);
            Text(part.Reading,1100,403,28,ConditionInk(part),Bold,431);
            if(part.Visible)Paragraph(part.Health<.46?part.Slot.Fault()+".":"No major faults found.",1100,446,433,21,Faint,Body,2);
            if(_game.Active!=null) {
                if(Owned.FitIssue(part.Spec)=="")Text("Fits your "+Owned.Model.Short,1100,527,21,Teal,Medium,433);
                else Text("Doesn’t fit your "+Owned.Model.Short,1100,527,21,Gold,Medium,433);
                var other=_game.Cars.FirstOrDefault(c=>c!=Owned && c.FitIssue(part.Spec)=="");
                if(other!=null)Text("Fits your "+other.Model.Short,1100,560,21,Teal,Medium,433);
                Plaque("On your car",Owned.Fitted.GetValueOrDefault(part.Slot)?.Spec.Name??"Empty",28,785,525);
            }
        }
        void Inspect(bool full) {
            if(full&&_game.Cash<5){Tell("A full test costs $5.");return;}
            if(full)_game.Cash-=5;
            var light=_game.CurrentLight;
            _game.Spend(full?30:10);
            ad.Inspect(full);_diagnostic=0;Save();
            if(car) {
                _garage!.Auto.RefreshWear();
                _garage.Hood=true;
            } else if(_table!=null&&light!=_game.CurrentLight&&ad.Source!=Source.Paper) {
                var (yaw,elevation,zoom)=(_table.Yaw,_table.Elevation,_table.Zoom);
                OpenTable(ad.Part!.Spec,ad.Part,Money(ad.Price),true);
                (_table.Yaw,_table.Elevation,_table.Zoom)=(yaw,elevation,zoom);
            } else _table?.Piece.RefreshWear();
        }
        void Offer(){var message=ad.Negotiate();_table?.Price(Money(ad.Price));if(Save())Tell(message);}
        void Purchase()
        {
            if(!Commit(_game.Buy(ad)))return;
            _ad=null;
            if(car) {
                Home();Tell("The keys are yours. Check the workbench before your first run.",4.5);
            } else {
                if(_game.Active==null)Ledger();
                else if(Owned.FitIssue(ad.Part!.Spec)=="")Bench(ad.Part.Slot);
                else Home();
                Tell("On your shelf. "+ad.Name+".");
            }
        }
        Button(R(1099,604,210,53),looked?"Checked":"Inspect   /   10 min",looked?null:()=>Inspect(false),Key.I,size:20);
        Button(R(1320,604,218,53),tested?"Tested":"Test $5   /   30 min",tested?null:()=>Inspect(true),Key.F,size:20);
        Button(R(1099,669,439,53),ad.Haggled?"Final price   "+Money(ad.Price):"Make an offer",ad.Haggled?null:Offer,Key.O);
        string cost=ad.Price>_game.Cash?$"Short by {Money(ad.Price-_game.Cash)}":$"Buy for {Money(ad.Price)}    /    {Career.Duration(Career.PickupMinutes(ad))}";
        Button(R(1099,734,439,56),cost,ad.Price>_game.Cash?null:Purchase,Key.E,ad.Price<=_game.Cash);
        BackButton(MarketBack,"Pass",1099,806,439);
    }
}
