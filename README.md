# Module Worm

A tiny, portable Windows tool for cutting module worms on the lathe and calculating the matching worm wheel.
Enter the module, number of starts, the worm's tip (blank) diameter and the number of teeth on the wheel. The program draws the worm's axial profile with every dimension labelled, including the lathe tool tip width, and lists all values for the worm, the wheel and the lathe setup.

![screenshot](docs/screenshot.png)

- **One small .exe.** No installation and no internet connection needed. It runs on Windows 10 and 11 out of the box, using the .NET Framework 4 that ships with Windows.
- **ZA worm.** Straight flanks in the axial section, cut on the lathe with the tool at centre height. Proportions follow DIN 3975: ha = 1·m, hf = 1.2·m. Modules follow DIN 780 / ISO 54 (0.2 to 25).
- Sister programs: [Metric Thread Profile](https://github.com/kerimkalelioglu/metric-thread-profile) and [Module Gear](https://github.com/kerimkalelioglu/module-gear).

## Download

Get `ModuleWorm.exe` from the [Releases](../../releases) page and double-click it.

## Shown values

**Worm:** d1 = da1 − 2m, df1 = d1 − 2.4m, q = d1/m, lead angle γ = atan(z1·m/d1), axial pitch px = π·m, lead pz = z1·π·m, ha, hf, h = 2.2m, sx, sn, mn, top land width, approximate thread length.

**Worm wheel:** d2 = z2·m, throat diameter da2 = d2 + 2m, outside diameter ≈ da2 + m, df2, throat radius rk = d1/2 − m, face width ≈ 0.75·da1, centre distance a = (d1 + d2)/2, ratio i = z2/z1.

**Lathe:**
- Lead to set
- Tool tip flat width (px/2 − 2.4m·tan α ≈ 0.697·m at 20°)
- Tool angle 2α, with the side-clearance hint against γ
- Total infeed on the diameter and on the compound slide at α
- Best wire size and the measurement over 3 wires (lead angle not taken into account)

Values are nominal dimensions without tolerances.

You can also start it from the command line: `ModuleWorm.exe <m> <z1> <da1> <z2> [α]`, e.g. `ModuleWorm.exe 2 1 24 30`

## Building from source

No SDK required. Run `build.bat`. It compiles `src/ModuleWorm.cs` with the C# compiler included in Windows.

## License

[GNU GPL v3](LICENSE). You may use, copy, modify and even sell this software freely. If you distribute a modified version, or a product built on it, you must publish its complete source code under the same license.
