#!/usr/bin/env node
// Generates the project files of the samples in samples/ from templates/project/.
//
// A sample folder holds only its sources: App.razor, Components/, Program.cs,
// data classes (*.cs, Services/), and wwwroot/ styles and scripts. The files
// that make it a runnable project are generated, and git-ignored:
//
//   BlazorClientApp.csproj, BlazorClientApp.sln, Properties/launchSettings.json,
//   _Imports.razor, wwwroot/index.html
//
// Usage, from the repository root:
//
//   node scripts/sample-project.mjs run inputs/chip/overview    generate, then dotnet watch run
//   node scripts/sample-project.mjs generate [sample ...]       generate (every sample if none given)
//   node scripts/sample-project.mjs clean [sample ...]          delete the generated files, bin and obj
//   node scripts/sample-project.mjs check                       fail if project files are committed
//
// A sample is given by its path under samples/, e.g. inputs/chip/overview.
// The samples browser doesn't use these files; it copies only the sources.

import { spawn, execFileSync } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const SAMPLES = path.join(REPO, 'samples');
const TEMPLATE = path.join(REPO, 'templates', 'project');
const SHARED_PROJECT = path.join(REPO, 'browser', 'IgBlazorSamples.Shared', 'IgBlazorSamples.Shared.csproj');

// The files this script writes into each sample, relative to the sample folder.
export const GENERATED = [
    'BlazorClientApp.csproj',
    'BlazorClientApp.sln',
    'Properties/launchSettings.json',
    '_Imports.razor',
    'wwwroot/index.html',
];

// Files no sample folder may commit besides the generated ones.
const FORBIDDEN = new Set(['readme.md', 'readme.md.bak']);

const SKIP_DIRS = new Set(['bin', 'obj', 'node_modules']);

// Every sample uses these; GRID_LITE swaps the full product for Grid Lite.
const BASE_PACKAGES = [
    'IgniteUI.Blazor.Trial',
    'Microsoft.AspNetCore.Components.WebAssembly',
    'Microsoft.AspNetCore.Components.WebAssembly.DevServer',
    'System.Net.Http.Json',
];

