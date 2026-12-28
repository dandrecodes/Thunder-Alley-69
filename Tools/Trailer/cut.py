"""Render the recorded footage and title graphics as a silent picture master."""
import argparse
import subprocess
import time
import numpy as np
import cv2 as cv
from takes import WIDTH, HEIGHT, FPS, WORK, source
from timeline import layout
from lettering import graphic, streaks

# One restrained S-curve preserves the headlight color and shadow detail.
GRADED = np.array([np.interp(np.arange(256),[0,18,60,120,200,245,255],row)
                  for row in [[4,20,58,119,201,244,254],[3,17,58,120,204,246,255],[3,16,59,122,207,248,255]]],
                  dtype=np.uint8).T.reshape(256,1,3).copy()


def frames(spot=False, samples=None):
    total,cuts,cards,wipes=layout(spot)
    end_at=cuts[-1][0]
    for start,end,take,offset,edit in cuts:
        wanted=range(start,end) if samples is None else [j for j in samples if start<=j<end]
        if not wanted:continue
        v=cv.VideoCapture(str(source(take)),cv.CAP_FFMPEG)
        if (int(v.get(3)),int(v.get(4)),v.get(5))!=(WIDTH,HEIGHT,FPS):
            raise ValueError('Incorrect take format '+take)
        prev=-2
        for idx in wanted:
            local=idx-start
            frame=offset+round(local*edit.stride)
            if prev!=frame:
                if frame!=prev+1:
                    if not v.set(cv.CAP_PROP_POS_FRAMES,frame):raise RuntimeError(take)
                ok,im=v.read()
                if not ok:raise ValueError(f"Unreadable source frame {take} {frame}")
                prev=frame
            img=cv.LUT(im,GRADED)
            z0,z1,cx,cy=edit.zoom
            if z0!=1 or z1!=1:
                t=local/(end-start)
                z=z0+(z1-z0)*(t*(2-t) if edit.stride else t*t*(3-2*t))
                transform=np.float32([[z,0,(1-z)*WIDTH*cx],[0,z,(1-z)*HEIGHT*cy]])
                img=cv.warpAffine(img,transform,(WIDTH,HEIGHT),flags=cv.INTER_CUBIC,borderMode=cv.BORDER_REPLICATE)
            for a,b,name in cards:
                if a<=idx<b:graphic(img,name,idx-a,b-a)
            for wipe in wipes:streaks(img,idx-wipe)
            if idx<6:img=cv.convertScaleAbs(img,alpha=(idx+1)/6)
            if end_at<=idx<end_at+7:
                hot=1-(idx-end_at)/7
                img=cv.convertScaleAbs(img,alpha=1-.44*hot**2,beta=150*hot**2)
            if idx>=total-21:img=cv.convertScaleAbs(img,alpha=(total-idx-1)/20)
            yield idx,img
        v.release()


def proof(spot):
    total,shots,*_=layout(spot)
    name='spot' if spot else 'film'
    indices=[(a+b)//2 for a,b,*_ in shots]
    table=np.zeros((((len(indices)+3)//4)*196,1280,3),np.uint8)
    for cell,(idx,im) in enumerate(frames(spot,indices)):
        row,col=divmod(cell,4)
        x,y=col*320,row*196
        table[y:y+180,x:x+320]=cv.resize(im,(320,180),interpolation=cv.INTER_AREA)
        cv.putText(table,f"{idx/FPS:5.2f}   {shots[cell][4].ref}",(x+4,y+193),cv.FONT_HERSHEY_SIMPLEX,.41,(224,224,224),1,cv.LINE_AA)
    cv.imwrite(str(WORK/'Review'/f'{name}-cut.jpg'),table,[1,95])
    print(f"{len(shots)} shots, {total} frames, {total/FPS:g} seconds")


def render(spot, draft):
    total,shots,*_=layout(spot)
    name='spot' if spot else 'film'
    output=WORK/(name+('-draft' if draft else '')+'-picture.mp4')
    scale='scale=960:540:flags=lanczos' if draft else 'scale=iw:ih'
    args=['ffmpeg','-v','error','-nostdin','-y','-f','rawvideo','-pix_fmt','bgr24','-s','1920x1080','-r',str(FPS),'-i','pipe:0',
          '-vf',scale+':out_color_matrix=bt709:out_range=tv,format=yuv420p',
          '-c:v','libx264','-threads','10','-preset','veryfast' if draft else 'slow','-crf','18' if draft else ('19.5' if spot else '17.5'),
          *(['-maxrate','12000k','-bufsize','16000k'] if spot and not draft else []),
          '-color_primaries','bt709','-color_trc','bt709','-colorspace','bt709','-g','120','-movflags','+faststart',str(output)]
    clock=time.monotonic()
    with subprocess.Popen(args,stdin=subprocess.PIPE) as process:
        for idx,img in frames(spot):
            if idx%300==0: print(f"{name} {idx} / {total}   {time.monotonic()-clock:.1f}s",flush=True)
            process.stdin.write(img.tobytes())
        process.stdin.close()
        if process.wait():raise RuntimeError('Picture encode failed')
    assert idx+1==total
    print(f"Finished {output.name}, {total} frames in {time.monotonic()-clock:.1f}s")


if __name__=='__main__':
    cv.setNumThreads(4)
    parser=argparse.ArgumentParser()
    parser.add_argument('--spot',action='store_true')
    parser.add_argument('--draft',action='store_true')
    parser.add_argument('--proof',action='store_true')
    opt=parser.parse_args()
    (WORK/'Review').mkdir(exist_ok=True)
    if opt.proof:proof(opt.spot)
    else:render(opt.spot,opt.draft)
