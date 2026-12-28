"""Lettering for Thunder Alley ’69, set in the game's own menu typefaces."""
from functools import lru_cache
import cv2 as cv
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from takes import FONTS

BRUSH, HEAVY, SMALL = "Yellowtail-Regular", "BarlowCondensed-ExtraBoldItalic", "BarlowCondensed-Bold"
CREAM, GOLD, RED, INK = "#fff2d5", "#ffbd44", "#d44921", "#130f11"
SS = 3


@lru_cache(None)
def face(font, px):
    return ImageFont.truetype(str(FONTS / (font + ".ttf")), px*SS)


class Print:
    def __init__(self, w, h):
        self.sheet = Image.new("RGBA", (w*SS, h*SS))
        self.pen = ImageDraw.Draw(self.sheet)

    def polygon(self, pts, color):
        self.pen.polygon([(round(x*SS), round(y*SS)) for x,y in pts], fill=color)

    def label(self, msg, x, y, font, px, color, tracking=0, depth=0):
        f = face(font, px)
        l, u, r, b = f.getbbox(msg)
        def put(dx, dy, col, stroke=0):
            xx = (x+dx)*SS-l
            yy = (y+dy)*SS-u
            if tracking:
                for char in msg:
                    self.pen.text((xx,yy), char, font=f, fill=col, stroke_fill=col, stroke_width=round(stroke*SS))
                    xx += f.getlength(char)+tracking*SS
            else:
                self.pen.text((xx,yy), msg, font=f, fill=col, stroke_fill=col, stroke_width=round(stroke*SS))
        if depth:
            put(-depth*.88,depth*1.1,INK,depth*.53)
            put(-depth*.48,depth*.57,"#79291d",depth*.45)
            put(-depth*.17,depth*.25,RED,depth*.23)
            put(0,0,INK,max(.8,depth*.19))
        else:
            put(-1,2,INK,1.4)
        put(0,0,color)
        return (r-l)/SS+tracking*(len(msg)-1)

    def stripes(self, x, y, width, h=6, gap=6):
        for i,col in enumerate([CREAM,GOLD,RED]):
            top=y+i*(h+gap)
            end=x+width-6*i
            self.polygon([(x+10*i,top+h*.64),(end,top),(end-h*.46,top+h),(x+10*i,top+h*.90)], col)

    def finish(self, degrees=0):
        im = self.sheet
        if degrees:
            im = im.rotate(degrees, expand=True, resample=Image.Resampling.BICUBIC)
        bb = im.getbbox()
        im = im.crop(bb)
        im = im.resize(tuple(round(x/SS) for x in im.size), Image.Resampling.LANCZOS)
        c = np.asarray(im)
        return np.ascontiguousarray(c[:,:,[2,1,0,3]])


@lru_cache(None)
def art(key):
    p=Print(1010,570)
    if key=="brand":
        p.label("Thunder",38,28,BRUSH,245,CREAM,depth=12)
        p.stripes(18,302,188,10,9)
        p.label("Alley",196,227,BRUSH,267,GOLD,depth=13)
        p.label("’69",711,257,HEAVY,178,CREAM,depth=10)
        return p.finish(4.5)
    if key in ("location","night-location"):
        p.label("Bellflower",24,8,BRUSH,155,CREAM,depth=8)
        p.stripes(13,185,82,4,4)
        p.label("CALIFORNIA   1969",123,178,SMALL,38,GOLD,6)
        return p.finish(3.5)
    if key=="price":
        p.label("START WITH",40,30,SMALL,38,CREAM,7)
        p.label("$725",12,72,HEAVY,178,GOLD,depth=8)
        return p.finish(3)
    if key=="fleet":
        p.label("52 CARS",24,26,HEAVY,102,CREAM,depth=6)
        p.polygon([(366,20),(380,20),(341,106),(327,106)], RED)
        p.label("48 ENGINES",399,26,HEAVY,102,GOLD,depth=6)
        return p.finish()
    if key=="parts":
        p.label("PULL YOUR",35,14,HEAVY,66,CREAM,depth=4)
        p.label("OWN PARTS",18,72,HEAVY,102,GOLD,depth=6)
        return p.finish(3)
    if key=="bet":
        p.label("SET THE",35,14,HEAVY,66,CREAM,depth=4)
        p.label("STAKES",18,72,HEAVY,102,GOLD,depth=6)
        return p.finish(3)
    if key=="pinks":
        p.label("RACE FOR",35,14,HEAVY,66,CREAM,depth=4)
        p.label("PINK SLIPS",18,72,HEAVY,102,GOLD,depth=6)
        return p.finish(3)
    raise KeyError(key)


