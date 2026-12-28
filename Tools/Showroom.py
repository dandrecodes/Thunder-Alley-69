"""Copy original Godot screen captures into the offline screenshot gallery."""
from pathlib import Path
import json
import shutil
import struct

root = Path(__file__).resolve().parents[1]
target = root / 'Art' / 'Screens'
target.mkdir(exist_ok=True)
shots = []
tours = set()

def save_capture(code, capture):
    folder, name = capture.rsplit('/', 1)
    tours.add(folder)
    source = root / 'QA' / folder / (name + '.png')
    dest = target / (code + '.png')
    chosen = source if source.is_file() else dest
    # Keep the gallery capture when a quick 720p test reuses a camera name.
    if chosen == source and dest.is_file():
        with source.open('rb') as f:
            if f.read(24)[16:] == struct.pack('>II', 1280, 720):
                chosen = dest
    if not chosen.is_file():
        raise FileNotFoundError(f'Run the {folder} check to generate {source.name}.')
    with chosen.open('rb') as f:
        header = f.read(24)
        if header[:8] != b'\x89PNG\r\n\x1a\n' or struct.unpack('>II', header[16:]) not in ((1600, 900), (1440, 810)):
            raise ValueError(f'Unexpected screenshot size or format at {chosen}.')
    if chosen == source:
        shutil.copyfile(source, dest)
    return '../Art/Screens/' + dest.name

def show(code, capture, title, note, model=None):
    if any(d['id'] == code for d in shots):
        raise ValueError('Duplicate image ID ' + code)
    if model is None:
        model = 'f100' if 'f100' in capture or capture.startswith('WinShow/') else '210'
        if 'charger' in capture:
            model = 'charger'
    shots.append(dict(id=code, group=chapter, title=title, note=note, model=model, src=save_capture(code, capture)))

def compare(capture, other='Earlier model', current='Revised model'):
    shot = shots[-1]
    shot.update(old=save_capture('compare-' + shot['id'], capture), alternate=other, current=current)

chapter = '1956 Ford F-100'
show('ford', 'WinShow/Ford-Front', 'The short-bed Ford', 'Open the showroom with V on the title screen. The F-100 has a 272 Y-block V8, a three-speed gearbox and its own chassis parts.')
show('profile', 'WinShow/Ford-Side', 'The cab in profile', 'Look at the wraparound windshield, the step in the front edge of the door and the roof above the glass. Press 2 for this angle.')
show('cab', 'WinShow/Ford-Cabin', 'Behind the wheel', 'The curved speedometer sits above the column shift. Press C to sit in the cab and drag to look around.')
show('glovebox', 'WinShow/Ford-Glovebox', 'The passenger side', 'The lid follows the dashboard into the right corner. The heater sits below the glovebox. The engine wiring stays on the other side of the firewall.')
show('power', 'WinShow/Ford-Engine', 'Under the hood', 'Press I for the engine bay. The hinge carries the whole hood, including the badges and trim.')
show('tailgate', 'WinShow/Ford-Gate', 'A 78-inch bed', 'Press L to drop the tailgate. The boards, steel strips, inner panels and rolled bed rails stay in place.')
show('wheelhouse', 'WinShow/Ford-Bed', 'Looking into the box', 'The small rear window sits above the bench seat. From a detail view, press B to inspect the bed.')
show('truck-run', 'HandsTruck/Boulevard-Night-f100-7', 'Bellflower through the windshield', 'The working instruments, mirror and shift lever share the cab with the driver. The temperature warning is a reason to ease off.')
show('index', 'ThunderShow/Index', 'All 52 cars', 'Press V in the showroom to browse the roster. Inspect any car without spending money or changing your career.')

