"""Fetch credited CC0 art and OFL fonts for the local build, never at runtime."""
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
import hashlib, urllib.request, json, time

ROOT=Path(__file__).resolve().parents[1]
A=ROOT/'Game'/'Assets'
L=ROOT/'Documents'/'Licenses'
L.mkdir(parents=True,exist_ok=True)
def get(url):
    for i in range(4):
        try:
            req=urllib.request.Request(url,headers={'User-Agent':'BellflowerNightsLocalPrototype/1.0 (game art)'})
            with urllib.request.urlopen(req,timeout=50) as response:
                return response.read()
        except Exception:
            if i==3:raise
            time.sleep(2+i*2)

def fetch(path,info):
    if path.exists() and (type(info)==str or path.stat().st_size==info['size']):return
    path.parent.mkdir(parents=True,exist_ok=True)
    if type(info)==str:data=get(info)
    else:
        assert info['url'].startswith('https://dl.polyhaven.org/')
        data=get(info['url'])
        assert hashlib.md5(data).hexdigest()==info['md5'],path
    path.write_bytes(data)
    print(path.name,len(data),flush=True)

mats={'concrete_floor_worn_02':'2k','asphalt_02':'2k','brown_planks_04':'2k','wood_table_worn':'2k','rusty_metal_02':'1k','brown_leather':'1k','grey_plaster':'1k','dry_ground_01':'1k','rock_ground_02':'1k','concrete_pavement':'1k','raw_plank_wall':'1k','worn_asphalt':'1k','plywood':'1k','painted_metal_shutter':'1k','roof_tiles':'1k','white_plaster_02':'1k'}
skies=['small_workshop','qwantani_night_puresky','evening_road_01_puresky','kloppenheim_05']
objects=['metal_tool_chest','metal_toolbox','oil_tin','small_oil_can_01','industrial_wall_lamp','wooden_crate_01','metal_jerrycan_green','barrel_03','cardboard_box_01','metal_stool_02','tool_cart','metal_trash_can','desk_lamp_arm_01','hanging_industrial_lamp','tire_pump','island_tree_01','bar_chair_round_01','metal_office_desk','industrial_pipe_lamp']
def poly(name):
    files=json.loads(get('https://api.polyhaven.com/files/'+name))
    if name in mats:
        for part in ['Diffuse','nor_gl','Rough']:
            fetch(A/'Materials'/f'{name}_{part}.jpg',files[part][mats[name]]['jpg'])
    elif name in skies:
        fetch(A/'World'/(name+'.hdr'),files['hdri']['2k']['hdr'])
    else:
        bundle=files['gltf']['1k']['gltf']
        base=A/'Props'/name
        fetch(base/(name+'.gltf'),bundle)
        for key,info in bundle['include'].items():
            p=(base/key).resolve()
            assert p.is_relative_to(base)
            fetch(p,info)
fonts={'barlowcondensed':['BarlowCondensed-SemiBold','BarlowCondensed-Bold','BarlowCondensed-Regular','BarlowCondensed-ExtraBoldItalic'],'barlow':['Barlow-Medium','Barlow-Bold'],'yellowtail':['Yellowtail-Regular'],'unifrakturcook':['UnifrakturCook-Bold'],'librebaskerville':['LibreBaskerville[wght]','LibreBaskerville-Italic[wght]'],'caveat':['Caveat[wght]'],'barlowsemicondensed':['BarlowSemiCondensed-SemiBold'],'specialelite':['SpecialElite-Regular']}
def font(name):
    base=f'https://raw.githubusercontent.com/google/fonts/main/ofl/{name}/'
    if name in ('specialelite','yellowtail'):base=base.replace('/ofl/','/apache/')
    lic='LICENSE.txt' if name in ('specialelite','yellowtail') else 'OFL.txt'
    fetch(L/(name+'.txt'),base+lic)
    for filename in fonts[name]:
        fetch(A/'Fonts'/(filename.split('[')[0]+'.ttf'),base+filename.replace('[','%5B').replace(']','%5D')+'.ttf')
def main():
    errors=[]
    fetch(L/'godot.txt','https://raw.githubusercontent.com/godotengine/godot/4.8-stable/LICENSE.txt')
    fetch(L/'godot-copyright.txt','https://raw.githubusercontent.com/godotengine/godot/4.8-stable/COPYRIGHT.txt')
    names=[*mats,*skies,*objects]
    (L/'Art.txt').write_text('Models, textures and skies by Poly Haven creators. Released under CC0.\nhttps://polyhaven.com/license\n\n'+'\n'.join('https://polyhaven.com/a/'+name for name in names)+'\n\nFonts from https://github.com/google/fonts. See the included family licenses.\n',encoding='utf8')
    with ThreadPoolExecutor(max_workers=5) as pool:
        jobs={pool.submit(font if n in fonts else poly,n):n for n in [*fonts,*names]}
        for f,n in jobs.items():
            try: f.result()
            except Exception as e:errors.append((n,repr(e)))
    if errors:raise SystemExit(str(errors))
if __name__=='__main__':main()
