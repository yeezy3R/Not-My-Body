"""Character specs (all original designs)."""

HERO_BUS = dict(skin='skin2', hair='side', hair_c='brown_d', top='shirt', top_c='white', legs_c='navy',
                shoe_c='brown_d', acc=['tie', 'belt'], tie_c='red', h=1, seed=3)
HERO_BUS_T = dict(HERO_BUS, hair='spiky', thought=True, tie_c='pink')

HERO_BAKERY = dict(skin='skin1', hair='curly', hair_c='gray_l', top='cardigan', top_c='lilac', top2='cream',
                   legs='skirt', legs_c='brown', tights='skin1', shoe_c='red_d',
                   acc=['glasses', 'earrings', 'necklace'], glasses_c='red_d', h=-1, age='old', rosy=True, seed=5)
HERO_BAKERY_T = dict(HERO_BAKERY, thought=True, top_c='purple', hair='afro', seed=6)

HERO_SELF = dict(skin='skin3', hair='messy', hair_c='out', top='hoodie', top_c='teal', top2='white',
                 legs_c='blue_d', shoe_c='white', acc=[], seed=7)

BAKER = dict(skin='skin4', hair='buzz', hair_c='brown_d', top='shirt', top_c='cream', legs_c='gray_d',
             shoe_c='ink', acc=['apron', 'mustache'], hat='toque', wide=True, seed=8)

EXTRAS = [
    dict(skin='skin5', hair='afro', hair_c='out', top='tshirt_print', top_c='yellow', top2='red', legs_c='blue',
         short_sleeve=True, acc=['bag'], bag_c='green_d', h=0),
    dict(skin='skin1', hair='long', hair_c='orange', top='stripes', top_c='navy', top2='white', legs='skirt',
         legs_c='red_d', shoe_c='ink', acc=['earrings'], h=0),
    dict(skin='skin3', hair='bald', hair_c='gray', top='jacket', top_c='brown', top2='cream', legs_c='brown_d',
         acc=['beard', 'glasses'], wide=True, h=0),
    dict(skin='skin2', hair='ponytail', hair_c='brown_l', top='hoodie', top_c='pink', top2='white', legs_c='gray_d',
         shoe_c='white', acc=[], h=-2, big_eyes=True),
    dict(skin='skin4', hair='short', hair_c='out', top='shirt', top_c='blue', legs_c='gray_d', acc=['bag', 'glasses'],
         bag_c='ink', h=1),
    dict(skin='skin1', hair='bun', hair_c='gray', top='cardigan', top_c='green_d', top2='cream', legs='skirt',
         legs_c='navy', acc=['glasses', 'necklace'], h=-1, age='old', rosy=True),
    dict(skin='skin5', hair='buzz', hair_c='out', top='jacket', top_c='green', top2='yellow_l', legs_c='navy',
         acc=['scarf'], scarf_c='orange', h=1),
    dict(skin='skin2', hair='bob', hair_c='red_d', top='dress', top_c='teal', legs='skirt', shoe_c='yellow',
         acc=['bag'], bag_c='pink', h=0, rosy=True),
    dict(skin='skin3', hair='short', hair_c='brown_d', top='tshirt_print', top_c='red', top2='white', legs_c='blue',
         short_sleeve=True, shoe_c='white', hat='cap', hat_c='blue', acc=[], h=-2),
    dict(skin='skin1', hair='messy', hair_c='yellow', top='stripes', top_c='purple', top2='lilac', legs_c='out',
         acc=['scarf'], scarf_c='cyan', h=0),
    dict(skin='skin4', hair='long', hair_c='out', top='shirt', top_c='orange', legs_c='brown', shoe_c='brown_d',
         acc=['earrings', 'belt'], h=0),
    dict(skin='skin2', hair='short', hair_c='gray_l', top='jacket', top_c='navy', top2='white', legs_c='gray',
         acc=['mustache'], wide=True, h=-1, age='old'),
    dict(skin='skin3', hair='short', hair_c='brown', top='hoodie', top_c='gray', top2='white', legs_c='blue_d',
         hat='beanie', hat_c='red', shoe_c='lime', acc=[], h=0),
    dict(skin='skin5', hair='curly', hair_c='brown_d', top='cardigan', top_c='yellow', top2='white', legs='skirt',
         legs_c='green_d', acc=['necklace', 'watch'], h=-1, rosy=True),
]
for i, e in enumerate(EXTRAS):
    e.setdefault('seed', 20 + i)

# ---- fase 3: cabeleireiro (personagens originais) ----
# herói antes do corte: cabelo comprido e desarrumado
HERO_SALON = dict(skin='skin2', hair='long', hair_c='brown_d', top='hoodie', top_c='lilac', top2='white',
                  legs_c='navy', shoe_c='ink', acc=[], h=0, seed=40)