chapter = 'Home garage'
show('garage', 'FinishRoom/Garage-Lagoon', 'The first project', 'The Chevrolet faces into the workshop. The rear of the car lines up with the open door. Drag to orbit and scroll to zoom.')
show('garage-coast', 'CoastalGarage/Final/Wall-08', 'The path to the Pacific', 'This close-up looks through the garage door. Follow the handrail between the bungalows to see the sailboats beyond the bluff.')
compare('CoastalGarage/Before/porch', 'Earlier view', 'Coastal view')
show('bungalows', 'CoastalGarage/Final/Wall-09', 'Across the street', 'The house by the picket fence has cedar shingles, clapboard siding and brick porch columns. Look behind the pickup for a stucco wall and a tile roof.')
compare('CoastalGarage/Before/side', 'Earlier view', 'Coastal view')
show('title', 'ThunderShow/Entry-Title', 'Thunder Alley ’69', 'Press Enter to open the classifieds, or V to browse the showroom. Bellflower is still home to the garage, the Ledger and the Orbit Drive-In.')
show('service', 'WinWalls/Wall-00', 'Opposite the garage door', 'The trusses rest on the wall above the signs, test equipment and shelf. The diagonal braces stay between the two horizontal beams.')
show('shelf', 'WinWalls/Wall-01', 'Oil shelf and tester', 'Steel brackets support the shelf. The light hangs in the open space between the trusses.')
show('rafters', 'WinWalls/Wall-05', 'Looking up from the bay', 'The top of the timber frame meets the underside of the roof. The hanging lights have their own mounting points.')
show('bench', 'ClockWindows/Workbench', 'The workbench', 'Press V in the garage. Click the clock or press 1 to skip ahead. The phone connects you to buyers and sellers. The clipboard shows your best quarter-mile time in this car.')
compare('ClockWindows/NightBench', 'Night view', 'Morning view')
show('clock', 'ClockWindows/ReturnClock', 'The garage clock', 'Press Y to read the clock. After the 10:30 PM drag, the hands show 10:45 PM. Compare coolant temperatures before deciding whether to race again.')
compare('ClockWindows/AfternoonClock', 'Afternoon controls', 'Late-night controls')
show('office', 'WinWalls/Wall-06', 'The shop desk', 'A wire-cage fan turns beside the cash book. The balance and date follow the current career.')
show('rack', 'FinishRoom/Room-Rack', 'Parts and pennants', 'Use A and D to switch walls. Visit the parts rack to manage stock, choose paint and check the club standings.')

chapter = 'One summer night'
show('after-dark', 'ClockWindows/LateReturn', 'Home at 10:45 PM', 'The Chevy is back under the shop lights. Press B to compare the same garage that morning. Check the red clock on the tool wall and the lights across the street.')
compare('ClockWindows/Morning', 'Morning', 'Night')
show('dusk', 'ClockWindows/Sunset', 'Sunset in Bellflower', 'The afternoon shift ends at 3 PM. Press Y and choose Skip to evening to catch the low sun coming through the garage door.')
compare('ClockWindows/Afternoon', 'Afternoon', 'Sunset')
show('dinner', 'ClockWindows/Diner', 'Meet Frank for dinner', 'Visit the Orbit from the map. Arrive early and the clock skips to 7:30 PM. Frank offers a run at Harbor Dragway. You can negotiate the course and the bet.')
compare('ClockWindows/Rematch', 'Rematch after dark', 'First offer')
show('start-time', 'ClockWindows/StartTime', 'Pick your start time', 'Race after dark by default or press L to run at sunset. You can preview both times before you commit.')
compare('ClockWindows/GoldStart', 'Sunset entry', 'Night entry')
show('late-drag', 'ClockWindows/LateStart', 'One more pass', 'The same night, the Chevy lines up for a 10:30 PM drag. The clock gives you 15 minutes for the run and the trip back.')
compare('ClockWindows/LateSlip', 'Time slip', 'Starting line')
show('midnight', 'ClockWindows/LateClock', 'After midnight', 'It’s Sunday, July 13. The date has changed, but Saturday’s Ledger stays in the garage until you sleep.')
show('new-paper', 'ClockWindows/NextMorning', 'A buyer calls', 'Wake up at 8 AM with a fresh paper. Press G to hear an offer for a spare part you listed the day before.')

