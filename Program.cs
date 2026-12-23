using System.Reflection;
using Microsoft.Maui.Controls;

Console.WriteLine($"MAUI {typeof(Entry).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]}, .NET {Environment.Version}");

var only = args.FirstOrDefault();

Run("bug", "vm => (string)vm.Any", entry => entry.SetBinding(Entry.TextProperty, static (ViewModel vm) => (string)vm.Any), vm => vm.Any);
Run("bug", "vm => vm.Any as string", entry => entry.SetBinding(Entry.TextProperty, static (ViewModel vm) => vm.Any as string), vm => vm.Any);
Run("bug", "vm => (string)vm.Text", entry => entry.SetBinding(Entry.TextProperty, static (ViewModel vm) => (string)vm.Text), vm => vm.Text);
RunPicker("bug", "vm => (int)vm.AnyNumber", picker => picker.SetBinding(Picker.SelectedIndexProperty, static (ViewModel vm) => (int)vm.AnyNumber), vm => vm.AnyNumber);

Run("control", "vm => vm.Text", entry => entry.SetBinding(Entry.TextProperty, static (ViewModel vm) => vm.Text), vm => vm.Text);
Run("control", "vm => ((Child)vm.AnyChild).Name", entry => entry.SetBinding(Entry.TextProperty, static (ViewModel vm) => ((Child)vm.AnyChild).Name), vm => ((Child)vm.AnyChild).Name);
Run("control", "new Binding(\"Any\")", entry => entry.SetBinding(Entry.TextProperty, new Binding("Any")), vm => vm.Any);

Run("workaround", "vm => vm.Any", entry => entry.SetBinding(Entry.TextProperty, static (ViewModel vm) => vm.Any), vm => vm.Any);
RunPicker("workaround", "vm => vm.AnyNumber", picker => picker.SetBinding(Picker.SelectedIndexProperty, static (ViewModel vm) => vm.AnyNumber), vm => vm.AnyNumber);

#if NUMBER_CAST
// Doesn't build, also with a one-way binding: error CS8121 in the generated setter.
new Label().SetBinding(Label.RotationProperty, static (ViewModel vm) => (double)vm.Number, BindingMode.OneWay);
#endif

void Run(string kind, string getter, Action<Entry> bind, Func<ViewModel, object> readSource)
{
	if (only is not null && only != kind)
		return;

	var viewModel = new ViewModel();
	var entry = new Entry { BindingContext = viewModel };
	bind(entry);
	entry.Text = "edited";
	Print(kind, getter, $"Entry.Text = {entry.Text}", readSource(viewModel));
}

void RunPicker(string kind, string getter, Action<Picker> bind, Func<ViewModel, object> readSource)
{
	if (only is not null && only != kind)
		return;

	var viewModel = new ViewModel();
	var picker = new Picker { BindingContext = viewModel, ItemsSource = new[] { "a", "b", "c" } };
	bind(picker);
	picker.SelectedIndex = 2;
	Print(kind, getter, $"Picker.SelectedIndex = {picker.SelectedIndex}", readSource(viewModel));
}

static void Print(string kind, string getter, string view, object source)
	=> Console.WriteLine($"{kind}: {getter} | {view} | view model = {source}");

public class ViewModel
{
	public string Text { get; set; } = "start";
	public object Any { get; set; } = "start";
	public int Number { get; set; } = 1;
	public object AnyNumber { get; set; } = 1;
	public object AnyChild { get; set; } = new Child();
}

public class Child
{
	public string Name { get; set; } = "start";
}
