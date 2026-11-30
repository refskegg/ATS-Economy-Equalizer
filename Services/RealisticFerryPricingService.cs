using System;
using System.Collections.Generic;

namespace ATS_ModTool.Services
{
    public readonly record struct RealisticPriceCalculation(int Price, bool IsCuratedRoute);

    /// <summary>
    /// 2-tier realistic commercial Class-8 HGV (70-ft Semi-Truck) ferry pricing model in USD ($).
    /// Tier 1: Curated North American ferry tariffs (WSF, BC Ferries, Alaska Marine Highway, Baja Ferries, US East/Great Lakes/Gulf).
    /// Tier 2: Short-haul river/bay protection + degressive time-based sea tariff for remaining/mod routes.
    /// </summary>
    public static class RealisticFerryPricingService
    {
        private const double BasePortFeeUsd = 150.0;
        private const double RateUpTo12hUsd = 0.50;    // $30/h first 12h -> 12h = $510
        private const double Rate12hTo24hUsd = 0.36;   // $21.60/h for 12-24h -> 24h = $770
        private const double RateOver24hUsd = 0.24;    // $14.40/h over 24h (Alaska / Gulf)
        private const int MaxCapUsd = 2200;

        private static readonly Dictionary<string, string> PortIdAliases = new(StringComparer.OrdinalIgnoreCase)
        {
            ["port_townsend"] = "porttownsend",
            ["tsawassen"] = "tsawwassen",
            ["dukepoint"] = "duke_point",
            ["horseshoebay"] = "horseshoe_bay",
            ["departurebay"] = "departure_bay",
            ["swartzbay"] = "swartz_bay",
            ["lapaz"] = "la_paz",
            ["hollybeach"] = "holly_beach",
            ["santarosalia"] = "santa_rosalia",
            ["portangeles"] = "port_angeles",
            ["capemay"] = "cape_may",
            ["portjefferson"] = "port_jefferson",
            ["orientpoint"] = "orient_point",
            ["newlondon"] = "new_london",
            ["princerupert"] = "prince_rupert"
        };

        private static readonly Dictionary<(string, string), int> CuratedHgvRoutesUsd = BuildCuratedRouteTable();

        public static RealisticPriceCalculation CalculateHgvPrice(FerryConnectionItem conn)
        {
            return CalculateHgvPrice(conn.FromId, conn.ToId, conn.VanillaPrice, conn.VanillaTime, conn.VanillaDistance);
        }

        public static RealisticPriceCalculation CalculateHgvPrice(
            string? fromId,
            string? toId,
            int vanillaPrice,
            int vanillaTimeMinutes,
            int vanillaDistanceKm)
        {
            // Protection rule 0: Free ferries (e.g. TxDOT Bolivar <-> Galveston $0) & free mod connectors stay $0
            if (vanillaPrice <= 0)
            {
                return new RealisticPriceCalculation(0, IsCuratedRoute: false);
            }

            string a = CanonicalizePortId(fromId);
            string b = CanonicalizePortId(toId);
            if (!string.IsNullOrEmpty(a) && !string.IsNullOrEmpty(b))
            {
                var key = string.CompareOrdinal(a, b) <= 0 ? (a, b) : (b, a);
                if (CuratedHgvRoutesUsd.TryGetValue(key, out int curatedPrice))
                {
                    return new RealisticPriceCalculation(curatedPrice, IsCuratedRoute: true);
                }
            }

            // Tier 2a: Short-haul river/bay/canal ferries (<= 45 min and <= 25 km)
            if (vanillaTimeMinutes <= 45 && vanillaDistanceKm <= 25)
            {
                if (vanillaPrice < 20)
                {
                    return new RealisticPriceCalculation(vanillaPrice, IsCuratedRoute: false);
                }

                double rawShort = 30.0 + Math.Max(0, vanillaTimeMinutes) * 1.40;
                double cappedShort = Math.Min(rawShort, vanillaPrice);
                int roundedShort = (int)(Math.Round(cappedShort / 5.0) * 5.0);
                int clampedShort = Math.Clamp(roundedShort, 20, vanillaPrice);
                return new RealisticPriceCalculation(clampedShort, IsCuratedRoute: false);
            }

            // Tier 2b: Degressive time-based formula for all other sea/coastal/mod routes
            int t = Math.Max(1, vanillaTimeMinutes);
            double raw;
            if (t <= 720)
            {
                raw = BasePortFeeUsd + t * RateUpTo12hUsd;
            }
            else if (t <= 1440)
            {
                raw = BasePortFeeUsd + 720.0 * RateUpTo12hUsd + (t - 720) * Rate12hTo24hUsd;
            }
            else
            {
                raw = BasePortFeeUsd + 720.0 * RateUpTo12hUsd + 720.0 * Rate12hTo24hUsd + (t - 1440) * RateOver24hUsd;
            }

            int rounded = (int)(Math.Round(raw / 5.0) * 5.0);
            int clamped = Math.Clamp(rounded, 150, MaxCapUsd);
            return new RealisticPriceCalculation(clamped, IsCuratedRoute: false);
        }

        private static string CanonicalizePortId(string? portId)
        {
            if (string.IsNullOrWhiteSpace(portId)) return string.Empty;
            string norm = portId.Trim().ToLowerInvariant();
            return PortIdAliases.TryGetValue(norm, out string? mapped) ? mapped : norm;
        }

        private static Dictionary<(string, string), int> BuildCuratedRouteTable()
        {
            var table = new Dictionary<(string, string), int>();

            void Add(string p1, string p2, int usd)
            {
                string a = CanonicalizePortId(p1);
                string b = CanonicalizePortId(p2);
                var key = string.CompareOrdinal(a, b) <= 0 ? (a, b) : (b, a);
                table[key] = usd;
            }

            // Washington State Ferries (ATS Washington DLC, 70-ft Semi)
            Add("coupeville", "porttownsend", 145);

            // BC Ferries / Puget Sound (ProMods Canada)
            Add("tsawwassen", "duke_point", 260);
            Add("tsawwassen", "swartz_bay", 240);
            Add("horseshoe_bay", "departure_bay", 245);
            Add("port_angeles", "victoria", 220);

            // Alaska Marine Highway System (Alaska NTTF - Commercial 70-ft Rig)
            Add("bellingham", "ketchikan", 1450);
            Add("bellingham", "juneau", 1850);
            Add("bellingham", "haines", 1950);
            Add("bellingham", "whittier", 2150);
            Add("prince_rupert", "ketchikan", 480);
            Add("ketchikan", "juneau", 890);
            Add("juneau", "haines", 380);
            Add("whittier", "valdez", 540);
            Add("homer", "kodiak", 690);

            // Baja Ferries / Sea of Cortez (Reforma Map)
            Add("la_paz", "mazatlan", 680);
            Add("la_paz", "topolobampo", 460);
            Add("santa_rosalia", "guaymas", 340);

            // US East Coast / Great Lakes / Gulf (Coast to Coast & East-Coast Mods)
            Add("lewes", "cape_may", 160);
            Add("ludington", "manitowoc", 310);
            Add("muskegon", "milwaukee", 280);
            Add("bridgeport", "port_jefferson", 175);
            Add("orient_point", "new_london", 185);
            Add("galveston", "veracruz", 850);

            return table;
        }
    }
}
