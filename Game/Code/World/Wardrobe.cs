using Godot;
using static Bellflower.Shop;
namespace Bellflower;

internal static class Wardrobe
{
    // The combined meshes keep one draw per pose. Bind only that person's
    // original maps and share each material across road sections.
    static readonly Dictionary<int,ShaderMaterial> Groups=[];
    public static void Clear()=>Groups.Clear();
    static ShaderMaterial Make(string shader,int look)
    {
        var material=new ShaderMaterial {Shader=Load<Shader>($"Materials/{shader}.gdshader")};
        void Map(string key,string file)=>material.SetShaderParameter(key,Load<Texture2D>($"World/{file}.png"));
        Map("skin_tex",look switch {
            1=>"Cast_young_lightskinned_female_diffuse",2=>"Cast_young_darkskinned_male_diffuse",
            _=>"Driver_young_lightskinned_male_diffuse"});
        Map("garment_tex",look switch {
            0=>"Driver_male_casualsuit06_diffuse",1=>"Cast_female_casualsuit01_diffuse",
            _=>"Cast_male_casualsuit01_diffuse"});
        Map("shoe_tex","Driver_shoes01_diffuse");
        if(shader!="Driver") {
            Map("hair_tex",look switch {0=>"Driver_short02_diffuse",1=>"Cast_ponytail01_diffuse",_=>"Cast_short04_diffuse"});
            Map("eyes_tex","Driver_brown_eye");
            Map("brow_tex","Driver_eyebrow005");
            Map("lash_tex","Driver_eyelashes01");
        }
        material.SetShaderParameter("skin_detail",Load<Texture2D>("Materials/SkinDetail.png"));
        material.SetShaderParameter("twill",Load<Texture2D>("Materials/Twill.png"));
        material.SetShaderParameter("look",look);
        material.SetShaderParameter("complexion",ColorOf(look==2?"fff2e9":"d5bdb0"));
        return material;
    }
    public static ShaderMaterial Crowd(int look)
    {
        if(!Groups.TryGetValue(look,out var material))Groups[look]=material=Make("Crowd",look);
        return material;
    }
    public static ShaderMaterial Visitor(int look,Color dye,int id)
    {
        var material=Make("Visitor",look);
        material.SetShaderParameter("dye",dye);
        material.SetShaderParameter("style",(float)(id%6));
        return material;
    }
    public static ShaderMaterial Driver(bool player)
    {
        int key=player?4:5;
        if(Groups.TryGetValue(key,out var cached))return cached;
        var material=Make("Driver",0);
        material.SetShaderParameter("complexion",ColorOf(player?"cbb0a4":"b99889"));
        material.SetShaderParameter("dye",ColorOf(player?"395e72":"9b4932"));
        material.SetShaderParameter("style",player?0f:2f);
        return Groups[key]=material;
    }
}
