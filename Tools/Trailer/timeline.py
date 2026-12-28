"""Frame-accurate paper edit. Each line gives the OUT time, take/shot and IN frame."""
from dataclasses import dataclass
from takes import FPS, locate

@dataclass(frozen=True)
class Edit:
    end: float
    ref: str
    trim: int
    zoom: tuple = (1.,1.,.5,.5)
    stride: float = 1.


def feature():
    reel = [
        Edit(.55, "starter-pair/close", 56),
        Edit(1.25, "paired/burnout", 101),
        Edit(2, "paired/burnout", 190),
        Edit(5.75, "passes/coast", 4),
        Edit(7.75, "shop/paper", 3, (1.,1.64,.442,.443), 0),
        Edit(10, "shop/asfound", 16),
        Edit(11.25, "shop/hood", 4),
        Edit(13, "alameda-sunset/aisle", 27),
        Edit(14.5, "alameda-sunset/pick", 44),
        Edit(16, "alameda-sunset/pull", 15),
        Edit(18, "shop/tune", 43),
        Edit(20.5, "shop/repaint", 19),
        Edit(22, "shop/fresh", 97),
    ]
    # The same camera arc carries across each body change.
    for i,car in enumerate("deuce f100 belair comet mustang camaro corvette charger".split()):
        reel.append(Edit(22+(i+1)*.5, "line/car-"+car, 6+14*i))
    reel.extend([
        Edit(27.25, "passes/night", 57),
        Edit(29.25, "showdown/visitor", 21),
        Edit(30.68, "showdown/negotiate", 60, (1.,1.64,.99,.69)),
        Edit(31.83, "showdown/slips", 104, (1.84,1.96,.998,.02)),
        Edit(33, "showdown/title", 16, (1.4,1.67,.5,.5)),
        Edit(33+80/FPS, "showdown/pink", 151),
        Edit(35.45, "showdown/pink", 231),
        Edit(37.6, "showdown/pink", 309),
        Edit(39, "showdown/pink", 449),
        Edit(41, "boulevard/race", 23),
        Edit(43.25, "boulevard/race", 550),
        Edit(44.75, "passes-wet/wet", 61),
        Edit(46.5, "canyon/race", 39),
        Edit(48.25, "canyon/race", 455),
        Edit(49.25, "canyon/race", 765),
        Edit(50, "passes/hills", 85),
        Edit(51.25, "bluff/race", 735),
        Edit(52.5, "bluff/race", 908),
        Edit(53.5, "sun/launch", 480),
        Edit(54.25, "foundry/race", 91),
        Edit(55.25, "foundry/race", 578),
        Edit(56.25, "foundry/race", 760),
        Edit(57.25, "passes-wet/storm", 65),
        Edit(58.25, "showdown/pink", 755),
        Edit(59.25, "showdown/pink", 905),
        Edit(60.6, "showdown/pink", 997),
        Edit(62, "showdown/pink", 1112),
        Edit(66, "starter-pair/hero", 23),
    ])
    titles=[
        (2.08,5.58,"location"),
        (7.8,9.98,"price"),
        (11.28,12.99,"parts"),
        (22,25.98,"fleet"),
        (27.3,29.22,"bet"),
        (62,66,"brand")
    ]
    return reel,titles,[10,22]


def short():
    # A separate 30 second cut. The shorter score breaks at 15 seconds.
    reel=[
        Edit(.75,"paired/burnout",12),
        Edit(1.5,"paired/burnout",108),
        Edit(3.9,"passes-wet/wet",22),
        Edit(5,"shop/paper",3,(1.06,1.56,.44,.45),0),
        Edit(6.5,"shop/asfound",31),
        Edit(7.75,"alameda-sunset/aisle",104),
        Edit(9,"alameda-sunset/pull",18),
        Edit(10,"shop/repaint",98),
        Edit(10.5,"line/car-deuce",9),
        Edit(11,"line/car-f100",42),
        Edit(11.5,"line/car-corvette",73),
        Edit(12,"line/car-charger",104),
        Edit(13.75,"showdown/visitor",37),
        Edit(15,"showdown/title",11,(1.38,1.62,.5,.5)),
        Edit(16.3,"showdown/pink",151),
        Edit(17.5,"showdown/pink",306),
        Edit(18.5,"boulevard/race",57),
        Edit(19.5,"boulevard/race",615),
        Edit(20.5,"passes-wet/port",78),
        Edit(21.5,"canyon/race",764),
        Edit(22.5,"bluff/race",905),
        Edit(23.5,"sun/launch",492),
        Edit(24.75,"showdown/pink",1000),
        Edit(26,"showdown/pink",1120),
        Edit(30,"starter-pair/hero",23)
    ]
    titles=[(1.5,3.81,"night-location"),(5,6.5,"price"),(6.5,7.75,"parts"),
            (10,12,"fleet"),(12,13.75,"pinks"),(26,30,"brand")]
    return reel,titles,[10]


def layout(spot=False):
    reel,titles,wipes=short() if spot else feature()
    total=round(reel[-1].end*FPS)
    start=0
    shots=[]
    for e in reel:
        end=round(e.end*FPS)
        n=end-start
        assert n>0
        step=lambda i:round(i*e.stride)
        take,frame=locate(e.ref,e.trim,1+step(n-1))
        shots.append((start,end,take,frame,e))
        start=end
    return total,shots,[(round(a*FPS),round(b*FPS),name) for a,b,name in titles],[round(t*FPS) for t in wipes]
