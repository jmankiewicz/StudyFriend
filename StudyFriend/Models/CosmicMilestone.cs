namespace StudyFriend.Models;

public class CosmicMilestone
{
    public string Name { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double DistanceKm { get; set; }
    public string Color { get; set; } = "#FFFFFF";
    public string ImageUrl { get; set; } = string.Empty;
}

public static class CosmicMilestones
{
    // Image URLs from Wikipedia/Wikimedia Commons (NASA, CC/PD)
    public static readonly List<CosmicMilestone> All = new()
    {
        new() { Name = "Ziemia",            Emoji = "🌍", DistanceKm = 0,          Color = "#4A90E2",
                Description = "Twoja podróż się zaczyna.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/97/The_Earth_seen_from_Apollo_17.jpg/120px-The_Earth_seen_from_Apollo_17.jpg" },

        new() { Name = "Niska orbita",      Emoji = "🛰", DistanceKm = 400,        Color = "#7BB3F0",
                Description = "ISS i satelity. Pierwsze kroki w kosmosie.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/04/International_Space_Station_after_undocking_of_STS-132.jpg/120px-International_Space_Station_after_undocking_of_STS-132.jpg" },

        new() { Name = "Księżyc",           Emoji = "🌕", DistanceKm = 2_500,      Color = "#E8E8E8",
                Description = "384,400 km od Ziemi. Pierwszy wielki cel!",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/e/e1/FullMoon2010.jpg/120px-FullMoon2010.jpg" },

        new() { Name = "Mars",              Emoji = "🔴", DistanceKm = 15_000,     Color = "#E27B58",
                Description = "Czerwona Planeta. Świetnie idzie!",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/02/OSIRIS_Mars_true_color.jpg/120px-OSIRIS_Mars_true_color.jpg" },

        new() { Name = "Jowisz",            Emoji = "🪐", DistanceKm = 40_000,     Color = "#D4A574",
                Description = "Największa planeta Układu Słonecznego.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/2b/Jupiter_and_its_shrunken_Great_Red_Spot.jpg/120px-Jupiter_and_its_shrunken_Great_Red_Spot.jpg" },

        new() { Name = "Saturn",            Emoji = "🪐", DistanceKm = 75_000,     Color = "#F0D898",
                Description = "Pierścienie Saturna - widok zapiera dech.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/c7/Saturn_during_Equinox.jpg/120px-Saturn_during_Equinox.jpg" },

        new() { Name = "Pluton",            Emoji = "🌑", DistanceKm = 150_000,    Color = "#B8B8D8",
                Description = "Krańce Układu Słonecznego.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/2a/Pluto_in_True_Color_-_High-Res.jpg/120px-Pluto_in_True_Color_-_High-Res.jpg" },

        new() { Name = "Heliopauza",        Emoji = "☄", DistanceKm = 250_000,    Color = "#9B7BD4",
                Description = "Granica wpływu Słońca - przestrzeń międzygwiezdna!",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/3d/Voyager_-_edited.jpg/120px-Voyager_-_edited.jpg" },

        new() { Name = "Proxima Centauri",  Emoji = "⭐", DistanceKm = 500_000,    Color = "#FF6B6B",
                Description = "Najbliższa gwiazda. 4.24 lat świetlnych.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/3/35/Proxima_Centauri_2MASS_Atlas.jpg/120px-Proxima_Centauri_2MASS_Atlas.jpg" },

        new() { Name = "Alfa Centauri",     Emoji = "🌟", DistanceKm = 750_000,    Color = "#FFD93D",
                Description = "Układ trzech gwiazd. Niesamowite tempo!",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/2a/Alpha%2C_Beta_and_Proxima_Centauri_%281%29.jpg/120px-Alpha%2C_Beta_and_Proxima_Centauri_%281%29.jpg" },

        new() { Name = "Sirius",            Emoji = "✨", DistanceKm = 1_500_000,  Color = "#A8DADC",
                Description = "Najjaśniejsza gwiazda nocnego nieba.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/04/Sirius_A_and_B_Hubble_photo.jpg/120px-Sirius_A_and_B_Hubble_photo.jpg" },

        new() { Name = "Mgławica Oriona",   Emoji = "💫", DistanceKm = 3_000_000,  Color = "#FF6BB5",
                Description = "1344 lat świetlnych. Kolebka gwiazd.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/17/Orion_Nebula_-_Hubble_2006_mosaic_18000.jpg/120px-Orion_Nebula_-_Hubble_2006_mosaic_18000.jpg" },

        new() { Name = "Centrum Galaktyki", Emoji = "🌠", DistanceKm = 6_000_000,  Color = "#FFA500",
                Description = "Sagittarius A* - czarna dziura w sercu Drogi Mlecznej.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/Black_hole_-_Messier_87_crop_max_res.jpg/120px-Black_hole_-_Messier_87_crop_max_res.jpg" },

        new() { Name = "Obłoki Magellana",  Emoji = "🌌", DistanceKm = 10_000_000, Color = "#C77DFF",
                Description = "Galaktyki satelickie Drogi Mlecznej.",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/Large.mc.arp.750pix.jpg/120px-Large.mc.arp.750pix.jpg" },

        new() { Name = "Andromeda",         Emoji = "🌌", DistanceKm = 20_000_000, Color = "#7209B7",
                Description = "2.5 mln lat świetlnych. Mistrzowski poziom!",
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/9/98/Andromeda_Galaxy_%28with_h-alpha%29.jpg/120px-Andromeda_Galaxy_%28with_h-alpha%29.jpg" },
    };

    public static CosmicMilestone GetCurrent(double totalKm)
        => All.LastOrDefault(m => m.DistanceKm <= totalKm) ?? All[0];

    public static CosmicMilestone? GetNext(double totalKm)
        => All.FirstOrDefault(m => m.DistanceKm > totalKm);

    public static double GetProgressToNext(double totalKm)
    {
        var current = GetCurrent(totalKm);
        var next = GetNext(totalKm);
        if (next == null) return 1.0;

        var span = next.DistanceKm - current.DistanceKm;
        if (span <= 0) return 1.0;

        var traveled = totalKm - current.DistanceKm;
        return Math.Clamp(traveled / span, 0, 1);
    }
}