chapter = 'Paper and parts'
show('ledger', 'ResaleTour/03-Ledger', 'The Bellflower Ledger', 'Each career starts with a fresh selection. At least three cars on page one fit your $725 budget. Circle an ad to keep it for the next two editions.')
show('ledger-2', 'ResaleTour/03-Ledger-2', 'More cars and speed parts', 'Turn the page with the arrows or Page Down. Each edition lists 16 cars and 14 parts across two pages. Select an ad and press E to call the seller.')
show('project-ad', 'MixProjects/ProjectLedger', 'A find for the Comet', 'The Chevy is your active car. Look under the part names for a match for your Mercury Comet.')
show('project-part', 'MixProjects/ProjectSeller', 'Save it for later', 'Check the fit before you buy. You can put the part on your shelf now and install it when you switch cars.')
show('sell-car', 'ResaleWindows/CarAd', 'Put the Comet in the paper', 'Press G in the Ledger or garage. Pick a spare car, set your asking price and spend $5 to place the ad.')
show('sell-part', 'ResaleWindows/PartAd', 'Clear the shelf', 'Press 2 to browse spare parts. A parts ad costs $1. Keep the part until you agree on a price.')
show('buyer', 'ResaleWindows/Buyer', 'Denny calls about the Comet', 'Press E to accept or X to decline. To negotiate, choose a counteroffer and press C.')
show('comet-deal', 'ResaleWindows/Counter', 'A deal and a challenge', 'Denny agrees to $1,267. Confirm the sale to hand over the keys and all the parts on the car.')
show('reunion', 'ResaleWindows/Reunion', 'Your old car at the Orbit', 'Press K in the garage to meet the buyer. Denny brings the same red Comet you sold him.')
show('sold-slip', 'ResaleWindows/Rematch', 'The Comet wins', 'Denny beats the Chevy by 3.8 seconds on Bellflower Boulevard. He keeps the Comet for future races.')
show('inspection', 'PaperTour/05-Hood', 'Before you buy', 'Lift the hood before making an offer. A full test can uncover damage that a visual check misses.')
show('tools', 'FinishesTour/12-Tools', 'What fits the 265?', 'Each fitted part keeps its own condition and mileage. A replacement intake changes which carburetors will fit.')
show('bolts', 'FinishesTour/Install-Intake-17', 'Bolt down the manifold', 'Follow the marked sequence. Click the highlighted bolt or press E to complete the step.')
show('bare', 'FinishesTour/17-NoCarb', 'One part short', 'The two-barrel carburetor went to the shelf. The new intake needs a matching carburetor before the Chevy can run.')
show('linkage', 'FinishesTour/Install-Carb-04', 'Reconnect the linkage', 'The 600 CFM four-barrel is on the manifold. Finish the job before starting the engine.')
show('tune', 'FinishesTour/22-Rev', 'Listen to the idle', 'Use the vacuum gauge, plug reading and engine note to set the tune. Hold W to rev. This Chevy gained 22 hp from parts and tuning.')
show('paint', 'FinishesTour/24-Preview', 'At the paint counter', 'Try a new body color, roof and upholstery before spending the money.')