// The same test the samples browser uses (gulp-samples.js) to load a script as a module.
const MODULE_RE = /^\s*(import\s*[\w{*'"]|export\s)/m;

// ─── Reading a sample ──────────────────────────────────────────────────────────

function toPosix(p) {
    return p.split(path.sep).join('/');
}

function listFiles(dir, filter = () => true) {
    const out = [];
    if (!fs.existsSync(dir)) return out;
    for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
        const full = path.join(dir, entry.name);
        if (entry.isDirectory()) {
            if (!SKIP_DIRS.has(entry.name)) out.push(...listFiles(full, filter));
        } else if (filter(full)) {
            out.push(full);
        }
    }
    return out;
}

export function findSamples() {
    const out = [];
    const walk = (dir) => {
        if (fs.existsSync(path.join(dir, 'App.razor'))) {
            out.push(dir);
            return;
        }
        for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
            if (entry.isDirectory() && !SKIP_DIRS.has(entry.name)) walk(path.join(dir, entry.name));
        }
    };
    walk(SAMPLES);
    return out.sort();
}

function resolveSample(arg) {
    const rel = toPosix(arg).replace(/^\.?\/?(samples\/)?/, '').replace(/\/+$/, '');
    const dir = path.isAbsolute(arg) ? arg : path.join(SAMPLES, rel);
    if (!fs.existsSync(path.join(dir, 'App.razor'))) {
        throw new Error(`Not a sample (no App.razor): ${arg}`);
    }
    return dir;
}

function readSample(dir) {
    const rel = toPosix(path.relative(SAMPLES, dir));
    const code = listFiles(dir, f => /\.(razor|cs)$/.test(f))
        .filter(f => path.basename(f) !== '_Imports.razor')
        .map(f => fs.readFileSync(f, 'utf8'))
        .join('\n');
    const markup = listFiles(dir, f => f.endsWith('.razor'))
        .map(f => fs.readFileSync(f, 'utf8'))
        .join('\n');
    const wwwroot = path.join(dir, 'wwwroot');
    const top = fs.existsSync(wwwroot)
        ? fs.readdirSync(wwwroot, { withFileTypes: true }).filter(e => e.isFile()).map(e => e.name).sort()
        : [];

    const gridLite = rel.startsWith('grids/grid-lite/');
    return {
        dir,
        rel,
        gridLite,
        // Grid Lite samples that also use other components need the Lite package.
        lite: gridLite && /<Igb(?!GridLite)[A-Z]/.test(markup),
        excel: /\bInfragistics\.Documents\.Excel\b/.test(code),
        fastDownload: fs.existsSync(path.join(dir, 'BlazorFastDownload.cs')),
        shared: /\bInfragistics\.Samples\.Shared\b/.test(code),
        tailwind: fs.existsSync(path.join(dir, 'package.json')),
        css: top.filter(f => f.endsWith('.css')),
        // BlazorFastDownloadFile.js is imported through JS interop, not loaded by the page.
        js: top.filter(f => f.endsWith('.js') && f !== 'BlazorFastDownloadFile.js')
            .map(f => ({ name: f, module: MODULE_RE.test(fs.readFileSync(path.join(wwwroot, f), 'utf8')) })),
    };
}

// ─── Generating the project files ──────────────────────────────────────────────

function packagesFor(s) {
    const packages = new Set(BASE_PACKAGES);
    if (s.gridLite) {
        packages.delete('IgniteUI.Blazor.Trial');
        packages.add('IgniteUI.Blazor.GridLite');
        packages.add('Microsoft.AspNetCore.Components');
        if (s.lite) packages.add('IgniteUI.Blazor.Lite');
    }
    if (s.excel) packages.add('IgniteUI.Blazor.Documents.Excel.Trial');
    return packages;
}

function csproj(s, template) {
    const packages = packagesFor(s);
    const found = new Set();
    // The template lists every package a sample can use, with its version; keep the ones this sample needs.
    let text = template.split('\n').filter(line => {
        const m = line.match(/<PackageReference Include="([^"]+)"/);
        if (!m) return true;
        found.add(m[1]);
        return packages.has(m[1]);
    }).join('\n');
    for (const p of packages) {
        if (!found.has(p)) throw new Error(`templates/project/BlazorClientApp.csproj has no PackageReference for ${p}`);
    }

    const extra = [];
    if (s.fastDownload) {
        extra.push(
            '  <PropertyGroup>',
            '    <!-- the [JSImport] interop in BlazorFastDownload.cs is generated as unsafe code -->',
            '    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>',
            '  </PropertyGroup>', '');
    }
    if (s.shared) {
        const ref = path.relative(s.dir, SHARED_PROJECT).split(path.sep).join('\\');
        extra.push(
            '  <ItemGroup>',
            `    <ProjectReference Include="${ref}" />`,
            '  </ItemGroup>', '');
    }
    if (s.tailwind) {
        extra.push(
            '  <!-- Builds wwwroot/index.css from src/index.css with Tailwind -->',
            '  <Target Name="RestoreTailwind" BeforeTargets="Build" Condition="!Exists(\'node_modules\')">',
            '    <Exec Command="npm install" />',
            '  </Target>',
            '  <Target Name="BuildTailwind" BeforeTargets="Build">',
            '    <Exec Command="npm run build:css" />',
            '  </Target>', '');
    }
    if (extra.length) text = text.replace('</Project>', extra.join('\n') + '</Project>');
    return text;
}

function indexHtml(s, template) {
    const styles = [];
    if (!s.gridLite || s.lite) {
        styles.push('_content/IgniteUI.Blazor/themes/light/bootstrap.css');
    }
    if (s.gridLite && !s.lite) {
        styles.push('_content/IgniteUI.Blazor.GridLite/themes/light/bootstrap.css');
    }
    if (!s.gridLite) {
        styles.push('_content/IgniteUI.Blazor/themes/grid/light/bootstrap.css');
    }
    if (s.shared) {
        styles.push('_content/Infragistics.Samples.Shared/css/switch.css', '_content/Infragistics.Samples.Shared/css/toggle.css');
    }
    // The sample's own styles last, so they override the theme; index.css after any other.
    styles.push(...s.css.filter(f => f !== 'index.css'), ...s.css.filter(f => f === 'index.css'));

    const scripts = [];
    if (s.excel) scripts.push('<script src="_content/IgniteUI.Blazor.Documents.excel/excel.js"></script>');
    scripts.push('<script src="_framework/blazor.webassembly.js"></script>');
    for (const js of s.js) {
        scripts.push(js.module ? `<script type="module" src="${js.name}"></script>` : `<script src="${js.name}"></script>`);
    }

    return template
        .replace('<!--{{styles}}-->', styles.map(href => `<link href="${href}" rel="stylesheet" />`).join('\n    '))
        .replace('<!--{{scripts}}-->', scripts.join('\n    '));
}

function loadTemplates() {
    const read = f => fs.readFileSync(path.join(TEMPLATE, f));
    return {
        csproj: read('BlazorClientApp.csproj').toString('utf8').replace(/\r\n/g, '\n'),
        sln: read('BlazorClientApp.sln'),
        launchSettings: read('Properties/launchSettings.json'),
        imports: read('_Imports.razor'),
        index: read('wwwroot/index.html').toString('utf8').replace(/\r\n/g, '\n'),
    };
}

