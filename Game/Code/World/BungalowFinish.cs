using Godot;
using static Bellflower.Shop;
namespace Bellflower;

// The houses across the street are close enough to see the individual boards.
// The simpler bungalows along the racing route use their original materials.
internal sealed class BungalowFinish
{
    enum Finish { Stucco, Clapboard, Shingles, Brick, Trim }
    readonly int _lot;
    readonly Scenery _panes=new();
    public readonly Color Accent;
    public readonly Material Walls, Roof, Gable, Brick, Woodwork;

    static ShaderMaterial Coat(Finish finish,string color)
    {
        string scan=finish switch {
            Finish.Clapboard=>"brown_planks_04",Finish.Trim or Finish.Shingles=>"plywood",_=>"grey_plaster"
        };
        var mat=new ShaderMaterial {Shader=Load<Shader>("Materials/Bungalow.gdshader")};
        mat.SetShaderParameter("finish",(int)finish);
        mat.SetShaderParameter("paint",ColorOf(color));
        mat.SetShaderParameter("surface_map",Load<Texture2D>($"Materials/{scan}_Diffuse.jpg"));
        mat.SetShaderParameter("grain",Load<Texture2D>($"Materials/{scan}_nor_gl.jpg"));
        mat.SetShaderParameter("patina",Load<Texture2D>("Materials/white_plaster_02_Diffuse.jpg"));
        return mat;
    }

    public BungalowFinish(string paint,int index)
    {
        int lot=index%5;
        _lot=lot;
        bool stucco=lot is 0 or 3;
        string[] shutters=["43615e","794236","435f55","405568","785442"];
        string[] eaves=["bc9774","88a098","d2b68e","a49784","c6b294"];
        Accent=ColorOf(shutters[lot]);
        Walls=Coat(stucco?Finish.Stucco:Finish.Clapboard,paint);
        Gable=Coat(stucco?Finish.Clapboard:Finish.Shingles,eaves[lot]);
        Roof=stucco?Map("roof_tiles",3.4,"db9979"):Coat(Finish.Shingles,lot==1?"68584b":"756354");
        Brick=Coat(Finish.Brick,lot%2==1?"995843":"a6654d");
        Woodwork=Coat(Finish.Trim,"ffffff");
    }

    public void Pane(float x,float w)
    {
        // Use one surface for all windows. The vertex color selects the
        // fabric width, curtain color and number of folds in each opening.
        float opening=.15f+.048f*((_lot+(x<0?2:x<2?1:0))%4);
        _panes.Panel(V(x,1.62,.146),X*w,Up*1.39f,new Color(opening,_lot*.25f,w*.25f));
    }

    public void Fit(Node3D house,Scenery trim,double port,double corner,List<ShaderMaterial>? windows)
    {
        var ivory=ColorOf("f1e6d1");
        var shadow=ColorOf("85786b");
        // Brick porch piers and skirt, recessed behind the window and door trim.
        var basework=new Scenery();
        for(int side=-1;side<=1;side+=2) {
            double width=5.32+side*.335-.982;
            double x=-.335+side*(.982+width*.5);
            basework.Solid(V(x,.281,.042),V(width,.586,.072),Colors.White);
            trim.Solid(V(x,.59,.069),V(width+.044,.066,.15),ivory);
            var post=V(corner-.342+side*(port-.183),0,1.619);
            basework.Solid(post+Up*.49f,V(.385,.737,.387),Colors.White);
            trim.Solid(post+Up*.176f,V(.438,.132,.436),shadow);
            trim.Solid(post+Up*2.431f,V(.309,.093,.305),ivory);
            basework.Solid(V(side*5.37,.281,-3.15),V(.065,.586,6.3),Colors.White);
            trim.Solid(V(side*5.384,.59,-3.15),V(.125,.066,6.3),ivory);
            Casement(trim,side,-1.72,1.61f,ivory);
            Casement(trim,side,-4.68,1.24f,ivory);
        }
        basework.Build(house,Brick);
        var glazing=new ShaderMaterial{Shader=Load<Shader>("Materials/BungalowWindows.gdshader")};
        glazing.SetShaderParameter("daylight",Load<Texture2D>("World/kloppenheim_05.hdr"));
        windows?.Add(glazing);
        _panes.Build(house,glazing,false);
        // Fascia returns, gutter lips and rafter tails cast real edge shadows.
        for(int s=-1;s<=1;s+=2) {
            var rake=X.Rotated(Z,-s*.24f);
            var lip=Up.Rotated(Z,-s*.24f);
            var fascia=V(s*2.85,3.51,.679);
            trim.Solid(fascia+lip*.099f,rake*6.02f,lip*.061f,Z*.045f,Accent);
            trim.Solid(fascia-lip*.093f,rake*6.01f,lip*.063f,Z*.052f,ivory);
            trim.Solid(V(s*5.731,2.864,-3.16),V(.126,.222,7.46),ivory);
            trim.Solid(V(s*5.821,2.856,-3.16),V(.099,.13,7.48),shadow);
            for(int k=0;k<17;k++)trim.Solid(V(s*5.5,2.774,.15-k*.39),V(.406,.119,.066),ivory);
            var down=V(s*5.378,0,.113);
            trim.Rod(down+Up*.091f,down+Up*2.39f,.055,ivory);
            trim.Rod(down+Up*2.39f,V(s*5.849,2.834,.113),.058,ivory);
        }
        // Recessed front door panels, a brass mail slot and a porch light.
        foreach(double y in new[]{.474,1.054})foreach(double x in new[]{-.544,-.13}) {
            trim.Solid(V(x,y,.251),V(.352,.515,.032),Accent*.67f);
            trim.Solid(V(x,y,.266),V(.294,.444,.03),Accent*1.12f);
        }
        trim.Solid(V(-.335,1.309,.276),V(.299,.065,.037),ColorOf("b59556"));
        trim.Solid(V(.583,1.538,.18),V(.239,.047,.242),ColorOf("31393b"));
        trim.Solid(V(.583,1.908,.18),V(.258,.057,.257),ColorOf("333635"));
    }

    void Casement(Scenery trim,int side,double z,float width,Color frame)
    {
        var center=V(side*5.42,1.72,z);
        var outwards=X*side;
        var right=-Z*side;
        trim.Solid(center-outwards*.047f,V(.076,1.356,width+.202),frame);
        trim.Solid(center-Up*.686f,V(.212,.083,width+.315),frame);
        trim.Solid(center+outwards*.021f,V(.049,1.18,.052),frame);
        trim.Solid(center+outwards*.021f+Up*.185f,V(.049,.051,width),frame);
        _panes.Panel(center,right*width,Up*1.174f,new Color(.19f,_lot*.25f,width*.25f));
    }
}
