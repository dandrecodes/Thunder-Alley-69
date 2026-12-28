"""Build the offline comparison page from the game's original captures and photos.

Run with --complete after a full render to verify that every view is present.
The QA folder, earlier captures and reference photos stay outside the game.
"""
from argparse import ArgumentParser
from pathlib import Path
from urllib.parse import urlsplit
import json
import shutil

ROOT = Path(__file__).resolve().parents[1]
TOOLS = ROOT / 'Tools'
REALISM = ROOT / 'QA' / 'Realism'
ARCHIVE = ROOT / 'Art' / 'Review'
ANGLES = {'front': 1, 'side': 5, 'rear': 2, 'nose': 6, 'cockpit': 7}
BEFORE = (*ANGLES, 'motor', 'wheel')
WINDOWS = ('window-l','window-r','window-l-open','window-r-open','backlight')
FRONT_WINDOWS = ('vent-l','vent-r','vent-l-open','vent-r-open')
VIEWS = (*BEFORE, 'face','back','headon','tails','open','passenger','lids',
         'stripe','ajar','scoop','doorpaint','tailband','twins','cowl','well',
         'seat','headlamps','running','brakes','stock-under','stock-flange','stock-floor')
EXTRAS = {'mustang': ('dash','card-l','card-r','dials','radio'),
          'rambler': ('quarter-l','quarter-l-open','quarter-r','quarter-r-open'),
          '210': ('windshield','quarter','arch','headlight','belt','pulley','blower-belt','fan'),
          'charger': ('sail','rocker','filler')}
# Match the front and rear camera to the photograph. The optional three-quarter
# views and the end views are always available in the detail gallery.
OBLIQUE_FRONT = set('210 charger willys f100 belair delivery comet tempest custom avanti corvette cyclone rambler'.split())
OBLIQUE_REAR = set('falcon deuce dart willys f100 rambler elcamino biscayne catalina galaxie savoy avanti barracuda javelin 442'.split())
LINKS = {
    'willys': ('Willys grille identification', 'https://macsmotorcitygarage.com/mcg-car-spotters-guide-to-the-1937-to-1942-willys/'),
    'gto': ('1966 Pontiac GTO design', 'https://www.motorcities.org/story-of-the-week/2015/remembering-the-1966-pontiac-gto'),
    '210': ('Chevrolet engineering booklet', 'https://xr793.com/wp-content/uploads/2021/12/1955-Chevrolet-Engineering-Features-Booklet.pdf#page=17'),
    'amx': ('Quarter panel emblem', 'https://www.amclives.com/collections/exterior-body-panels-steel-fiberglass-emblems-glass-grilles-lenses-mirrors-stripes-decals-trim/products/american-performance-bullseye-grill-emblem-448-5319-1968-1969-amc-amx'),
    'corvette': ('Corvette coupe rear deck', 'https://corvetteclubofrhodeisland.com/wp-content/uploads/CCRI-MAY-2023-PUBLIC-compressed.pdf#page=41'),
    'firebird': ('Pontiac sales album', 'https://firstgenfirebird.org/1968-info/sales_manual/series/a-6/')
}


def records(path):
    return [s.split('|') for s in path.read_text(encoding='utf-8-sig').splitlines()
            if s.strip() and not s.startswith('#')]


def local(path):
    if not path.is_file():
        raise FileNotFoundError(path)
    return '../'+path.relative_to(ROOT).as_posix()


def sources():
    photos = {}
    def add(key, tag, path, url):
        parsed = urlsplit(url)
        if parsed.scheme not in ('https','http') or not parsed.hostname:
            raise ValueError(f'Invalid source for {key} {tag}')
        photos.setdefault(key,{})[tag] = dict(image=local(ROOT/path), url=url,
                                               site=parsed.hostname.removeprefix('www.'))
    for key,tag,path,url in records(ROOT/'Art/References/Sources.txt'):
        if key=='f100' and tag in ('3','4'):
            add(key, 'nose' if tag=='3' else 'cockpit', path, url)
    for key,tag,path,url in records(REALISM/'RearSources.txt'):
        if tag in ('open','detail'):
            add(key,tag,path,url)
    for entry in records(REALISM/'ProfileSources.txt'):
        add(*entry)
    for key,tag,path,url in records(REALISM/'FrontSources.txt'):
        if key=='mustang' and tag in ('cockpit','door'):
            add(key,tag,path,url)
        if key=='avanti' and tag=='front':
            add(key,'alternate',path,url)
    return photos