export function projectFiles(dir, templates = loadTemplates()) {
    const s = readSample(dir);
    return {
        'BlazorClientApp.csproj': csproj(s, templates.csproj),
        'BlazorClientApp.sln': templates.sln,
        'Properties/launchSettings.json': templates.launchSettings,
        '_Imports.razor': templates.imports,
        'wwwroot/index.html': indexHtml(s, templates.index),
    };
}

function writeIfChanged(file, content) {
    const buf = Buffer.isBuffer(content) ? content : Buffer.from(content, 'utf8');
    if (fs.existsSync(file) && fs.readFileSync(file).equals(buf)) return;
    fs.mkdirSync(path.dirname(file), { recursive: true });
    fs.writeFileSync(file, buf);
}

export function generate(dirs) {
    const templates = loadTemplates();
    for (const dir of dirs) {
        for (const [rel, content] of Object.entries(projectFiles(dir, templates))) {
            writeIfChanged(path.join(dir, rel), content);
        }
    }
}

function clean(dirs) {
    for (const dir of dirs) {
        for (const rel of GENERATED) fs.rmSync(path.join(dir, rel), { force: true });
        const props = path.join(dir, 'Properties');
        if (fs.existsSync(props) && fs.readdirSync(props).length === 0) fs.rmdirSync(props);
        fs.rmSync(path.join(dir, 'bin'), { recursive: true, force: true });
        fs.rmSync(path.join(dir, 'obj'), { recursive: true, force: true });
    }
}

// ─── Check ─────────────────────────────────────────────────────────────────────

// Lists committed files under samples/ that don't belong there: generated project
// files, readmes, and files outside any sample folder.
export function checkSampleFiles() {
    const files = execFileSync('git', ['ls-files', '-z', 'samples'], { cwd: REPO, maxBuffer: 1 << 28 })
        .toString().split('\0').filter(Boolean);
    const roots = new Set(files.filter(f => f.endsWith('/App.razor')).map(f => f.slice(0, -'/App.razor'.length)));
    const generated = new Set(GENERATED.map(f => f.toLowerCase()));
    const problems = [];

    for (const file of files) {
        if (file === 'samples/README.md') continue;
        let root = null;
        for (let d = path.posix.dirname(file); d !== 'samples' && d !== '.'; d = path.posix.dirname(d)) {
            if (roots.has(d)) { root = d; break; }
        }
        if (!root) {
            problems.push(`${file}: not in a sample folder (a folder with App.razor)`);
            continue;
        }
        const rel = file.slice(root.length + 1).toLowerCase();
        if (generated.has(rel)) {
            problems.push(`${file}: generated by scripts/sample-project.mjs; don't commit it`);
        } else if (FORBIDDEN.has(rel)) {
            problems.push(`${file}: sample folders have no readme; see samples/README.md`);
        }
    }
    return problems;
}

// ─── CLI ───────────────────────────────────────────────────────────────────────

function main(argv) {
    const [command, ...args] = argv;
    const dirs = () => (args.length ? args.map(resolveSample) : findSamples());

    switch (command) {
        case 'generate': {
            const list = dirs();
            generate(list);
            console.log(`Generated the project files of ${list.length} sample(s).`);
            return;
        }
        case 'run': {
            if (args.length < 1) throw new Error('Usage: node scripts/sample-project.mjs run <sample> [dotnet watch args]');
            const dir = resolveSample(args[0]);
            generate([dir]);
            console.log(`Running ${toPosix(path.relative(REPO, dir))}`);
            const child = spawn('dotnet', ['watch', 'run', ...args.slice(1)], { cwd: dir, stdio: 'inherit', shell: process.platform === 'win32' });
            child.on('exit', code => process.exit(code ?? 0));
            return;
        }
        case 'clean': {
            const list = dirs();
            clean(list);
            console.log(`Cleaned ${list.length} sample(s).`);
            return;
        }
        case 'check': {
            const problems = checkSampleFiles();
            if (problems.length) {
                console.error(`Sample folders hold ${problems.length} file(s) that don't belong there:`);
                for (const p of problems) console.error(`  ${p}`);
                console.error('Sample folders hold only sources; scripts/sample-project.mjs generates the project files.');
                process.exit(1);
            }
            console.log('Sample folders hold no project files.');
            return;
        }
        default:
            console.log(fs.readFileSync(fileURLToPath(import.meta.url), 'utf8')
                .split('\n').filter(l => l.startsWith('//')).map(l => l.slice(3)).join('\n'));
            process.exit(command ? 1 : 0);
    }
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
    try {
        main(process.argv.slice(2));
    } catch (err) {
        console.error(err.message);
        process.exit(1);
    }
}