HERO_SALON_T = dict(HERO_SALON, thought=True, top_c='purple', seed=41)
# o mesmo herói com o corte mal feito (estilos novos no hair_mask)
HERO_SALON_MULLET = dict(HERO_SALON, hair='mullet_bad', seed=42)
HERO_SALON_MIDDLE = dict(HERO_SALON, hair='middle_bad', seed=43)
HERO_SALON_T_MULLET = dict(HERO_SALON_T, hair='mullet_bad', seed=44)
HERO_SALON_T_MIDDLE = dict(HERO_SALON_T, hair='middle_bad', seed=45)
# cabeleireiro: normal e versão boss
BARBER = dict(skin='skin4', hair='buzz', hair_c='gray', top='shirt', top_c='teal', legs_c='ink',
              shoe_c='brown_d', acc=['apron', 'mustache'], apron_c='white', wide=True, seed=50)
BARBER_T = dict(BARBER, thought=True, top_c='red', hair_c='gray_d', acc=['apron', 'mustache_big', 'brows'],
                seed=51)

# fase 4: parque (corredor de t-shirt, faixa na cabeça; no pensamento, cabelo espetado e cores fortes)
HERO_PARK = dict(skin='skin3', hair='short', hair_c='ink', top='shirt', top_c='teal', short_sleeve=True,
                 legs_c='gray_d', shoe_c='orange', hat='headband', hat_c='red', acc=['watch'], h=0, seed=50, tired=True)
HERO_PARK_T = dict(HERO_PARK, thought=True, hair='spiky', top_c='cyan', seed=51)

# fase 5: doentes da sala de espera (mais variedade: idades, tamanhos, acessórios de doente)
PATIENTS = [
    dict(skin='skin1', hair='bun', hair_c='gray_l', top='cardigan', top_c='pink', top2='cream', legs='skirt',
         legs_c='brown', acc=['glasses', 'necklace'], h=-2, age='old', rosy=True, seed=70),
    dict(skin='skin5', hair='buzz', hair_c='out', top='hoodie', top_c='orange', top2='white', legs_c='gray_d',
         shoe_c='white', acc=['mask'], h=1, seed=71),
    dict(skin='skin3', hair='bald', hair_c='gray', top='shirt', top_c='white', legs_c='brown_d',
         acc=['bandage', 'beard'], wide=True, h=0, seed=72),
    dict(skin='skin2', hair='ponytail', hair_c='yellow', top='tshirt_print', top_c='lime', top2='white', legs_c='blue',
         short_sleeve=True, shoe_c='pink', acc=['plaster'], h=-3, big_eyes=True, seed=73),
    dict(skin='skin4', hair='afro', hair_c='brown_d', top='jacket', top_c='navy', top2='cream', legs_c='ink',
         acc=['sling', 'watch'], h=1, seed=74),
    dict(skin='skin1', hair='bob', hair_c='brown', top='stripes', top_c='red', top2='white', legs='skirt',
         legs_c='navy', shoe_c='ink', acc=['thermometer', 'earrings'], h=0, rosy=True, seed=75),
    dict(skin='skin2', hair='short', hair_c='gray', top='jacket', top_c='brown', top2='yellow_l', legs_c='gray',
         hat='cap', hat_c='green_d', acc=['mustache', 'eyepatch'], wide=True, h=-1, age='old', seed=76),
    dict(skin='skin3', hair='long', hair_c='purple', top='hoodie', top_c='gray_d', top2='lilac', legs_c='blue_d',
         acc=['mask', 'earrings'], h=0, seed=77),
    dict(skin='skin5', hair='curly', hair_c='out', top='dress', top_c='yellow', legs='skirt', shoe_c='red_d',
         acc=['bag', 'glasses'], bag_c='teal', glasses_c='red_d', h=-1, seed=78),
    dict(skin='skin4', hair='messy', hair_c='orange', top='shirt', top_c='blue', legs_c='navy', shoe_c='orange',
         hat='beanie', hat_c='purple', acc=['scarf', 'freckles'], scarf_c='yellow', h=-3, big_eyes=True, seed=79),
]

# fase 5: sala de espera (constipado, de casaco e cachecol; no pensamento, cores fortes)
HERO_WAIT = dict(skin='skin4', hair='short', hair_c='brown_d', top='jacket', top_c='green', top2='cream',
                 legs_c='navy', shoe_c='brown_d', hat='beanie', hat_c='orange', acc=['scarf'], scarf_c='red',
                 h=0, rosy=True, ashamed=True, seed=60)   # com vergonha da tosse: cara corada, olhos em baixo
HERO_WAIT_T = dict(HERO_WAIT, thought=True, top_c='lime', hat_c='yellow', seed=61)