chapter = 'Bodywork'
show('grille', 'Fleet/210-nose', 'The 1955 Chevy grille', 'Follow the top edge under the hood. The chrome surround curves into the fenders and spreads toward the bumper. Press B to switch between versions.')
compare('FinishPass/DetailBefore/210-nose')
show('headlight', 'Fleet/210-headlight', 'Headlight and fender', 'The fender rolls around the sealed beam. Look at the curve above the headlight and the smaller parking light below it.')
compare('FinishPass/DetailBefore/210-headlight')
show('windshield', 'Fleet/210-windshield', 'Wraparound windshield', 'The windshield wraps around the dashboard. The front pillar leans back toward the vent window.')
compare('FinishPass/DetailBefore/210-windshield')
show('quarter', 'Fleet/210-quarter', 'Two-tone rear quarter', 'The diagonal trim follows the paint line up to the window molding. Above it, the roof trim follows the rear corner of the glass.')
compare('FinishPass/DetailBefore/210-quarter')
show('arch', 'Fleet/210-arch', 'Front wheel opening', 'The painted lip rises behind the bumper, curves over the tire and sweeps down toward the door.')
compare('FinishPass/DetailBefore/210-arch')
show('sail', 'Fleet/charger-sail', 'The 1968 Charger roof', 'The rear glass sits between the two pillars. The trim follows the vinyl roof down to the rear quarters.')
compare('FinishPass/DetailBefore/charger-sail')
show('filler', 'Fleet/charger-filler', 'Charger fuel cap', 'The smaller cap sits low on the curved shoulder, just clear of the trunk seam.')
compare('FinishPass/DetailBefore/charger-filler')
show('rocker', 'Fleet/charger-rocker', 'Charger door and sill', 'The lower door follows the body contour. The painted sill stays on the car when you open the door.')
compare('FinishPass/DetailBefore/charger-rocker')
show('stripe', 'Fleet/charger-stripe', 'Optional side stripe', 'Follow the two lines across the door seams. Both stop short of the wheel openings. The plain finish has no stripe.')
compare('FinishPass/StripeBefore/charger-stripe')

chapter = 'Crash damage'
show('impact', 'CrashWindows/05-Fender', 'A rail hit at the Foundry', 'The Mustang caught the rail with its right front fender. Press B to compare the crushed corner with the repair preview. In the garage, press X to inspect your car.', 'mustang')
compare('CrashWindows/06-Preview', 'Repair preview', 'Damaged fender')
show('impact-wheel', 'CrashWindows/06-Wheels', 'Behind the fender', 'Open Tools from the selected corner. This wheel has 67% of its life left. Straightening the fender leaves the wheel in the same condition.', 'mustang')
show('impact-truck', 'CrashModels/f100-RightFront', 'The Ford’s front corner', 'Look at the seam between the hood and the fender. A hard hit can bend the bumper, crack the headlight and push the fender toward the tire.')
compare('CrashModels/f100-RightFront-Preview', 'Repair preview', 'Damaged fender')
show('impact-door', 'CrashModels/comet-LeftDoor', 'A sideswipe on the Comet', 'Inspect the long scrape across the driver’s door. A hit here can dent the sheet metal while leaving the car’s mechanical parts intact.', 'comet')
compare('CrashModels/comet-LeftDoor-Preview', 'Repair preview', 'Damaged door')
show('impact-tail', 'CrashModels/charger-Rear', 'A rear hit on the Charger', 'Compare the trunk lid and the bumper. Check the exhaust and rear gears in Tools before the next run.')
compare('CrashModels/charger-Rear-Preview', 'Repair preview', 'Damaged rear end')

