# Ignite UI for Blazor examples

Samples embedded in the Ignite UI for Blazor documentation and listed in the samples browser. They build against the published NuGet packages, not the library source: `IgniteUI.Blazor.Trial` for the full product and `IgniteUI.Blazor.GridLite` for the Grid Lite samples.

## Layout

- `samples/<group>/<component>/<sample>/` — one Blazor WebAssembly app per sample, holding only its sources: `App.razor` holds the sample, plus `Program.cs`, data classes (`*Data.cs`, `Services/`), and `wwwroot/` styles and scripts. `scripts/sample-project.mjs` generates the project files (`BlazorClientApp.csproj`, `BlazorClientApp.sln`, `Properties/launchSettings.json`, `_Imports.razor`, `wwwroot/index.html`) from `templates/project/`, and they are git-ignored. `node scripts/sample-project.mjs run <group>/<component>/<sample>` generates them and runs the sample.
- `browser/` — the samples browser: `IgBlazorSamples.Client` (WebAssembly) and `IgBlazorSamples.Server` (Blazor Server). `IgBlazorSamples.Gulp` [copies the samples into them](browser/IgBlazorSamples.Gulp/readme.md) and the copies are git-ignored, so change a sample in `samples/`, never in `browser/`.
- `templates/sample/` — the starting point for a new sample (steps in its `ReadMe-DEV.md`).
- `templates/project/` — the project files `scripts/sample-project.mjs` generates for every sample. It picks the packages, theme, styles and scripts from what the sample uses.
- `azure-pipelines/` — deployment builds of the samples browser; nothing runs on pull requests.

## Rules

- Many chart, gauge, geographic map and data grid samples (Grid, Tree Grid, Hierarchical Grid, Pivot Grid, Data Grid) are authored in [igniteui-xplat-examples](https://github.com/IgniteUI/igniteui-xplat-examples) as `samples/<group>/<component>/<sample>.json` and exported here. When a sample has such a source, change it there too, so the next export keeps the change.
- Package versions change only in the `packageUpgrades` array of `browser/IgBlazorSamples.Gulp/tasks/gulp-samples.js`, applied to `templates/project/BlazorClientApp.csproj` and the browser projects with `npx gulp updateIG`. Never edit a version in a `.csproj` by hand: the next `updateIG` run reverts it.
- Commit only a sample's sources. Never commit its project files or a per-sample readme: `node scripts/sample-project.mjs check` fails on them, and the `check-samples` workflow runs it on every pull request.

## Sample code

Component usage follows the [Ignite UI for Blazor skills](https://github.com/IgniteUI/igniteui-blazor/tree/master/skills), for example the [form controls reference](https://github.com/IgniteUI/igniteui-blazor/blob/master/skills/igniteui-blazor-components/references/form-controls.md) for binding. The rules below add what samples need on top.

- **Bind state.** Bind value and form controls to a typed field (`@bind-Value="size"`) rather than an inline value, and give options C# values (`Value="@("small")"`). Derive whatever depends on the value from that field, with a computed property or `@bind-Value:after`, rather than handling events with custom logic. Binding also lets Razor infer a generic component's type arguments, so the sample doesn't spell them out.
- **Refs** are for methods and API calls the scenario actually needs. Prefer bound state: pass parameters from fields rather than assigning them through a ref, and drop refs nothing uses.
- **Defaults.** Don't set a parameter to its default value (`LabelPosition="ToggleLabelPosition.After"`), unless the sample contrasts it with another value.
- **State lives in C#.** Remove an item from the collection the markup renders, not from the DOM with a script. When a removal takes focus with it, move focus on, as `inputs/chip/overview` does.
- **Forms.** Use a native `<form>` or an `EditForm`, and rely on its built-in behavior as far as possible: native submit and reset buttons, and the form's submit and reset events where the sample needs to react.
- **Styles** go in `wwwroot/index.css`. The generated `wwwroot/index.html` links every `wwwroot/*.css` file, and the samples browser inlines it into the page and shows it in the CSS tab. There the sample shares the page with the browser's own UI and theme, so start every selector with the sample's root class (`.sample span`, `.sample igc-color-picker`), never a bare element or component, and don't rely on the theme the generated `index.html` links: the browser loads its own (Bootstrap by default) and the docs can switch it. Size components with CSS, like any other element. Usually the layout decides it: a flex or grid container sizes and aligns the components in it. For an explicit size, give the component a `class` and target it from `index.css`.
- **Modules.** Register with a plain `builder.Services.AddIgniteUIBlazor()`, since components load their own module on first render. List a module only when nothing loads it on render: a feature module that adds behavior to a component (`IgbDataChartInteractivityModule`, `IgbDataChartAnnotationModule`, the `*FullModule` bundles), or the module of an `igc-*` element a sample's script creates. Chart, map and gauge samples haven't had this pass yet; leave their lists as they are.
- **Scripts** in `wwwroot/*.js` are ES modules. The generated `index.html` and the samples browser load a script as a module when it has an `import` or `export` statement. Scripts import `registerScript` and `html` from `./_content/IgniteUI.Blazor/api.js` rather than using the deprecated `igRegisterScript` and `igTemplating.html` globals, so the page needs no `app.bundle.js`. `registerScript` defaults `shouldCall` to `false`; pass `true` only when the function's result is the script, such as a data source. A module's top-level names aren't globals, so assign anything the page calls by name (JS interop, an inline `onclick`) to `window`.

Branches, commits and pull requests: [.github/CONTRIBUTING.md](.github/CONTRIBUTING.md).
