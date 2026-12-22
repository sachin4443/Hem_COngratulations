using HemCongratulations.Services;
using HemCongratulations.Services.Auth;

namespace HemCongratulations
{
    /// <summary>What makes this portal the Congratulations portal: name, colours, menus, services.</summary>
    public static class ModuleInfo
    {
        public const string AppName = "HEM Congratulations";
        public const string AppTagline = "Birthday & anniversary cards";
        public const string AppIcon = "bi-balloon-heart";
        public const string BrandColor = "#c7040a";
        public const string BrandSoft = "#fde2e3";
        public const string CookieName = "hem_congratulations_auth";
        public const string HomeUrl = "/Congratulations";

        public static IEnumerable<MenuSeed> Menus => new[]
        {
            new MenuSeed("congratulations", "Congratulations", "/Congratulations", "bi-balloon-heart", "Congratulations", 10),
        };

        public static void AddServices(IServiceCollection services)
        {
            services.AddSingleton<IstClock>();
        }
    }
}