chapter = 'Alameda Auto Wrecking'
show('yard', 'YardWindows/02-Entry', 'The yard at sunset', 'From the garage, press M, Y, then W to walk the yard. Look for six numbered cars. Press B here to compare the wrecks with the first layout.', 'cougar')
compare('YardGallery/02-Entry', 'First layout', 'Current yard')
show('yard-office', 'NeonDay/04-Alameda', 'Walt’s parts office', 'The old enamel sign has chipped along the edges. Look under the counter for rust creeping up the corrugated panels. Press B to see the earlier office.', 'cougar')
compare('OfficeBefore/04-Alameda', 'Earlier office', 'Weathered office')
show('yard-ground', 'NeonDay/03-Ground', 'Tracks in the gravel', 'Follow the tire marks from the gate to the counter. Gravel covers the busiest stretch. You can still see cracked clay along the edges. Press B to compare the ground.', 'cougar')
compare('OfficeBefore/03-Ground', 'Earlier ground', 'Gravel and clay')
show('yard-neon', 'NeonRain/04-Alameda', 'Neon above the parts counter', 'Red-orange tubes spell out Alameda. Turquoise stars flank the name. Press B to see the painted sign from the same spot on a rainy night.', 'cougar')
compare('OfficeRain/04-Alameda', 'Painted sign', 'Neon sign')
show('yard-lamps', 'NeonNight/11-Neon', 'After dark at Alameda', 'Look up from the counter to see the glass bend into its sockets. Press B to see how the sign looks at sunset.', 'cougar')
compare('NeonGold/11-Neon', 'Sunset', 'After dark')
show('yard-reflection', 'NeonRain/13-Puddles', 'Neon in the tire ruts', 'The sign reflects in a puddle between the rows of wrecks. Press B to see the aisle on a dry night.', 'cougar')
compare('NeonNight/13-Puddles', 'Dry night', 'Rain at night')
show('yard-flicker', 'BuzzRain/03-Lit', 'A loose connection', 'Press B to see the E in Alameda flicker out. Watch its reflection in the puddle. In the game, walk up to the counter to hear the sign buzz.', 'cougar')
compare('BuzzRain/04-Dim', 'Dim E', 'Lit E')
show('yard-puddles', 'NeonShowers/10-Yard', 'Morning rain', 'Water gathers in the ruts and the low spots beside the cars. Press B to see the same stretch of gravel on a dry morning.', 'cougar')
compare('NeonDay/10-Yard', 'Dry morning', 'Morning rain')
show('yard-west', 'YardFootage/02-Stacks', 'A Falcon on a wagon', 'Follow the fence past A1. The crew has pulled the doors and wheels from these cars. Only the numbered bays have parts for sale.', 'falcon')
compare('YardStacks/04-Stack', 'Morning', 'Sunset')
show('yard-pickup', 'YardStacks/06-Pickup', 'Three high by the fence', 'The red F-100 rests on the crushed roof of the Ford below it. Look under the bed for the exposed axle and leaf springs.', 'f100')
show('yard-east', 'YardStacks/15-East-stack', 'A loose door', 'Across the yard, look for a door leaning against the delivery wagon. The broken glass is still in its frame.', 'belair')
show('yard-engine', 'YardWindows/03-Bay', 'Under the Cougar’s hood', 'Face the yellow Cougar and press E to open the hood. Check what fits your car. Press B here to see the engine after the carburetor and air cleaner come off.', 'cougar')
compare('YardWindows/09-Picked', 'Parts removed', 'Parts fitted')
show('yard-counter', 'YardWindows/08-Quote', 'Eleven dollars for the pair', 'The price covers the two-barrel carburetor and its oil-bath air cleaner. Pay Walt to put them on your garage shelf. Cancel to leave them on the car.', 'cougar')

