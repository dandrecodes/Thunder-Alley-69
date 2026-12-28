using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// The interface is typeset in a fixed 1600 by 900 space. Godot scales both
// the canvas and its pointer coordinates with the same letterbox transform.
public partial class Main
{
    const string Bold="BarlowCondensed-Bold", Callout="BarlowCondensed-ExtraBoldItalic",
        Heading="BarlowCondensed-SemiBold", Body="Barlow-Medium", Medium="BarlowSemiCondensed-SemiBold",
        Heavy="Barlow-Bold", Hand="Caveat", Script="Yellowtail-Regular", News="LibreBaskerville",
        Italic="LibreBaskerville-Italic",Type="SpecialElite-Regular",Mast="UnifrakturCook-Bold";
    static readonly Color Cream=ColorOf("fff1d8"),Amber=ColorOf("ffbb45"),Gold=ColorOf("ffca67"),
        Teal=ColorOf("8cd5cc"),Faint=ColorOf("c7c2b6"),Dim=ColorOf("969a94"),
        Ink=ColorOf("261d19"),Rule=ColorOf("564334"),Pencil=ColorOf("a6251d"),Pen=ColorOf("28285b"),
        White=ColorOf("fffcf1"),Alert=ColorOf("ff8c6c"),Dark=ColorOf("161a1a"),
        Coal=new(.062f,.068f,.069f,.93f),Panel=new(.075f,.075f,.066f,.914f),Hairline=new(.9f,.84f,.74f,.226f);
    static readonly Rect2 Full=new(0,0,1600,900);
    static readonly Color GoodInk=ColorOf("a2ed97"),OkayInk=ColorOf("ffe459"),WornInk=ColorOf("ff963b"),
        VeryWornInk=ColorOf("ff514a"),FailedInk=ColorOf("db2634");
    static Color ConditionInk(Part? part)=>part is not {Visible:true}?Faint:part.State switch {
        Condition.Sound=>GoodInk,
        Condition.Used=>OkayInk,
        Condition.Worn=>WornInk,
        Condition.Critical=>VeryWornInk,
        Condition.Failed=>FailedInk,
        _=>Faint
    };
    static Color Opacity(Color c,double a) {c.A=(float)a;return c;}
    static readonly Vector2 Center=new(800,450);
    static Vector2 P(double x,double y)=>new((float)x,(float)y);
    static Rect2 R(double x,double y,double w,double h)=>new((float)x,(float)y,(float)w,(float)h);
    readonly Dictionary<string,Font> _fonts=[];
    readonly Dictionary<string,Texture2D> _pictures=[];
    readonly Dictionary<(Color,int,int),StyleBoxFlat> _boxes=[];
    Font Family(string id)
    {
        if(!_fonts.TryGetValue(id,out var font))_fonts.Add(id,font=Typeface(id));
        return font;
    }
    Texture2D Art(string id)
    {
        if(!_pictures.TryGetValue(id,out var pic)) _pictures.Add(id,pic=Load<Texture2D>("Illustrations/"+id+".png"));
        return pic;
    }
    static string Money(int amount)=>amount<0?"−$"+(-amount).ToString("N0"):"$"+amount.ToString("N0");
    static string Change(int n)=>n>0?"+"+Money(n):Money(n);
    static string Pad(int n)=>n.ToString("00");
    void Photo(string id,Rect2 area,Color? tint=null)=>DrawTextureRect(Art(id),area,false,tint??Colors.White);
    static string Cap(string text)=>text.ToUpperInvariant();
    static string ShortKey(Key key)=>key switch {
        Key.None=>"",Key.Escape=>"Esc",Key.Bracketleft=>"[",Key.Bracketright=>"]",
        Key.Pageup=>"PgUp",Key.Pagedown=>"PgDn",Key.Backspace=>"Back",
        Key.Key1=>"1",Key.Key2=>"2",Key.Key3=>"3",Key.Key4=>"4",Key.Key5=>"5",Key.Key6=>"6",
        Key.Key7=>"7",Key.Key8=>"8",Key.Key9=>"9",Key.Key0=>"0", Key.Minus=>"−",Key.Equal=>"+",
        _=>key.ToString()
    };

