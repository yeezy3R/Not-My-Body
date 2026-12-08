"""Generate ALL art for Not My Body. Run from project root:  python tools/art/generate.py"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
ROOT = os.path.abspath(os.path.join(HERE, '..', '..'))
OUT_DIR = os.path.join(ROOT, 'Assets', 'Art')

from PIL import Image  # noqa: E402
import characters as ch  # noqa: E402
import specs  # noqa: E402
import backgrounds as bg  # noqa: E402
import props as pr  # noqa: E402
import ui  # noqa: E402
from pix import strip  # noqa: E402

written = []


def save(img, sub, name):
    if not isinstance(img, Image.Image):
        img = img.img()
    d = os.path.join(OUT_DIR, sub)
    os.makedirs(d, exist_ok=True)
    p = os.path.join(d, name)
    img.save(p)
    written.append((f'{sub}/{name}', img.size))
    return img


def characters():
    save(ch.render(specs.HERO_BUS, 'real', .5), 'Characters', 'hero_bus.png')
    save(ch.render(specs.HERO_BUS_T, 'thought', 1.0), 'Characters', 'hero_bus_thought.png')
    save(ch.render(specs.HERO_BAKERY, 'real', .5), 'Characters', 'hero_bakery.png')
    save(ch.render(specs.HERO_BAKERY_T, 'thought', 1.0), 'Characters', 'hero_bakery_thought.png')
    save(ch.render(specs.HERO_SELF), 'Characters', 'hero_self.png')
    save(ch.render(specs.BAKER, 'real', .4), 'Characters', 'npc_baker.png')
    for i, e in enumerate(specs.EXTRAS, 1):
        save(ch.render(e, 'real', .4, look=True, react=True), 'Characters', f'extra_{i:02d}.png')
    # fase 3: cabeleireiro
    save(ch.render(specs.HERO_SALON, 'real', .5), 'Characters', 'hero_salon.png')
    save(ch.render(specs.HERO_SALON_T, 'thought', 1.0), 'Characters', 'hero_salon_thought.png')
    save(ch.render(specs.HERO_SALON_MULLET, 'real', .5), 'Characters', 'hero_salon_mullet.png')
    save(ch.render(specs.HERO_SALON_MIDDLE, 'real', .5), 'Characters', 'hero_salon_middle.png')
    save(ch.render(specs.HERO_SALON_T_MULLET, 'thought', 1.0), 'Characters', 'hero_salon_thought_mullet.png')
    save(ch.render(specs.HERO_SALON_T_MIDDLE, 'thought', 1.0), 'Characters', 'hero_salon_thought_middle.png')
    save(ch.render(specs.BARBER, 'real', .4), 'Characters', 'npc_barber.png')
    save(ch.render(specs.BARBER_T, 'thought', 1.0), 'Characters', 'npc_barber_thought.png')
    # fase 4: parque (13 frames: slide no 12; a versão suja de lama é a do real depois da poça)
    save(ch.render(specs.HERO_PARK, 'real', .5, slide=True), 'Characters', 'hero_park.png')
    save(ch.render(specs.HERO_PARK, 'real', .5, slide=True, mud=True), 'Characters', 'hero_park_muddy.png')
    save(ch.render(specs.HERO_PARK_T, 'thought', 1.0, slide=True, mud='low'), 'Characters', 'hero_park_thought.png')
    # fase 5: sala de espera
    save(ch.render(specs.HERO_WAIT, 'real', .5), 'Characters', 'hero_wait.png')
    save(ch.render(specs.HERO_WAIT_T, 'thought', 1.0), 'Characters', 'hero_wait_thought.png')
    for i, e in enumerate(specs.PATIENTS, 1):
        save(ch.render(e, 'real', .4, look=True, react=True), 'Characters', f'patient_{i:02d}.png')


def backgrounds():
    for name, f in bg.ALL.items():
        save(f(), 'Backgrounds', f'{name}.png')


def props():
    S = 'Props'
    save(strip([pr.roller_frame(0), pr.roller_frame(1)]), S, 'roller.png')
    save(strip([pr.bread_frame(i) for i in range(7)]), S, 'bread_monster.png')
    save(strip([pr.croissant_frame(i) for i in range(7)]), S, 'croissant_monster.png')
    save(strip([pr.baguette_frame(i) for i in range(7)]), S, 'baguette_monster.png')
    save(strip([pr.faucet(0), pr.faucet(1)]), S, 'faucet.png')
    for name, f in [('obstacle_suitcase', pr.suitcase), ('obstacle_bag', pr.bag), ('obstacle_dog', pr.dog),
                    ('obstacle_umbrella', pr.umbrella), ('obstacle_puddle', pr.puddle), ('bus_seat', pr.bus_seat),
                    ('obstacle_banana', pr.banana), ('obstacle_backpack', pr.backpack), ('obstacle_groceries', pr.groceries),
                    ('seat_arrow', pr.seat_arrow), ('hose_nozzle', pr.hose_nozzle), ('water_drop', pr.water_drop),
                    ('crumb', pr.crumb), ('bread_good', pr.bread_good), ('bread_wrong', pr.bread_wrong), ('bread_bonus', pr.bread_bonus),
                    ('bubble', pr.bubble), ('bubble_dots', pr.bubble_dots), ('zzz', pr.zzz),
                    ('confetti', pr.confetti), ('star', pr.star), ('dust', pr.dust), ('sweat', pr.sweat),
                    ('barber_chair', pr.barber_chair), ('waiting_chair', pr.waiting_chair), ('waiting_bench2', lambda: pr.waiting_bench(2)), ('waiting_bench3', lambda: pr.waiting_bench(3)), ('cloud', pr.cloud), ('refund_money', pr.refund_money),
                    ('coat_rack', pr.coat_rack), ('cap', pr.cap),
                    ('park_rock', pr.park_rock), ('park_rock_b', pr.park_rock_b), ('park_rock_c', pr.park_rock_c), ('park_bench', pr.park_bench),
                    ('tree_branch', pr.tree_branch), ('tree_branch_b', pr.tree_branch_b), ('car', pr.car), ('finish_arch', pr.finish_arch),
                    ('mud_puddle', pr.mud_puddle), ('footprint', pr.footprint), ('stamina_icon', pr.stamina_icon)]:
        save(f(), S, name + '.png')
    save(pr.hands('bus'), S, 'hands_bus.png')
    save(pr.hands('bakery'), S, 'hands_bakery.png')
    save(pr.hands('salon'), S, 'hands_salon.png')
    save(pr.hands('park'), S, 'hands_park.png')
    save(pr.hands('wait'), S, 'hands_wait.png')
    for name, f in [('cough_ring', pr.cough_ring), ('cough_needle', pr.cough_needle), ('anger', pr.anger)]:
        save(f(), S, name + '.png')
    save(strip([pr.fight_cloud_frame(i) for i in range(3)]), S, 'fight_cloud.png')
    save(strip([pr.bird_frame(0), pr.bird_frame(1)]), S, 'bird.png')


def uis():
    S = 'UI'
    save(ui.panel(), S, 'panel.png')
    save(ui.button(False), S, 'button.png')
    save(ui.button(True), S, 'button_pressed.png')
    save(ui.button(hover=True), S, 'button_hover.png')
    save(ui.shame_icon(), S, 'shame_icon.png')
    save(ui.logo(), S, 'logo.png')
    save(ui.soon_salon(), S, 'soon_salon.png')
    save(ui.soon_class(), S, 'soon_class.png')
    save(ui.soon_presentation(), S, 'soon_presentation.png')
    save(ui.report_stamp(), S, 'report_stamp.png')
    save(ui.itch_icon(), S, 'itch_icon.png')
    save(ui.github_icon(), S, 'github_icon.png')
    save(ui.book_icon(), S, 'book_icon.png')


def previews():
    """4x contact sheets in tools/art/_preview/ for eyeballing."""
    pv = os.path.join(HERE, '_preview'); os.makedirs(pv, exist_ok=True)
    groups = {}
    for rel, size in written:
        groups.setdefault(rel.split('/')[0], []).append(rel)
    for g, rels in groups.items():
        ims = [Image.open(os.path.join(OUT_DIR, r)).convert('RGBA') for r in rels]
        W = max(max(i.width for i in ims), 330)
        H = sum(i.height + 4 for i in ims)
        sheet = Image.new('RGBA', (W, H), (112, 128, 124, 255)); y = 0
        for i in ims:
            sheet.alpha_composite(i, (0, y)); y += i.height + 4
        sheet.resize((W * 4 if g != 'Backgrounds' else W * 2, H * 4 if g != 'Backgrounds' else H * 2),
                     Image.NEAREST).save(os.path.join(pv, f'sheet_{g}.png'))


if __name__ == '__main__':
    characters(); backgrounds(); props(); uis(); previews()
    for rel, size in written:
        print(f'{rel:45s} {size[0]}x{size[1]}')
    print(len(written), 'files')
