"""Tileable linear masks for the pier. UV units are metres in the source meshes."""
import numpy as np

# World span of a repeat, then the material tints using that repeat.
concrete, block, brick, olive, siding = 0x999892, 0x898681, 0x976f5c, 0x658566, 0x536e60
iron, tar, timber, zinc, putty = 0x4b4c4c, 0x535657, 0xa58868, 0x798788, 0xb2a895
surfaces = {
    "Cast concrete": (4, (concrete, block, putty)),
    "Brick": (3, (brick, 0x896859, 0x685348)),
    "Ribbed sheet": (3, (olive, siding, zinc, 0x576f7e, 0x787d82)),
    "Painted steel": (3, (iron, tar, 0x254854, 0x394856, 0x8b3a28, 0x954a38,
                          0x466573, 0x3a6a63, 0x964934, 0x293940, 0xbfa254, 0x33716e,
                          0x99a3a3, 0xc8c5b8, 0xd5cfc2, 0x846251, 0x395265)),
    "Boards": (2, (timber, 0x8b735b)),
}


def tiles():
    rng = np.random.default_rng(403)
    size = 384
    y, x = (np.indices((size, size)) + .5) / size

    def noise(nx, ny=None):
        ny = ny or nx
        cell = rng.random((ny, nx)) - .5
        xx, yy = x*nx, y*ny
        u, v = xx.astype(int), yy.astype(int)
        a, b = xx-u, yy-v
        a, b = a*a*(3-2*a), b*b*(3-2*b)
        return sum(cell[(v+j) % ny, (u+i) % nx] * k * l
                   for i, k in enumerate([1-a, a]) for j, l in enumerate([1-b, b]))

    def image(values):
        return np.uint8(np.clip(values, 0, 255))

    grit = rng.standard_normal(x.shape)
    stain = noise(4)*24 + noise(14)*20 + noise(44)*18 + noise(112)*14
    u, v = x*2, y*2
    edge = np.minimum(abs(u-np.round(u)), abs(v-np.round(v)))
    paving = (208 + stain + grit*13 + noise(80)*22 - 35*np.exp(-edge*42)
              - 79*(edge < .005+grit*.001) + 16*((u % 1) < .011)
              - 23*(grit < -1.5) - 27*np.maximum(noise(6) - .18, 0)*3)
    yield "Cast concrete", image(paving)

    row = (y*24).astype(int)
    u = x*9 + (row % 2)*.5
    joint = np.minimum((u % 1)*2.66, (y*24) % 1)
    base = 211 + stain*.68 + grit*7 + rng.random((24, 9))[row, u.astype(int) % 9]*40 - 20
    yield "Brick", image(np.where(joint < .094, 165 + grit*9, base - 23*(joint < .16)))

    rib = (x*16) % 1
    shade = np.interp(rib, [0,.06,.14,.21,.27,.42,.84,.95,1], [125,140,250,247,214,210,202,178,125])
    yield "Ribbed sheet", image(shade + noise(85, 3)*24 + stain*.48 + grit*4)
    yield "Painted steel", image(224 + stain*.65 + grit*5 + noise(91, 4)*11 - 31*(noise(120) < -.37))
    yield "Boards", image(219 + noise(6, 95)*42 + noise(2, 160)*34 + grit*7
                          - 66*((y*12 % 1) < .047) + noise(2, 12)*48)
