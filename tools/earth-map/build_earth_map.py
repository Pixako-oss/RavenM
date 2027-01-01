"""
Draws the Earth board of the classic Conquest, and says which land belongs to which city.

Needs Python 3 with numpy, scipy and Pillow, and these files from Natural Earth (public domain) in one folder:
https://github.com/nvkelso/natural-earth-vector/tree/master/geojson
    ne_10m_admin_0_countries, ne_50m_admin_1_states_provinces, ne_10m_lakes, ne_10m_rivers_lake_centerlines,
    ne_10m_geography_regions_polys, ne_10m_glaciated_areas, ne_50m_urban_areas

Usage: python build_earth_map.py <folder with the .geojson files> <RavenM/assets> [large]

Writes earth.jpg (the picture) and earth.regions (the owner of each pixel). The projection must match EarthBoard.cs.
With "large" it writes earth_large.jpg instead, the picture of the strategy mode. It is twice as sharp and has no regions.
Then it also leaves earth_land.png, which says what is land, in the folder with the .geojson files for build_earth_grid.py.
"""
import json
import math
import os
import struct
import sys

import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage

WIDTH = 1824
LEFT, NORTH, SOUTH = -169.0, 76.0, -56.0
SAMPLES = 2
SEA = 255


def mercator(latitude):
    return math.log(math.tan(math.pi / 4 + math.radians(latitude) / 2))


SCALE = WIDTH / (2 * math.pi)
HEIGHT = round((mercator(NORTH) - mercator(SOUTH)) * SCALE)

# The cities of the Conquest, in the order of EarthBoard.cs. The lands only have to make a good board, and say nothing about real borders.
CITIES = ["new_york", "los_angeles", "mexico_city", "sao_paulo", "buenos_aires", "london", "paris", "moscow", "istanbul", "cairo",
          "lagos", "nairobi", "cape_town", "dubai", "mumbai", "beijing", "hong_kong", "tokyo", "singapore", "sydney"]
COUNTRIES = {
    "new_york": "USA CAN BMU SPM",
    "los_angeles": "",
    "mexico_city": "MEX GTM BLZ SLV HND NIC CRI PAN CUB JAM HTI DOM PRI BHS TCA CYM VIR VGB AIA MAF SXM BLM KNA ATG MSR DMA LCA VCT BRB GRD "
                   "USG CNM CLP BJN SER",
    "sao_paulo": "BRA COL VEN GUY SUR ECU TTO CUW ABW BRI",
    "buenos_aires": "ARG CHL URY PRY BOL PER FLK SGS SPI",
    "london": "GBR IRL IMN JEY GGY ISL FRO GRL NOR SWE DNK",
    "paris": "FRA ESP PRT AND MCO DEU BEL NLD LUX CHE LIE AUT ITA SMR VAT MLT CZE SVK POL SVN HRV HUN GIB",
    "moscow": "RUS BLR UKR EST LVA LTU FIN ALD MDA KAZ KAB UZB TKM KGZ TJK",
    "istanbul": "TUR GRC BGR ROU SRB KOS MKD ALB MNE BIH CYP CYN CNM ESB WSB GEO ARM AZE SYR",
    "cairo": "EGY LBY DZA TUN SDN ISR PSX JOR LBN BRT",
    "lagos": "NGA BEN TGO GHA CIV LBR SLE GIN GNB GMB SEN MRT MLI NER BFA TCD CMR CAF GNQ GAB COG STP CPV MAR SAH",
    "nairobi": "KEN TZA UGA RWA BDI SDS ETH ERI DJI SOM SOL COD SYC",
    "cape_town": "ZAF LSO SWZ NAM BWA ZWE MOZ ZMB MWI AGO MDG COM MUS SHN",
    "dubai": "ARE OMN YEM SAU QAT BHR KWT IRQ IRN AFG",
    "mumbai": "IND PAK KAS NPL BTN BGD LKA MDV IOT",
    "beijing": "CHN MNG PRK",
    "hong_kong": "HKG MAC TWN PHL VNM LAO PGA SCR",
    "tokyo": "JPN KOR MNP GUM",
    "singapore": "SGP MYS IDN BRN THA MMR KHM TLS IOA",
    "sydney": "AUS NZL PNG SLB VUT NCL FJI TON WSM ASM KIR TUV NRU FSM MHL PLW NFK NIU COK WLF PYF PCN CSI ATC",
}
# Large countries are split along their own provinces.
PROVINCES = {
    ("USA", "los_angeles"): "Washington|Oregon|California|Nevada|Idaho|Montana|Wyoming|Utah|Colorado|Arizona|New Mexico|Alaska|Hawaii",
    ("CAN", "los_angeles"): "British Columbia|Alberta|Yukon|Northwest Territories|Saskatchewan",
    ("CHN", "hong_kong"): "Guangxi|Guizhou|Fujian|Guangdong|Hainan|Hunan|Jiangxi|Yunnan|Zhejiang",
}
# Longitude, latitude, both sizes and strength of land that is dry, but not marked as a desert.
DRY = [(-112, 38, 9, 7, .75), (-104, 27, 6, 6, .7), (-69, -44, 5, 8, .8), (-70, -22, 4, 8, .8), (65, 45, 17, 6, .7), (57, 32, 12, 7, .8),
       (45, 6, 6, 6, .7), (133, -25, 14, 7, .8), (88, 36, 12, 6, .65), (102, 43, 12, 5, .7), (-3, 39, 5, 3, .35), (20, -25, 7, 6, .6),
       (0, 17, 25, 4, .6), (28, 15, 12, 4, .6), (-40, -9, 4, 4, .5), (45, 25, 12, 9, .8), (70, 28, 5, 5, .6), (38, 38, 8, 3, .3),
       (43, 34, 8, 4, .6), (-76.5, -12, 1.8, 5, .8), (67, 25.5, 3, 2.5, .75)]


