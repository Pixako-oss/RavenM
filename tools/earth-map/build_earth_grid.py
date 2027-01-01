"""
Says for each small square of the Earth board whether it is land or sea, and which biome it has. The real-time strategy mode
moves its units on it.

Needs Python 3 with numpy, scipy and Pillow, and ne_10m_geography_regions_polys.geojson and ne_10m_glaciated_areas.geojson from
Natural Earth (public domain): https://github.com/nvkelso/natural-earth-vector/tree/master/geojson
Reads earth_land.png from the same folder, so run build_earth_map.py with "large" first.

Usage: python build_earth_grid.py <folder with the .geojson files> <RavenM/assets> [<picture to check the result>]

Writes earth.grid: columns and rows as 16 bits each, then one byte for each square, all compressed with deflate.
Bit 0 is land, bit 1 is sea (a canal is both), and the biome is in the bits above. The biomes must match EarthGrid.cs.
"""
import json
import math
import os
import struct
import sys
import zlib

import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage

from build_earth_map import DRY, LEFT, NORTH, SCALE, WIDTH, mercator

STEP = 4
LAND, WATER = 1, 2
TEMPERATE, DESERT, SNOW, JUNGLE = range(4)

# Longitude and latitude of lines that a ship can pass, and troops too.
CANALS = [
    [(32.3, 31.6), (32.5, 29.6), (33.1, 28.5), (34.0, 27.4), (34.9, 26.9)],  # Suez, and the gulf next to it
    [(-79.9, 9.9), (-79.4, 8.5)],  # Panama
    [(26.0, 40.0), (26.7, 40.4), (28.0, 40.7), (29.0, 41.0), (29.2, 41.6)],  # Dardanelles and Bosporus
]
# Straits that are too narrow for the grid. Only ships pass.
STRAITS = [
    [(-3.0, 49.8), (0.3, 50.4), (1.5, 51.05), (2.6, 51.9)],  # Dover
    [(-7.0, 35.95), (-4.5, 36.0)],  # Gibraltar
    [(10.8, 58.0), (11.3, 56.4), (11.0, 55.3), (11.2, 54.4), (13.0, 54.6)],  # Denmark
    [(42.3, 14.0), (43.1, 12.8), (43.6, 12.2), (45.0, 12.0)],  # Red Sea
    [(55.0, 26.0), (56.5, 26.6), (57.0, 25.5)],  # Hormuz
    [(100.0, 4.0), (101.5, 2.5), (103.3, 1.2), (104.6, 1.25)],  # Malacca
    [(141.0, 41.5), (140.0, 41.2)],  # Tsugaru
    [(-5.6, 54.0), (-5.2, 55.2)],  # Irish Sea
    [(15.9, 37.6), (15.6, 38.3)],  # Messina
]

# Islands with a city that are too small to be found. They are two squares wide.
ISLANDS = [(-157.9, 21.4)]  # Oahu


