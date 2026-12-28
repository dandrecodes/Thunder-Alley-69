using Godot;
namespace Bellflower;
public partial class Main
{
    void PartsChecks()
    {
        _game.Opened=true;_game.Buy(_game.Ads[0]);
        Home();
        KeyShot(Key.V);KeyShot(Key.Key5);
        KeyShot(Key.E,"Offer-Inspect",22);KeyShot(Key.I,"Offer-Look");
        KeyShot(Key.F,"Offer-Test");
        KeyShot(Key.O,"Offer-Price");
        KeyShot(Key.E);
        Step("",()=>Expect(_screen==Page.Bench&&_game.Shelf.Count==1,"Could not inspect and buy a private offer"));
        KeyShot(Key.Z,"Offer-Bench",16);KeyShot(Key.Escape);
        KeyShot(Key.S);KeyShot(Key.Z,"Offer-Shop");KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Store,"Speed shop view"));
        KeyShot(Key.Escape);KeyShot(Key.Escape);KeyShot(Key.V);KeyShot(Key.D,"Offer-Cart");
        Step("",()=>Expect(_screen==Page.Garage&&_garage!.AtWall,"Recent purchases in the workshop"));
        foreach(var slot in Components.All) {
            var part=Owned[slot];
            var ad=new Listing{Part=part,Price=part.Value,Seller="Tim",Location="Fairgrounds",Source=Source.Swap,Pitch="I took it off my Chevy last month."};
            Step("Parts-"+slot,()=>{_slot=slot;Seller(ad);},9);
        }
        var special=Catalogue.Parts.Values.Where(s=>s.Slot switch {
            Slot.Carb=>s.Key is "v600" or "dual" or "tri",
            Slot.Wheels=>true,Slot.Intake=>s.Key=="blower",Slot.Headers=>s.Grade==1,
            Slot.Tires=>true,Slot.Clutch=>s.Key is "race" or "fluid",
            Slot.Bars=>s.Grade>0,Slot.Pistons=>s.Grade==2,Slot.Brakes=>s.Grade==2,_=>false
        }).DistinctBy(s=>(s.Slot,s.Key));
        foreach(var spec in special)Step("Ordered-"+spec.Slot+"-"+spec.Key,()=>{_slot=spec.Slot;InspectPart(spec,null);},8);
        if(_args.Contains("--compare")) {
            foreach(var slot in new[]{Slot.Block,Slot.Carb,Slot.Heads,Slot.Pistons,Slot.Plugs,Slot.Gearbox}) {
                foreach(int wear in new[]{0,78}) {
                    var sample=Part.Create(Owned[slot].Spec,.01*wear,builtYear:Owned.Model.Year);
                    var rng=new Random(128+(int)slot);
                    foreach(var part in sample.Attached.Prepend(sample)) {
                        var bytes=new byte[16];
                        rng.NextBytes(bytes);
                        part.Id=new Guid(bytes);
                        part.Miles=wear==0?0:54720;
                    }
                    Step($"Compare-{slot}-{wear:00}",()=>{_slot=slot;InspectPart(sample.Spec,sample);},8);
                }
            }
        }
        Step("",()=>{
            CloseTable();Home();
            GD.Print("TEST All 22 slots and "+special.Count()+" variants loaded for inspection");
        });
    }
}