def vehicle(row, photos, hubs, notes, complete):
    key = row[0]
    refs = photos[key]
    coords = hubs[key]
    if len(coords)!=12 or any(tag not in refs for tag in ('front','side','rear')):
        raise ValueError(f'Missing reference or wheel center for {key}')
    for offset in (0,6):
        w,h,x,y,u,v = coords[offset:offset+6]
        if not (0<x<w and 0<u<w and 0<y<h and 0<v<h and abs(u-x)>.2*w):
            raise ValueError(f'Invalid profile coordinates for {key}')
    views, earlier, original = {}, {}, {}
    windows = () if key in ('deuce','pickup') else FRONT_WINDOWS + WINDOWS
    for angle in (*VIEWS,'screen','lamp-r','lamp-l-open',*windows,*EXTRAS.get(key,())):
        name = f'{key}-{angle}.png'
        image = ROOT/'QA/Fleet'/name
        # Preserve the older links used by Research.md and the truck notes.
        if angle in ('front','side','rear') or key=='f100' and angle in ANGLES:
            if image.is_file():
                shutil.copyfile(image, ARCHIVE/name)
            elif not complete:
                image = ARCHIVE/name
        if image.is_file() or complete:
            views[angle] = local(image)
        if angle in BEFORE:
            earlier[angle] = local(REALISM/'Before'/name)
        if angle in ANGLES:
            old = ROOT/'QA/Before'/f'{key}-{ANGLES[angle]}.png'
            if key=='f100':
                old = ROOT/'QA/Ford56/Before'/name
            saved = ARCHIVE/('before-'+old.name)
            if old.is_file():
                shutil.copyfile(old,saved)
            if saved.is_file():
                original[angle] = local(saved)
    if not all(tag in views for tag in ('front','side','rear')):
        raise ValueError(f'Missing main views for {key}')
    cameras = dict(front='front' if key in OBLIQUE_FRONT else 'headon',
                   rear='rear' if key in OBLIQUE_REAR else 'back')
    if key=='mustang':
        cameras['cockpit']='dash'
    # Preserve the older gallery comparisons. This pair uses the same
    # straight-on camera before and after the front and rear revisions.
    prior = {}
    for angle, shot in [('front', 'headon'), ('rear', 'back')]:
        saved = ROOT/'QA/Ends/Before'/f'{key}-{shot}.png'
        if saved.is_file() and shot in views:
            prior[angle] = local(saved)
    return dict(key=key, name=' '.join(row[1:4]), note=notes[key], prior=prior,
                dims=list(map(float,row[5:10])), views=views, before=earlier, archive=original,
                refs=refs, cams=cameras, hubs=coords, link=LINKS.get(key))


def build(complete=False):
    ARCHIVE.mkdir(parents=True,exist_ok=True)
    rows = records(ROOT/'Game/Data/vehicles.txt')
    notes = dict(records(TOOLS/'review_notes.txt'))
    hubs = {key:list(map(float,xy)) for key,*xy in records(REALISM/'HubCenters.txt')}
    refs = sources()
    ids = {row[0] for row in rows}
    if len(ids)!=len(rows) or any(set(table)!=ids for table in (notes,hubs,refs)):
        raise ValueError('Vehicle IDs differ between the catalogue, notes, hub centers or references.')
    cars = [vehicle(row,refs,hubs,notes,complete) for row in rows]
    template = (TOOLS/'review_template.html').read_text(encoding='utf-8-sig')
    data = json.dumps(cars,ensure_ascii=False,separators=(',',':')).replace('<',r'\u003c')
    if template.count('/* DATA */[]')!=1:
        raise ValueError('Missing vehicle data marker.')
    (ROOT/'Documents'/'Model review.html').write_text(template.replace('/* DATA */[]',data),encoding='utf-8')
    counts = {k:sum(len(car[k]) for car in cars) for k in ('views','before','archive','refs')}
    print(f"Checked {len(cars)} cars and wheel registrations, {counts['views']} current renders, "
          f"{counts['before']} earlier views, {counts['archive']} archive views and {counts['refs']} photos.")


if __name__=='__main__':
    parser = ArgumentParser()
    parser.add_argument('--complete',action='store_true')
    build(parser.parse_args().complete)