    float Width(string text,int size=24,string font=Heading)=>Family(font).GetStringSize(text,fontSize:size).X;
    void Text(string? text, double x, double top,int size,Color color,string font=Heading,double width=-1,int align=0,bool shadow=false)
    {
        if(string.IsNullOrEmpty(text))return;
        var f=Family(font);
        if(width>0) {
            float w=f.GetStringSize(text,fontSize:size).X;
            if(w>width+1)size=Math.Max(11,(int)Math.Floor(size*(width-1)/w));
            if(size<15&&_qa)RecordTight(text,size,(int)width);
        }
        Vector2 pos=P(Math.Round(x),Math.Round(top+f.GetAscent(size)));
        var alignment=align==1?HorizontalAlignment.Center:align==2?HorizontalAlignment.Right:HorizontalAlignment.Left;
        if(shadow)DrawString(f,pos+P(1,2),text,alignment,(float)width,size,new Color(0,0,0,.67f));
        DrawString(f,pos,text,alignment,(float)width,size,color);
    }
    void Centered(string label,double x,double y,double w,int size,Color c,string font=Heading,bool shadow=false)
        =>Text(label,x,y,size,c,font,w,1,shadow);
    void Right(string label,double x,double y,double w,int size,Color c,string font=Heading)
        =>Text(label,x,y,size,c,font,w,2);
    float Paragraph(string text,double x,double y,double width,int size=22,Color? color=null,string font=Body,int lines=3,double spacing=1.24)
    {
        List<string> wrapped=[];
        foreach(string paragraph in text.Split('\n')) {
            string line="";
            foreach(var word in paragraph.Split(' ',StringSplitOptions.RemoveEmptyEntries)) {
                string next=line.Length==0?word:line+" "+word;
                if(line.Length!=0 && Width(next,size,font)>width) {wrapped.Add(line);line=word;}
                else line=next;
            }
            wrapped.Add(line);
        }
        double step=spacing*size;
        for(int i=0;i<Math.Min(lines,wrapped.Count);i++) {
            var row=i==lines-1 && wrapped.Count>lines ? string.Join(" ",wrapped.Skip(i)):wrapped[i];
            Text(row,x,y+i*step,size,color??Cream,font,width);
        }
        return (float)(step*Math.Min(lines,wrapped.Count));
    }
    void Fill(Rect2 rect,Color color,int radius=0,int shadow=0)
    {
        if(radius+shadow==0) { DrawRect(rect,color);return; }
        var key=(color,radius,shadow);
        if(!_boxes.TryGetValue(key,out var b)) {
            b=new StyleBoxFlat{BgColor=color,ShadowColor=new(0,0,0,.42f),ShadowSize=shadow,ShadowOffset=P(0,shadow*.25),CornerDetail=4};
            b.SetCornerRadiusAll(radius);
            _boxes.Add(key,b);
        }
        DrawStyleBox(b,rect);
    }
    void RuleAt(double x,double y,double w,Color? color=null,double height=1)
        =>DrawRect(R(x,y,w,height),color??Hairline);
    void Bar(double x,double y,double h,Color? color=null,double thickness=1)
        =>DrawRect(R(x,y,thickness,h),color??Hairline);
    void Fade(Rect2 area,bool across,double start,double end,Color? tint=null)
    {
        if(!_fades.TryGetValue((across,start,end,tint),out var tex)) {
            Color At(double t)=>Opacity(tint??ColorOf("080a0c"),Mathf.Lerp(start,end,t*t*(3-2*t)));
            var gradient=new Gradient{Offsets=[0,.25f,.5f,.75f,1],Colors=[At(0),At(.25),At(.5),At(.75),At(1)]};
            tex=new(){Gradient=gradient,Height=across?2:256,Width=across?256:2,FillTo=across?Vector2.Right:Vector2.Down};
            _fades[(across,start,end,tint)]=tex;
        }
        DrawTextureRect(tex,area,false);
    }
    readonly Dictionary<(bool,double,double,Color?),GradientTexture2D> _fades=[];
    void Plaque(string title,string detail,double x=28,double y=25,double w=0,Color? accent=null)
    {
        if(w<=0)w=Math.Max(Width(title,32,Bold),Width(detail,23,Medium))+57;
        double h=string.IsNullOrEmpty(detail)?58:89;
        Fill(R(x,y,w,h),Panel,6,5);Bar(x+13,y+12,h-24,accent??Amber,5);
        Text(title,x+32,y+8,32,Cream,Bold,w-46);
        Text(detail,x+32,y+47,22,Cream,Medium,w-46);
    }
    void CashTag(bool date=true)
    {
        if(date) {
            var face=R(26,22,264,51);
            bool clock=_screen==Page.Garage;
            bool hot=clock&&Hit(face,"View clock",OpenClock,Key.Y);
            Fill(face,hot?Over:Panel,5,4);
            if(clock) {
                Fill(R(38,35,25,25),Opacity(Gold,.15f),3);
                Centered(_pad&&hot?"A":"Y",38,35,25,18,Gold,Bold);
            }
            Text(_game.ShortDate,clock?73:42,35,19,Cream,Medium,clock?100:119);
            Right(_game.Time,171,31,105,24,Gold,Bold);
            if(hot)RuleAt(29,70,258,Gold,3);
        }
        string str=Money(_game.Cash);
        float w=Mathf.Max(122,Width(str,36,Bold)+39);
        Fill(R(1574-w,22,w,57),Panel,5,4);Centered(str,1574-w,26,w,36,Cream,Bold);
        RuleAt(1574-w,75,w,Amber,4);
    }
    void HeadingAt(string eyebrow,string title,double x=54,double y=39,double width=1020)
    {
        Text(Cap(eyebrow),x,y,22,Amber,Bold,width);
        Text(title,x-1,y+28,54,Cream,Bold,width);
    }
    void Tag(Rect2 box,string text,Color? c=null)
    {
        Fill(box,Opacity(c??Teal,.188),4);
        Centered(Cap(text),box.Position.X,box.Position.Y+(box.Size.Y-22)*.5,box.Size.X,18,c??Teal,Bold);
    }
    void Meter(double x,double y,double w,double value,Color color,double height=5)
    {
        RuleAt(x,y,w,Hairline,height);
        RuleAt(x,y,w*Math.Clamp(value,0,1),color,height);
    }
}
