# Creating a sample

This folder is the starting point for a new sample. The [gulp tasks](../../browser/IgBlazorSamples.Gulp/readme.md) copy its `index.css` and shared data classes into the samples, so keep it current. A sample folder holds only its sources. `scripts/sample-project.mjs` generates the project files from [`templates/project/`](../project/), and they are git-ignored.

To add a sample:

1. Copy `Program.cs` and `wwwroot/index.css` to `samples/<group>/<component>/<sample-name>/`.
2. Write the sample in `App.razor` in that folder.
3. Put its data classes in `Services/`, in the `Infragistics.Samples` namespace. Copy only the shared classes from `Services/` here that the sample uses.
4. Put the scripts the sample needs in `wwwroot/*.js`. The generated `index.html` loads each script after `blazor.webassembly.js`, as a module when it has an `import` or `export` statement. A script registers the functions behind `*Script` parameters with `import { registerScript, html } from './_content/IgniteUI.Blazor/api.js';`. The samples browser serves scripts from `sb/`, and it rewrites that path when it copies them.
5. Run the sample from the repository root with `node scripts/sample-project.mjs run <group>/<component>/<sample-name>`, then open the URL `dotnet watch` prints. To open it in Visual Studio instead, run `node scripts/sample-project.mjs generate <group>/<component>/<sample-name>` and open the generated `BlazorClientApp.sln`.
6. Commit only the sources. Before committing, `node scripts/sample-project.mjs check` must pass.

The samples browser picks the new sample up from its folder the next time its samples are copied.
