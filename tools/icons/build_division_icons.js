// Makes RavenM/assets/division_icons.png from the list in RavenM/UI/DivisionIcons.cs.
//
//   npm install @iconify-json/mdi@1.2.3 playwright
//   node build_division_icons.js
//
// The drawings are from Material Design Icons (Apache 2.0), see THIRD_PARTY_NOTICES.md.
const fs = require('fs');
const path = require('path');
const { chromium } = require('playwright');

const COLUMNS = 10, CELL = 96, MARGIN = 5;
const root = path.join(__dirname, '..', '..', 'RavenM');
const code = fs.readFileSync(path.join(root, 'UI', 'DivisionIcons.cs'), 'utf8');
const names = code.match(/SHEET =\s*\{([^}]*)\}/)[1].match(/"([^"]+)"/g).map(x => x.slice(1, -1));
const { icons } = JSON.parse(fs.readFileSync(process.argv[2] || require.resolve('@iconify-json/mdi/icons.json'), 'utf8'));

(async () => {
    const missing = names.filter(x => !icons[x]);
    if (missing.length)
        throw new Error('Unknown icons: ' + missing.join(', '));
    const width = COLUMNS * CELL, height = Math.ceil(names.length / COLUMNS) * CELL;
    const browser = await chromium.launch();
    const page = await browser.newPage({ viewport: { width, height } });
    await page.setContent('<body style="margin:0;background:#000">' + names.map((name, i) =>
        `<svg style="position:absolute;left:${i % COLUMNS * CELL + MARGIN}px;top:${Math.floor(i / COLUMNS) * CELL + MARGIN}px;color:#fff"`
        + ` width="${CELL - 2 * MARGIN}" height="${CELL - 2 * MARGIN}" viewBox="0 0 24 24"><g>${icons[name].body}</g></svg>`).join(''));
    // Each of them as large as it fits.
    await page.evaluate(() => {
        for (const svg of document.querySelectorAll('svg')) {
            const box = svg.firstChild.getBBox();
            svg.setAttribute('viewBox', `${box.x} ${box.y} ${box.width} ${box.height}`);
        }
    });
    await page.screenshot({ path: path.join(root, 'assets', 'division_icons.png') });
    await browser.close();
})();