def ease(t):
    return max(0,min(1,t))


@lru_cache(64)
def sprite(name, width):
    raw=art(name)
    return cv.resize(raw, (width,round(raw.shape[0]*width/raw.shape[1])), interpolation=cv.INTER_AREA if width<=raw.shape[1] else cv.INTER_CUBIC)


def stamp(img, name, x, y, width, alpha=1., shine=-1.):
    if alpha<=0:return
    a=sprite(name, max(1,round(width)))
    x,y=round(x),round(y)
    h,w=a.shape[:2]
    ih,iw=img.shape[:2]
    xa,ya=max(0,x),max(0,y)
    xb,yb=min(iw,x+w),min(ih,y+h)
    if xb<=xa or yb<=ya:return
    src=a[ya-y:yb-y,xa-x:xb-x]
    rgb=src[:,:,:3]
    mix=src[:,:,3].astype(np.float32)*(alpha/255)
    if 0<shine<1:
        # A light catches only the faces of the raised painted letters.
        xx=np.arange(xa-x,xb-x,dtype=np.float32)/w
        yy=np.arange(ya-y,yb-y,dtype=np.float32)[:,None]/h
        glint=np.maximum(1-abs(xx+.23*yy-(1.43*shine-.1))*14,0)**2
        rgb=np.minimum(255,rgb.astype(np.float32)+(glint*(rgb[:,:,2]>220)*82)[:,:,None])
    roi=img[ya:yb,xa:xb]
    m=mix[:,:,None]
    roi[:]=roi+(rgb.astype(np.float32)-roi)*m


@lru_cache(20)
def shade(kind,w,h):
    xx=np.linspace(0,1,w,dtype=np.float32)[None,:]
    yy=np.linspace(0,1,h,dtype=np.float32)[:,None]
    if kind=="brand":return .93/(1+np.exp((xx-.352)*16))+yy*0
    if kind=="location":return .68*np.maximum(0,1-xx*1.65)*np.maximum(0,1-yy*2.3)
    if kind=="fleet":return xx*0+.74*np.maximum(0,1-(1-yy)*3.3)
    return .78*np.maximum(0,1-xx*1.64)*np.maximum(0,1-(1-yy)*1.84)


def graphic(img,name,age,duration):
    # Positions use the 1080p master. Preview exports keep the same safe area.
    h,w=img.shape[:2]
    k=w/1920
    e=ease(age/(20 if name=="brand" else 13))
    q=ease((duration-age)/10) if name!="brand" else 1.
    ans=1-(1-e)**3
    out=(1-q)**3
    target={"location":(115,92,572),"price":(114,717,374),"night-location":(105,792,518),"parts":(114,765,426),
            "pinks":(119,770,455),"bet":(119,761,395),"fleet":(555,885,810),"brand":(88,246,669)}
    x,y,size=target[name]
    shadow=shade(name,w,h)
    darkness=1-shadow*min(1,e*2.3,q*1.8)
    cv.multiply(img,cv.merge([darkness]*3),dst=img,dtype=cv.CV_8U)
    if name=="brand":
        scale=1+.038*(1-ans)+.022*age/duration
        stamp(img,name,(x-(1-ans)*265)*k,(y-(scale-1)*182)*k,size*k*scale, min(1,e*2), (age-25)/58)
    else:
        stamp(img,name,k*(x-243*(1-ans)+145*out),k*(y+13*(1-ans)),k*size,min(1,e*2,q*1.55))


def streaks(img, frame):
    # A narrow set of slanted racing stripes crosses a straight cut.
    if abs(frame)>9:return
    k=img.shape[1]/1920
    anchor=960+frame*175
    def band(x0,x1,color):
        pts=np.array([[x0+198,0],[x1+198,0],[x1-198,1080],[x0-198,1080]],np.float32)
        cv.fillConvexPoly(img,np.round(pts*k).astype(np.int32),color,lineType=cv.LINE_AA)
    band(anchor-234,anchor-207,(35,79,207))
    band(anchor-171,anchor-106,(56,122,250))
    band(anchor-99,anchor+86,(67,188,255))
    band(anchor+102,anchor+143,(215,243,255))
