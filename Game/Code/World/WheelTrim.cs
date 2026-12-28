namespace Bellflower;

// Mesh names in Wheel.glb. Worn parts keep their own style when another car
// takes them off the shelf. The caps come off before the first lug is loosened.
static class WheelTrim
{
    static readonly string[] Covers=["Steel","FullCover"], Sports=["Steel","SportCover"], FordSports=["StyledFord","StyledCap"], FordBare=["StyledFord"],
        Rally=["Rally","RallyCap"], RallyBare=["Rally"],
        Spinners=["Steel","FullCover","Spinner"], Wire=["WireWheel","WireCap"],
        Steel=["Steel","Hubcap"], Truck=["Steel","TruckCap"], Mag=["Mag"], Uncovered=["Steel"], Spokes=["WireWheel"],
        White=["Rubber","WhiteRing"], Thin=["Rubber","NarrowWhite"], Red=["Rubber","Redline"],
        Slick=["Slick"], Black=["Rubber"];

    public static string[] Rims(Spec? part,bool uncovered=false)
    {
        if(part==null) return [];
        if(part.Key=="mag")return Mag;
        // The factory styled wheels are one piece. Only the center cap pops off.
        bool styled=part.Key=="sports"&&part.Fit=="Ford compact";
        bool rally=part.Key=="sports"&&part.Fit.StartsWith("Chevy ",StringComparison.Ordinal);
        if(uncovered&&styled)return FordBare;
        if(uncovered&&rally)return RallyBare;
        if(uncovered)return part.Key=="wire"?Spokes:Uncovered;
        return part.Key switch {
            "covers"=>Covers,"sports"=>styled?FordSports:rally?Rally:Sports,"spinner"=>Spinners,"wire"=>Wire,
            "steel" when part.Fit==Model.FordPickup=>Truck,_=>Steel
        };
    }
    public static string[] Rubber(Spec? part,bool rear=true) => part?.Key switch {
        null=>[],"white"=>White,"thin"=>Thin,"red"=>Red,"slick" when rear=>Slick,_=>Black
    };
    public static double Width(Spec? part,bool rear) => Width(part?.Grade??0,rear);
    public static double Width(int grade,bool rear) => grade switch {
        2 when rear=>1.27,1=>1.11,_=>1
    };
    // Distance from the centreline to the contact patch, in metres.
    public static double TrackOffset(Model model,bool rear,double thickness)
    {
        double half=model.Width*.0127;
        double track=model.Id switch {
            "210"=>rear?.745:.737, "mustang"=>.711,"falcon" or "ranchero"=>.708,"charger"=>.758,
            "f100"=>rear?.757:.762, "tbird"=>rear?.688:.746, "merc" or "old88"=>half-(rear?.238:.181),
            _=>half-(model.Year<1965?.174:.158) };
        return track-(thickness-1)*.06;
    }
}