chapter = 'Wear'
show('older-steel', 'Finishes/210-68-wheel', 'Fourteen years on the road', 'In 1969, this 1955 Chevy has 68% wear. Look for chipped paint and rust where the wheel opening meets the lower body.')
compare('Finishes/210-00-wheel', 'Fresh paint', 'Worn paint')
show('road-dirt', 'Finishes/charger-68-wheel', 'One year on the road', 'The 1968 Charger has the same 68% wear as the Chevy. Road dust, splashes and scuffs mark its paint. Steel stays rust-free through the first four years.')
compare('Finishes/charger-00-wheel', 'Fresh paint', 'Worn paint')
show('refit', 'Finishes/210-refitted-carb', 'A new carburetor', 'Compare the carburetor before and after replacement. The intake and valve covers keep their own wear.')
compare('Finishes/210-90-carb', 'Old carburetor', 'New carburetor')
show('respray', 'Finishes/210-repainted-engine', 'Fresh paint, tired engine', 'A respray restores the body finish. It leaves the worn engine and the replacement air cleaner alone.')
compare('Finishes/210-refitted-engine', 'Before paint', 'After paint')
show('fresh', 'Finishes/f100-00-exterior', 'Fresh paint', 'These four views show a 1956 F-100 at fixed levels of wear in the same garage.')
show('used', 'Finishes/f100-35-exterior', 'Everyday use', 'At 35% wear, the finish has lost some gloss. In a career, body condition and the wear on each part can differ.')
show('tired', 'Finishes/f100-68-exterior', 'Weathered paint', 'At 68% wear, compare the paint around the seams and the lower edges of the panels.')
show('rust', 'Finishes/f100-90-exterior', 'A project truck', 'The 90% example shows what an old finish can hide. Pay for an inspection before making an offer on a rough truck.')
show('clean-carb', 'Finishes/f100-00-carb', 'A fresh two-barrel', 'The same engine with fresh components. Compare the plated carburetor, distributor and valve covers in the next shot.')
show('old-carb', 'Finishes/f100-90-carb', 'The same parts at 90% wear', 'In a career, each part keeps its wear and mileage when you remove it. Check the part on the bench before fitting it to another vehicle.')

chapter = 'On the bench'
for slot, title, note in [
    ('Block', 'Chevy 265 V8', 'Compare the enamel on the valve covers and the finish on the air cleaner. Press B to switch between the worn and fresh engine.'),
    ('Carb', 'Two-barrel carburetor', 'Check the residue on the cast body and the dull brass fittings.'),
    ('Gearbox', 'Three-speed gearbox', 'Oil collects around the seams of the gearbox housing.'),
    ('Heads', 'Cylinder head', 'Look for carbon in the combustion chambers and discoloration around the valves.'),
    ('Pistons', 'Pistons and rings', 'Carbon darkens the piston crowns. The skirts below the rings keep more of their metallic sheen.'),
    ('Plugs', 'Spark plugs', 'Compare the threads and the porcelain insulators on each set of plugs.')
]:
    show('bench-' + slot.lower(), 'FinishParts/Compare-' + slot + '-78', title, note)
    compare('FinishParts/Compare-' + slot + '-00', 'Fresh part', 'Worn part')

chapter = 'Behind the wheel'
show('grip', 'PeopleFinal/210-hands', 'Hands on the wheel', 'The left hand carries a leather-strapped watch. Both thumbs rest inside the wheel, with the fingers curled behind the rim.')
compare('Cast/Before/210-hands', 'Earlier gloves', 'Current grip')
show('fingers', 'PeopleFinal/f100-fingers', 'A closer look at the grip', 'The passenger-side view shows how the fingers wrap around the F-100 wheel.')
show('driver', 'PeopleFinal/210-profile', 'In the Chevrolet', 'The shoulder, elbow and wrist move together as the driver turns. The door is hidden for this inspection.')
compare('Cast/Before/210-profile', 'Earlier driver', 'Current driver')
show('full-lock', 'PeopleFinal/210-lock', 'At full lock', 'The wheel slides through the hands on tight turns so the forearms stay clear of each other.')
compare('Cast/Before/210-lock', 'Earlier steering', 'Current steering')
chapter = 'Harbor Dragway'
show('strip', 'HarborNight/Harbor-Night-210-1', 'Race night at Harbor', 'The racing surface is 18 metres wide. The chase camera frames both cars at the line and follows yours down the strip.')
compare('HarborOld/Harbor-Night-210-1', 'Original strip', 'Wider strip')
show('stands', 'HarborNight/Harbor-Night-210-2', 'Under the lights', 'Watch the five amber bulbs from the driver’s seat. Each lane has its own countdown for bracket racing.')
show('harbor-sunset', 'HarborImpala/Harbor-Sunset-impala-1', 'The sunset heat', 'A 1964 Impala SS lines up beside a Mustang under the timing tower.')
show('harbor-pits', 'HarborNight/Harbor-Night-210-5', 'Beyond the stands', 'The club pits, water tower and port cranes line the middle of the course.')
show('harbor-clear', 'HarborDay/Harbor-Day-210-m302', 'The last 100 metres', 'The skyline now follows the sides of the strip. Press B to compare the same stretch before and after the change.')
compare('HarborBefore/Harbor-Day-210-m302', 'Original skyline', 'Clear lanes')
show('harbor-finish', 'HarborNight/Harbor-Night-210-m385', 'The quarter-mile stripe', 'The illuminated finish gantry spans both lanes. The bridge stands beyond the timing lights.')

