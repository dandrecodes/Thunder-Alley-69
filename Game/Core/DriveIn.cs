namespace Bellflower;

// A conversation is a quote. Only the race result changes the career.
public sealed class DriveIn(Career game)
{
    int Visit=>Math.Max(0,game.OrbitVisits-1);
    Random Deck(int salt)=>new(unchecked(game.MarketSeed*397+salt));
    public static bool IsGuest(int id)=>id>=OrbitGuest.First;
    public static int Style(int id)=>IsGuest(id)?OrbitGuest.At(id).Style:id;

    // Deal one guest from each part of the catalogue. Each shuffled group
    // makes a complete circuit before repeating. No gameplay RNG is consumed.
    int[] GuestLineup(int visit)
    {
        var taken=game.Rivals.Select(r=>r.Car.ModelId).ToHashSet();
        if(game.Active!=null)taken.Add(game.Active.ModelId);
        var guests=new List<int>();
        var random=Deck(806);
        int first=OrbitGuest.First;
        foreach(var group in OrbitGuest.Groups) {
            var ids=Enumerable.Range(first,group.Length).Where(i=>!taken.Contains(OrbitGuest.At(i).Model)).ToArray();
            // Repeated car sales can put almost a whole group in club
            // hands. Rotate the remaining visitors together in that case.
            if(ids.Length<2) {
                var pool=Enumerable.Range(OrbitGuest.First,OrbitGuest.All.Length)
                    .Where(i=>!taken.Contains(OrbitGuest.At(i).Model)).ToArray();
                random.Shuffle(pool);
                return Enumerable.Range(0,3).Select(i=>pool[(int)((3L*visit+i)%pool.Length)]).ToArray();
            }
            random.Shuffle(ids);
            // Shuffle each new circuit independently, without dealing the
            // previous circuit's last driver first. Never change its last
            // position, so a reload only needs to reconstruct two circuits.
            int cycle=visit/ids.Length;
            if(cycle>0&&ids.Length>2) {
                var previous=(int[])ids.Clone();
                Random ShuffleFor(int round)=>Deck(unchecked(3181+first*619+round*839));
                if(cycle>1)ShuffleFor(cycle-1).Shuffle(previous);
                ShuffleFor(cycle).Shuffle(ids);
                if(ids[0]==previous[^1])(ids[0],ids[1])=(ids[1],ids[0]);
            }
            guests.Add(ids[visit%ids.Length]);
            first+=group.Length;
        }
        return guests.Skip(visit%3).Concat(guests.Take(visit%3)).ToArray();
    }

    public int[] Lineup()
    {
        List<int> order=[];
        for(int j=0;j<3;j++) {
            int club=(game.Races+Visit+j)%3;
            if(game.Standings[club]<4)order.Add(4*club+game.Standings[club]);
        }
        var regulars=Enumerable.Range(0,12).Except(order).ToArray();
        Deck(1129+Visit).Shuffle(regulars);
        order.AddRange(regulars);
        // Keep Frank and Denny's introductory offers. On return visits,
        // alternate the first invitation between guests and club racers.
        int slot=Visit==0?2:Visit%2==1?0:1;
        foreach(int id in GuestLineup(Visit)) {
            order.Insert(slot,id);
            slot+=2;
        }
        if(game.Invitational)order.Insert(game.Cups==0?0:order.Count,12);
        return order.OrderByDescending(i=>!IsGuest(i)&&game.Rivals[i].WaitingForRace).ToArray();
    }

    public Car[] ParkedCars()
    {
        // Keep the background consistent while browsing. The four cars come
        // from a different part of the rotation on the next visit.
        var occupied=game.Rivals.Select(r=>r.Car.ModelId).ToHashSet();
        if(game.Active!=null)occupied.Add(game.Active.ModelId);
        var pool=Catalogue.Models.Values.Where(m=>!occupied.Contains(m.Id)).ToArray();
        Deck(985).Shuffle(pool);
        // Leave room for the cars from both neighboring visits too. At most
        // nine models are reserved, so moving 17 spaces always clears the
        // previous four even on the shortest possible deck (38 cars).
        var racing=GuestLineup(Visit).Select(i=>game.Driver(i).Car.ModelId).ToHashSet();
        if(Visit>0)racing.UnionWith(GuestLineup(Visit-1).Select(i=>OrbitGuest.At(i).Model));
        racing.UnionWith(GuestLineup(Visit+1).Select(i=>OrbitGuest.At(i).Model));
        var paint=Deck(1347+Visit);
        var plates=Registration.InUse(game);
        return Enumerable.Range(0,pool.Length).Select(i=>pool[(int)((Visit*17L+i)%pool.Length)])
            .Where(m=>!racing.Contains(m.Id)).Take(4).Select(m=>{
                var car=Car.Create(m,paint.Next(),paint.NextDouble()*.32);
                if(paint.Next(2)==0) {
                    car.Finish=Career.Paints[paint.Next(Career.Paints.Length)].Color;
                    if(m.Roof==m.Color)car.Roof=car.Finish;
                }
                car.Plate=Registration.Issue(m,paint,plates);
                return car;
            }).ToArray();
    }

    public Entry Quote(int index,Route route,int? ask=null,bool pink=false)
    {
        var driver=game.Driver(index);
        bool progress=index<12 && game.Standings[driver.Club]==driver.Rank;
        var race=game.Enter(index,progress&&!pink,pink,route);
        if(pink)return race;
        int opening=race.Stake;
        // A familiar driver will risk more. On unfamiliar roads they hedge.
        int limit=opening+5*(3+driver.Rank+Math.Min(4,driver.Meetings)+(route==driver.Route?3:0));
        int stake=Math.Clamp(ask??opening,5,Math.Max(5,Math.Min(game.Cash,limit)));
        // Scale the usual purse down on small bets. Above the opening
        // amount each extra dollar at risk adds a dollar to the prize.
        if(race.EventPrize>0)
            race.EventPrize=stake<opening ? race.EventPrize*stake/opening : race.EventPrize+stake-opening;
        race.Stake=stake;
        return race;
    }
}
