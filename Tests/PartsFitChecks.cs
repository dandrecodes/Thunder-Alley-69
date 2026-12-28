using Bellflower;

// Exercise the same shop, inventory and installation paths used in a career.
// The Blender and Godot checks separately test clearances and service access.
internal static class PartsFitChecks
{
    public static void Run()
    {
        HashSet<string> tested = [];
        int builds = 0, swaps = 0;
        foreach (var model in Catalogue.Models.Values)
        foreach (var engine in Car.Create(model).Shop(Slot.Block)) {
            var car = Car.Create(model);
            void Swap(Spec spec)
            {
                var part = Part.Create(spec);
                List<Part> shelf = [part];
                var error = car.Change(spec.Slot, part, shelf);
                if (error != "" || car[spec.Slot] != part || shelf.Contains(part))
                    throw new Exception($"{model.Id} / {engine.Id} / {spec.Id} failed to install. {error}");
                tested.Add(spec.Id);
                swaps++;
            }
            void Verify(Spec spec)
            {
                var bad = car.Fitted.Values.FirstOrDefault(p => car.FitIssue(p.Spec) != "");
                if (bad != null || !car.Running || car.Fitted.Count != Components.All.Length)
                    throw new Exception($"{model.Id} / {engine.Id} after {spec.Id} has a fit issue. {bad?.Code} {car.Issue}");
            }
            Swap(engine);
            Verify(engine);
            builds++;
            // A different intake or gearbox can displace its dependent part.
            // Install every offered match before checking the complete car.
            foreach (var slot in Components.All) {
                if (slot is Slot.Block or Slot.Carb or Slot.Clutch) continue;
                foreach (var spec in car.Shop(slot).ToArray()) {
                    Swap(spec);
                    if (slot is Slot.Intake or Slot.Gearbox) {
                        var dependent = slot == Slot.Intake ? Slot.Carb : Slot.Clutch;
                        var matches = car.Shop(dependent).ToArray();
                        if (matches.Length == 0) throw new Exception($"No {dependent} matches {spec.Id}");
                        foreach (var match in matches) {
                            Swap(match);
                            Verify(match);
                        }
                    } else Verify(spec);
                }
            }
        }
        Console.WriteLine($"Verified {swaps} installations on {builds} car and engine pairs. Covered {tested.Count} of {Catalogue.Parts.Count} catalogue parts.");
        var missing = Catalogue.Parts.Keys.Except(tested).ToArray();
        if (missing.Length > 0) throw new Exception($"Untested parts include {string.Join(", ", missing.Take(12))}");
    }
}