chapter = 'Race night'
show('orbit', 'PeopleMeet/Invite', 'Meet Frank at the Orbit', 'Press M in the garage, then O. Frank walks up to your window with a bet. Take it, make a counteroffer or press N to meet someone else.')
show('bargain', 'PeopleMeet/Terms', 'Pick the road and the stakes', 'Press B to negotiate. Choose a course with 1–5. Use A and D to change your stake and E to make an offer.')
show('counter', 'PeopleMeet/Counter', 'Two ways to race Frank', 'Frank will match your $30 on the boulevard. At Harbor, you can risk $45 for a chance to win $118 with the extra drag racing prize money.')
show('terms', 'PeopleMeet/Agreed', 'Check the deal', 'A $30 street bet adds $30 to your wallet if you win. Lose or withdraw and it costs you $30. Enter takes you to the start. Esc takes you back to the conversation.')
show('slips', 'FinishesTour/37-Slips', 'Keep the time slips', 'The tuned Chevrolet ran 18.775 seconds at 71.2 mph. Compare the launch, reaction and trap speed before the next change.')
show('boulevard', 'HandsTruck/Boulevard-Night-f100-6', 'Bellflower Boulevard', 'The F-100 passes lit storefronts. Keep the truck in its lane on the approach to the bend.')
show('canyon', 'HandsNight/Canyon-Night-210-6', 'Canyon Road', 'Watch the curve signs and brake before the turn. Carrying too much speed into a bend can cost you the race and damage the car.')
show('foundry', 'HandsNight/Foundry-Night-210-2', 'The Foundry District', 'Press C to switch to the driver’s view. The mirror shows the other lane behind you.')
show('bluff', 'HandsNight/Bluff-Night-210-6', 'Moonlight on Bluff Run', 'Recorded events start at night by default. Practice uses the current light and leaves the clock and your car’s condition unchanged.')
show('sunset', 'WinCoast/Bluff-Sunset-210-8', 'The sunset run', 'Before dark, press L on the entry screen to choose sunset. This is the same coastal road with the light coming across the water.')

# Keep the earlier wall views separate from the 1600 x 900 Windows gallery.
for code, angle in [('service', '00'), ('shelf', '01'), ('rafters', '05')]:
    source = root / 'QA' / 'roofBefore' / ('Wall-' + angle + '.png')
    earlier = root / 'Art' / 'Review' / ('before-' + code + '.png')
    earlier.parent.mkdir(exist_ok=True)
    if source.is_file():
        shutil.copyfile(source, earlier)
    if earlier.is_file():
        shot = next(s for s in shots if s['id'] == code)
        shot['old'] = '../Art/Review/' + earlier.name

template = (root / 'Tools' / 'showroom_template.html').read_text(encoding='utf-8')
out = root / 'Documents' / 'Showroom.html'
out.write_text(template.replace('/* SHOTS */[]', json.dumps(shots, ensure_ascii=False)), encoding='utf-8')
print('Saved', len(shots), 'original captures from', ', '.join(sorted(tours)))
