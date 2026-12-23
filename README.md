# .NET MAUI: `SetBinding` loses the edit when the getter ends in a cast

Issue: [dotnet/maui#42315](https://github.com/dotnet/maui/issues/42315)

`entry.SetBinding(Entry.TextProperty, static (ViewModel vm) => (string)vm.Any)` shows `vm.Any`, but text that the user types never reaches the view model. The generated setter assigns a local variable. Nothing throws, and the build has no warning.

Needs only the .NET SDK 11.0.100 ([global.json](global.json)): no workload, device or emulator. Uses Microsoft.Maui.Controls 11.0.20. All code is in [Program.cs](Program.cs).

```sh
dotnet run -c Release
```

```text
MAUI 11.0.20, .NET 11.0.0
bug: vm => (string)vm.Any | Entry.Text = edited | view model = start
bug: vm => vm.Any as string | Entry.Text = edited | view model = start
bug: vm => (string)vm.Text | Entry.Text = edited | view model = start
bug: vm => (int)vm.AnyNumber | Picker.SelectedIndex = 2 | view model = 1
control: vm => vm.Text | Entry.Text = edited | view model = edited
control: vm => ((Child)vm.AnyChild).Name | Entry.Text = edited | view model = edited
control: new Binding("Any") | Entry.Text = edited | view model = edited
workaround: vm => vm.Any | Entry.Text = edited | view model = edited
workaround: vm => vm.AnyNumber | Picker.SelectedIndex = 2 | view model = 2
```

- **Bug:** the view model should show `edited` (or `2`) in the four `bug` lines.
- **Same cause, but it doesn't build:** `(double)vm.Number` with an `int`, even with a one-way binding. Try it with `dotnet build -c Release -p:NumberCast=true`: error CS8121 in the generated setter.
- **Workaround:** remove the cast. `SetBinding` accepts a getter of any type.
- **Generated code:** `obj/generated/Microsoft.Maui.Controls.BindingSourceGen/`.
- **Possible fix:** [fix.patch](fix.patch), against dotnet/maui [`b90afec`](https://github.com/dotnet/maui/tree/b90afec4483bfa8ca6ba8ba66346c896e8e80cd8) (`main` on 2026-12-23), with tests.

The [workflow](.github/workflows/repro.yml) runs `bug`, `control` and `workaround` on Linux and Windows. It is green only when the bug loses the edit and the other two keep it.