def main(source, target, preview=None):
    land = np.array(Image.open(os.path.join(source, "earth_land.png")).convert("1"))
    height, width = land.shape
    # Pixels for each one of the normal size.
    detail = width // WIDTH
    scale = SCALE * detail

    def project(points):
        return [(math.radians(x - LEFT) * scale, (mercator(NORTH) - mercator(y)) * scale) for x, y in points]

    def mask(name, accept):
        image = Image.new("1", (width, height))
        draw = ImageDraw.Draw(image)
        with open(os.path.join(source, name + ".geojson"), encoding="utf-8") as file:
            for feature in json.load(file)["features"]:
                properties = {k.lower(): v for k, v in feature["properties"].items()}
                geometry = feature["geometry"]
                if not geometry or not accept(properties):
                    continue
                for polygon in [geometry["coordinates"]] if geometry["type"] == "Polygon" else geometry["coordinates"]:
                    draw.polygon(project([(x, min(85, max(-85, y))) for x, y, *_ in polygon[0]]), fill=1)
        return np.array(image)

    columns, rows = width // STEP, height // STEP
    cells = land[:rows * STEP, :columns * STEP].reshape(rows, STEP, columns, STEP)
    part = cells.mean(axis=(1, 3))
    grid = np.where(part >= 0.5, LAND, WATER).astype(np.uint8)

    def draw_lines(lines, size):
        image = Image.new("1", (columns, rows))
        draw = ImageDraw.Draw(image)
        for line in lines:
            points = [(x / STEP, y / STEP) for x, y in project(line)]
            draw.line(points, fill=1, width=size)
        # No step over a corner, so that nobody slips through.
        return ndimage.binary_dilation(np.array(image), np.array([[0, 0, 0], [0, 1, 1], [0, 0, 0]], bool))

    grid[draw_lines(STRAITS, 1)] = WATER
    grid[draw_lines(CANALS, 1)] = LAND | WATER

    # Single squares of land or of water only get in the way.
    for kind, other in ((LAND, WATER), (WATER, LAND)):
        parts, _ = ndimage.label(grid & kind > 0, np.ones((3, 3)))
        sizes = np.bincount(parts.reshape(-1))
        grid[(parts > 0) & (sizes[parts] < (3 if kind == LAND else 30) * detail) & (grid == kind)] = other

    for x, y in project(ISLANDS):
        column, row = round(x / STEP) - 1, round(y / STEP) - 1
        grid[row:row + 2, column:column + 2] = LAND

    x, y = np.meshgrid((np.arange(columns) + 0.5) * STEP, (np.arange(rows) + 0.5) * STEP)
    longitude = LEFT + np.degrees(x / scale)
    latitude = np.degrees(2 * np.arctan(np.exp(mercator(NORTH) - y / scale)) - np.pi / 2)

    desert = mask("ne_10m_geography_regions_polys", lambda p: p["featurecla"] == "Desert" and p["name"] not in ("CAATINGAS", "PUNJAB", "Big Bend"))
    dry = ndimage.gaussian_filter(desert.astype(float), 7 * detail)[:rows * STEP, :columns * STEP].reshape(rows, STEP, columns, STEP).mean(axis=(1, 3))
    for east, north, w, h, strength in DRY:
        dry = np.maximum(dry, strength * np.exp(-((longitude - east) / w) ** 2 / 1.5 - ((latitude - north) / h) ** 2 / 1.5))
    ice = mask("ne_10m_glaciated_areas", lambda p: True)
    icy = ndimage.gaussian_filter(ice.astype(float), 2 * detail)[:rows * STEP, :columns * STEP].reshape(rows, STEP, columns, STEP).mean(axis=(1, 3))

    biome = np.full((rows, columns), TEMPERATE, np.uint8)
    biome[np.abs(latitude) < 21] = JUNGLE
    biome[dry > 0.42] = DESERT
    # Winters are colder in the east of the continents, and mild in the west of Europe.
    cold = np.interp(longitude, [-169, -140, -100, -60, -20, 10, 30, 50, 90, 130, 191], [57, 56, 50, 49, 62, 61, 54, 51, 49, 47, 52])
    for x, y in project(ISLANDS):
        biome[round(y / STEP) - 1:round(y / STEP) + 1, round(x / STEP) - 1:round(x / STEP) + 1] = JUNGLE
    biome[(latitude > cold) | (latitude < -50) | (icy > 0.4)] = SNOW

    result = grid | biome << 2
    with open(os.path.join(target, "earth.grid"), "wb") as file:
        raw = struct.pack("<HH", columns, rows) + result.tobytes()
        packer = zlib.compressobj(9, zlib.DEFLATED, -15)
        file.write(packer.compress(raw) + packer.flush())

    if preview:
        colors = np.array([(96, 140, 70), (210, 180, 110), (230, 235, 240), (30, 90, 40)], np.uint8)
        picture = colors[biome]
        picture[grid == WATER] = (30, 50, 80)
        picture[grid == LAND | WATER] = (255, 0, 255)
        Image.fromarray(picture).resize((columns * 4, rows * 4), 0).save(preview)
    print(columns, rows)


if __name__ == "__main__":
    main(*sys.argv[1:])
