"""Stereo trailer mix from the original score and the game's own recordings."""
from functools import lru_cache
import argparse
import subprocess
import wave

import numpy as np
from takes import ROOT, WORK, FPS, RATE, source, locate
from timeline import layout

SPF = RATE // FPS


@lru_cache(32)
def read(path, motor=False):
    # Keep bass in the V8s but bring out their higher harmonics on small speakers.
    eq=["-af","highpass=f=32,highshelf=f=260:g=4,equalizer=f=900:t=o:w=2.5:g=2"] if motor else []
    raw=subprocess.run(["ffmpeg","-v","error","-nostdin","-i",str(path),"-map","0:a:0",*eq,
                        "-ar",str(RATE),"-ac","2","-f","f32le","pipe:1"],capture_output=True,check=True)
    return np.frombuffer(raw.stdout,np.float32).reshape(-1,2)


def db(level):
    return 10**(level/20)


def section(track, at, clip, gain, start=0, length=None, attack=.009, release=.023, pan=0):
    a=round(at*RATE)
    src=round(start*RATE)
    size=min(len(track)-a,len(clip)-src)
    if length is not None:size=min(size,round(length*RATE))
    assert size>0 and a>=0 and src>=0
    y=clip[src:src+size].copy()*db(gain)
    if pan:
        y[:,0]*=(1-pan)**.5
        y[:,1]*=(1+pan)**.5
    for n,edge in [(round(attack*RATE),y),(round(release*RATE),y[::-1])]:
        if n:
            n=min(n,len(y)//2)
            edge[:n]*=np.linspace(0,1,n,dtype='f')[:,None]
    track[a:a+size]+=y


def score(track,spot):
    music=read(ROOT / "Art" / "Trailer" / "Score.wav")
    assert len(music)==64*RATE
    if not spot:
        # Two seconds of mechanical sound before the guitar comes in.
        section(track,2,music,-.6,attack=.001,release=.09)
    else:
        # Cut on the downbeats. Preserve the entire natural ring-out.
        for at,start,n in [(0,0,4),(4,8,8),(12,28,4),(16,32,4),(20,54,10)]:
            section(track,at,music,-.75,start,n,attack=.0015,release=.008)


def duck_music(track,spot):
    # Carve out the loudest pass-bys and make room for the starting lights.
    drops=([(2.45,.38,2.1),(7,.27,1.6),(11.2,.26,2.4),(15,.33,1.7),(19.98,.25,2.1),
            (18.9,.42,1.7),(23.9,.3,2.2),(25.7,.22,2.4)] if spot else
           [(3.72,.38,2.1),(5.74,.24,2.0),(10.14,.25,1.2),(14.92,.55,1.3),(16.78,.43,2.1),
            (26.84,.29,2.7),(33.4,.48,1.6),(35.9,.47,2.5),(42.2,.4,2.2),(44,.3,2.1),(49.58,.25,2.4),
            (56.9,.31,2.2),(61.69,.32,2.9)])
    for center,sigma,gain in drops:
        a=max(0,round((center-sigma*3)*RATE))
        b=min(len(track),round((center+sigma*3)*RATE))
        q=(np.arange(a,b)/RATE-center)/sigma
        track[a:b]*=db(-gain*np.exp(-q*q*.5))[:,None]


def mix(spot, music_edit=score, suffix=""):
    total,edits,_,_=layout(spot)
    length=total*SPF
    bed=np.zeros((length,2),np.float32)
    fx=np.zeros_like(bed)
    music_edit(bed,spot)
    duck_music(bed,spot)
    for a,b,take,frame,e in edits:
        if e.stride!=1 or (not spot and a<2*FPS):continue
        # Leave the engine continuous across adjacent angles during the sprint.
        key=e.ref.split("/")[1]
        if key=="burnout" or (key=="pink" and e.trim>=800):continue
        gain={"visitor":12,"negotiate":7,"hood":2,"pick":1.5,"pull":3.8,"tune":4.0,"hero":-4,
              "launch":-1,"night":-2,"storm":-1,"wet":-.7,"hills":-2}.get(key,0)
        if key=="pink":gain=0 if e.trim==151 else 2.5
        if key=="race":gain=2.0 if take in ("boulevard","canyon") else 1.2
        n=(b-a)/FPS
        section(fx,a/FPS,read(source(take),key in ("race","pink","launch")),gain,frame/FPS,n,.024,.037)

    def cue(name,t,gain,pan=0):
        section(fx,t,read(ROOT/"Sounds"/(name+".wav")),gain,pan=pan,attack=.001,release=.03)

    def sync(ref,at,start,n,gain,attack=.04,release=.11):
        take,f=locate(ref,start,round(n*FPS))
        section(fx,at,read(source(take),ref=="showdown/pink"),gain,f/FPS,n,attack,release)

    if not spot:
        sync("paired/burnout",0,0,2.35,1.2,.035,.35)
        cue("TireSqueal",.51,-8,-.22)
        cue("NewspaperPageTurn",5.58,-6.5,-.18)
        cue("CashRegisterBell",7.71,-9.8,.2)
        cue("MetalPartClunk",11.24,-9,.12)
        cue("YardStepLeft",11.72,-14,-.25)
        cue("YardStepRight",12.24,-15,.2)
        cue("YardStepLeft",12.75,-15,-.25)
        cue("SocketWrenchRatchet",14.76,-7,-.09)
        for i in range(5):
            cue("TuningKnobClick",18.47+i*.55,-10.4,.18)
        cue("HoodSlam",20.47,-7.8)
        sync("shop/tune",20.38,155,1.38,3.2)
        cue("GearShift",21.96,-8.3,-.17)
        for i in range(1,8):
            cue("MenuButtonClick",21.985+.5*i,-12.4,.31*(-1)**i)
        cue("CarDoorClose",25.79,-8.8)
        cue("MenuButtonClick",30.66,-10.)
        cue("MenuButtonClick",31.81,-7.)
        cue("CountdownLightClick",32.98,-10)
        cue("CountdownLightClick",33.48,-10)
        cue("GreenLightBeep",33.97,-9)
        cue("TireSqueal",34.17,-9,.09)
        cue("GearShift",38.96,-9,-.08)
        cue("GearShift",46.42,-10,-.14)
        sync("showdown/pink",58.14,963,3.76,1.6,.14,.5)
        sync("passes/night",60.12,12,3.42,-1,.65,.84)
        cue("HoodSlam",61.98,-7.2)
    else:
        sync("paired/burnout",0,0,1.75,.2,.02,.2)
        cue("TireSqueal",.34,-8)
        cue("NewspaperPageTurn",3.78,-6.5)
        cue("CashRegisterBell",4.96,-9.8,.2)
        cue("HoodSlam",6.44,-8)
        cue("SocketWrenchRatchet",7.89,-7,-.09)
        cue("GearShift",9.95,-9)
        cue("MenuButtonClick",13.73,-7.)
        cue("CountdownLightClick",15.48,-10)
        cue("GreenLightBeep",15.97,-9)
        sync("showdown/pink",23.44,1046,2.48,1.6,.15,.57)
        sync("passes/night",24.12,12,3.42,-1,.65,.87)
        cue("HoodSlam",25.98,-7.2)
    fx[-RATE:]*=np.linspace(1,0,RATE,dtype=np.float32)[:,None]
    out=bed+fx
    # Stereo-linked look-ahead limiter with a smooth 100 ms recovery.
    block=RATE//1000
    peak=np.max(abs(out).reshape(-1,block,2),axis=(1,2))
    gain=np.minimum(1,db(-1.65)/np.maximum(peak,1.e-6))
    for i in range(1,len(peak)):
        gain[i]=min(gain[i],gain[i-1]+.0024)
    for i in range(len(peak)-2,-1,-1):
        gain[i]=min(gain[i],gain[i+1]+.04)
    curve=np.interp(np.arange(length)/block,np.arange(len(peak)),gain)
    out*=curve[:,None]
    print(f"peak {20*np.log10(abs(out).max()):.2f} dBFS, limiter active {100*np.mean(gain<.999):.2f}%")
    assert np.isfinite(out).all() and abs(out).max()<.99
    name="spot" if spot else "film"
    path=WORK/f"{name}{suffix}-mix.wav"
    with wave.open(str(path),"wb") as outwav:
        outwav.setparams((2,2,RATE,length,"NONE","PCM"))
        outwav.writeframes(np.round(out*32767).astype("<i2").tobytes())


if __name__=="__main__":
    args=argparse.ArgumentParser()
    args.add_argument("--spot",action="store_true")
    mix(args.parse_args().spot)