def main(source, target, kind=None):
    # Pixels of the picture for each one of the normal size.
    detail = 2 if kind == "large" else 1
    width, height = WIDTH * detail * SAMPLES, HEIGHT * detail * SAMPLES
    scale = SCALE * detail * SAMPLES

    def load(name):
        with open(os.path.join(source, name + ".geojson"), encoding="utf-8") as file:
            for feature in json.load(file)["features"]:
                if feature["geometry"]:
                    yield {k.lower(): v for k, v in feature["properties"].items()}, feature["geometry"]

    def project(line):
        line = np.array([p[:2] for p in line], dtype=float)
        # The map starts at the Bering Strait, so that no land is cut in two.
        if line[:, 0].max() < LEFT + 0.5:
            line[:, 0] += 360
        latitude = np.radians(np.clip(line[:, 1], -85, 85))
        x = np.radians(line[:, 0] - LEFT) * scale
        y = (mercator(NORTH) - np.log(np.tan(np.pi / 4 + latitude / 2))) * scale
        return np.stack([x, y], axis=1)

    def polygons(geometry):
        return [geometry["coordinates"]] if geometry["type"] == "Polygon" else geometry["coordinates"]

    def fill(array, geometry, value):
        for polygon in polygons(geometry):
            rings = [project(ring) for ring in polygon]
            low = np.maximum(np.floor(rings[0].min(axis=0)).astype(int) - 1, 0)
            high = np.minimum(np.ceil(rings[0].max(axis=0)).astype(int) + 2, (width, height))
            if (high <= low).any():
                continue
            mask = Image.new("1", tuple(int(v) for v in high - low))
            draw = ImageDraw.Draw(mask)
            for i, ring in enumerate(rings):
                draw.polygon([tuple(p) for p in ring - low], fill=1 if i == 0 else 0)
            array[low[1]:high[1], low[0]:high[0]][np.array(mask)] = value

    # Who owns what.
    owner = {code: city for city, codes in COUNTRIES.items() for code in codes.split()}
    country = np.zeros((height, width), np.uint16)
    province = np.zeros((height, width), np.uint16)
    region = np.full((height, width), SEA, np.uint8)
    for i, (properties, geometry) in enumerate(load("ne_10m_admin_0_countries")):
        code = properties["adm0_a3"]
        if code in ("ATA", "ATF", "HMD", "UMI"):
            continue
        fill(country, geometry, i + 1)
        fill(region, geometry, CITIES.index(owner[code]))
    land = country > 0

    split = {(code, name): city for (code, city), names in PROVINCES.items() for name in names.split("|")}
    found = set()
    whole = {}
    for i, (properties, geometry) in enumerate(load("ne_50m_admin_1_states_provinces")):
        fill(province, geometry, i + 1)
        key = (properties["adm0_a3"], properties["name"])
        if key in split:
            found.add(key)
            whole[i + 1] = CITIES.index(split[key])
    assert found == set(split), set(split) - found
    # Their coasts are less exact, so each spot of the country takes the closest province.
    codes = {i + 1: p["adm0_a3"] for i, (p, _) in enumerate(load("ne_10m_admin_0_countries"))}
    for code in {code for code, _ in PROVINCES}:
        here = country == next(i for i, c in codes.items() if c == code)
        names = {i + 1 for i, (p, _) in enumerate(load("ne_50m_admin_1_states_provinces")) if p["adm0_a3"] == code}
        mine = np.isin(province, list(names))
        nearest = ndimage.distance_transform_edt(~mine, return_distances=False, return_indices=True)
        province[here] = province[nearest[0], nearest[1]][here]
        for i, city in whole.items():
            region[here & (province == i)] = city

    # The parts of France in and around America belong to their neighbors.
    rows, columns = np.mgrid[0:height, 0:width]
    longitude = LEFT + np.degrees(columns / scale)
    latitude = np.degrees(2 * np.arctan(np.exp(mercator(NORTH) - rows / scale)) - np.pi / 2)
    overseas = (region == CITIES.index("paris")) & (longitude < -30)
    region[overseas & (latitude < 8)] = CITIES.index("sao_paulo")
    region[overseas & (latitude >= 8)] = CITIES.index("mexico_city")

    # Water.
    lakes = np.zeros((height, width), bool)
    for properties, geometry in load("ne_10m_lakes"):
        if properties["scalerank"] <= 5:
            fill(lakes, geometry, True)
    # The smallest islands would look like lamps with a glowing coast.
    parts, _ = ndimage.label(land)
    sizes = np.bincount(parts.reshape(-1))
    large_land = land & (sizes[parts] > 150 * detail * detail)
    if detail == 1:
        sea_distance = ndimage.distance_transform_edt(~large_land) / SAMPLES
    else:
        # The left and the right edge meet.
        rim = 150 * detail * SAMPLES
        sea_distance = ndimage.distance_transform_edt(~np.pad(large_land, ((0, 0), (rim, rim)), mode="wrap"))[:, rim:-rim] / SAMPLES / detail

    random = np.random.default_rng(7)

    def noise(size):
        field = ndimage.gaussian_filter(random.standard_normal((height // 4, width // 4)), size * detail, mode="wrap")
        field = ndimage.zoom(field / field.std(), (height / (height // 4), width / (width // 4)), order=1)
        return field[:height, :width]

    def mix(a, b, amount):
        return a + (np.array(b, float) - a) * np.clip(amount, 0, 1)[..., None]

    picture = np.empty((height, width, 3), float)
    picture[:] = (20, 39, 58)
    picture = mix(picture, (44, 82, 108), np.exp(-sea_distance / 22) * 0.55)
    picture = mix(picture, (96, 142, 160), np.exp(-sea_distance / 3.0) * 0.6)
    for step, strength in ((10, 0.05), (30, 0.06)):
        across = np.abs((longitude + step / 2) % step - step / 2) * math.radians(1) * scale < SAMPLES / 2
        meters = np.abs((latitude + step / 2) % step - step / 2) * math.radians(1) * scale / np.cos(np.radians(latitude)) < SAMPLES / 2
        picture = mix(picture, (190, 220, 235), (across | meters) * strength)

    # Flat colors by climate, without any relief.
    rough = noise(3) * 0.6 + noise(12) * 0.8
    band = np.abs(latitude + rough * 1.2)
    stops = [0, 10, 18, 27, 36, 46, 56, 64, 70, 78]
    colors = np.array([(58, 96, 48), (70, 106, 52), (122, 128, 70), (118, 126, 74), (104, 122, 70), (92, 116, 66), (72, 98, 62), (82, 98, 72),
                       (122, 122, 102), (150, 150, 138)], float)
    ground = np.stack([np.interp(band, stops, colors[:, i]) for i in range(3)], axis=-1)
    desert = np.zeros((height, width), bool)
    ice = np.zeros((height, width), bool)
    for properties, geometry in load("ne_10m_geography_regions_polys"):
        if properties["featurecla"] == "Desert" and properties["name"] not in ("CAATINGAS", "PUNJAB", "Big Bend"):
            fill(desert, geometry, True)
    for properties, geometry in load("ne_10m_glaciated_areas"):
        fill(ice, geometry, True)
    dry = ndimage.gaussian_filter(desert.astype(float), 9 * SAMPLES * detail)
    for x, y, w, h, strength in DRY:
        dry = np.maximum(dry, strength * np.exp(-((longitude - x) / w) ** 2 / 1.5 - ((latitude - y) / h) ** 2 / 1.5))
    ground = mix(ground, (190, 164, 110), dry * (0.95 + rough * 0.12))
    ground = mix(ground, (208, 184, 130), (dry - 0.7) * 1.6 * (0.6 + rough * 0.4))
    ground = mix(ground, (222, 230, 234), ndimage.gaussian_filter(ice.astype(float), SAMPLES * detail * 0.7) * 0.95)
    ground *= (1 + rough * 0.035)[..., None]
    towns = np.zeros((height, width), bool)
    for properties, geometry in load("ne_50m_urban_areas"):
        fill(towns, geometry, True)
    ground = mix(ground, (206, 198, 180), towns * 0.55)

    # Rivers.
    rivers = Image.new("L", (width, height))
    draw = ImageDraw.Draw(rivers)
    for properties, geometry in load("ne_10m_rivers_lake_centerlines"):
        rank = properties["scalerank"]
        if rank > 6 or not properties["featurecla"].startswith("River"):
            continue
        lines = [geometry["coordinates"]] if geometry["type"] == "LineString" else geometry["coordinates"]
        for line in lines:
            draw.line([tuple(p) for p in project(line)], fill=int(255 - rank * 24), width=(3 if rank <= 3 else 2) + detail - 1, joint="curve")
    ground = mix(ground, (58, 104, 134), np.array(rivers) / 255.0)
    ground = mix(ground, (48, 88, 114), lakes * 1.0)

    def borders(ids, size):
        edge = np.zeros((height, width), bool)
        for axis in (0, 1):
            a = [slice(None)] * 2
            b = [slice(None)] * 2
            a[axis], b[axis] = slice(1, None), slice(None, -1)
            a, b = tuple(a), tuple(b)
            different = (ids[a] != ids[b]) & land[a] & land[b]
            edge[a] |= different
            edge[b] |= different
        return ndimage.binary_dilation(edge, iterations=size) if size else edge

    ground = mix(ground, (30, 34, 28), borders(province, 0) * 0.22)
    ground = mix(ground, (24, 26, 22), borders(country, 0) * 0.62)
    if detail == 1:
        ground = mix(ground, (12, 14, 16), borders(region, 1) * 0.85)
    picture[land] = ground[land]
    coast = land & ~ndimage.binary_erosion(land, iterations=1, border_value=1)
    picture = mix(picture, (16, 24, 28), coast * 0.55)

    picture = picture.reshape(height // SAMPLES, SAMPLES, width // SAMPLES, SAMPLES, 3).mean(axis=(1, 3))
    Image.fromarray(np.clip(picture + 0.5, 0, 255).astype(np.uint8)).save(
        os.path.join(target, "earth.jpg" if detail == 1 else "earth_large.jpg"), quality=90 if detail == 1 else 85, subsampling=0, optimize=True)
    if detail > 1:
        # Any land in a pixel counts, so that small islands are not lost.
        small = land.reshape(height // SAMPLES, SAMPLES, width // SAMPLES, SAMPLES).sum(axis=(1, 3)) >= 2
        Image.fromarray(small).save(os.path.join(source, "earth_land.png"))
        return

    # The most common owner of the samples. Land wins, so that small islands are not lost.
    small = region.reshape(HEIGHT, SAMPLES, WIDTH, SAMPLES).swapaxes(1, 2).reshape(HEIGHT, WIDTH, -1)
    small = np.sort(small, axis=2)
    small = small[:, :, 1]

    # Pairs of an owner and a length, where a length over 127 takes several bytes.
    flat = small.reshape(-1)
    starts = np.concatenate([[0], np.flatnonzero(np.diff(flat)) + 1, [flat.size]])
    data = bytearray(struct.pack("<HH", WIDTH, HEIGHT))
    for start, end in zip(starts[:-1], starts[1:]):
        data.append(int(flat[start]))
        length = int(end - start)
        while length > 127:
            data.append(length & 127 | 128)
            length >>= 7
        data.append(length)
    with open(os.path.join(target, "earth.regions"), "wb") as file:
        file.write(data)
    print(WIDTH, HEIGHT, {name: int((flat == i).sum()) for i, name in enumerate(CITIES)})


if __name__ == "__main__":
    main(*sys.argv[1:])
