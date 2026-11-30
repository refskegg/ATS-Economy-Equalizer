using System;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ATS_ModTool
{
    public class RoadTripSettings
    {
        [Category("Road Trip (Car Mode)")]
        [DisplayName("🚗 1. Road Trip: Kurier-Einnahmen, Boni & Strafen")]
        [Description("Vergütung für schnelle und eigene Pkw-Kurieraufträge, Frachtart-Boni und Abbruchstrafe (car_economy_data.sii). Hinweis: Bei unveränderten Vanilla-Werten wird car_economy_data.sii nicht exportiert (100 % kompatibel ohne Road Trip DLC).")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public CarRevenueSettings Revenue { get; set; } = new CarRevenueSettings();

        [Category("Road Trip (Car Mode)")]
        [DisplayName("🚗 2. Road Trip: Kurier-Stufen (Tiers) & Serien-Boni (Streaks)")]
        [Description("Serien-Boni für fehlerfreie Lieferungen in Folge sowie Mindestbewertung, Vergütungsbonus und Maximaldistanz je Kurier-Stufe (Tiers 1–4).")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public CarProgressionSettings Progression { get; set; } = new CarProgressionSettings();

        [Category("Road Trip (Car Mode)")]
        [DisplayName("🚗 3. Road Trip: Fahrzeit, Lieferfenster & Zeitpuffer")]
        [Description("Durchschnittsgeschwindigkeit für Pkw-Fristen, Lenk-/Ruhezeiten sowie Lieferfenster und Kunden-Zeitpuffer nach Dringlichkeit.")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public CarSimulationSettings Simulation { get; set; } = new CarSimulationSettings();

        [Category("Road Trip (Car Mode)")]
        [DisplayName("🚗 4. Road Trip: Kundenbewertung, Boni & Schadenstoleranz")]
        [Description("Sterne-Bewertung, Geld-Boni/Abzüge (mit & ohne Kunden-Priorität) sowie Schadensgrenzen für Fracht und Pkw.")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public CarCustomerSatisfactionSettings Satisfaction { get; set; } = new CarCustomerSatisfactionSettings();

        private static readonly RoadTripSettings VanillaDefaults = new();

        private static readonly Regex ValidSiiNumberRegex = new Regex(@"^-?\d+(\.\d+)?([eE][+-]?\d+)?$", RegexOptions.Compiled);

        private static string? NormalizeNumericValue(string? val)
        {
            if (string.IsNullOrWhiteSpace(val)) return null;
            string normalized = val.Trim().Replace(',', '.');
            return ValidSiiNumberRegex.IsMatch(normalized) ? normalized : null;
        }

        private static bool ValuesDiffer(string? current, string? baseline)
        {
            string normCur = (current ?? string.Empty).Trim().Replace(',', '.');
            string normBase = (baseline ?? string.Empty).Trim().Replace(',', '.');

            if (double.TryParse(normCur, NumberStyles.Float, CultureInfo.InvariantCulture, out double a) &&
                double.TryParse(normBase, NumberStyles.Float, CultureInfo.InvariantCulture, out double b))
            {
                return Math.Abs(a - b) > 1e-9;
            }

            return !string.Equals(normCur, normBase, StringComparison.Ordinal);
        }

        /// <summary>
        /// Returns true only if at least one Road Trip parameter differs from ATS 1.62 vanilla defaults.
        /// Used for log-clean diff export (car_economy_data.sii is omitted when unchanged).
        /// </summary>
        public bool HasChanges()
        {
            var def = VanillaDefaults;

            // 1. Revenue
            if (ValuesDiffer(Revenue.QuickJobRevenueFixed, def.Revenue.QuickJobRevenueFixed) ||
                ValuesDiffer(Revenue.QuickJobRevenueCoefPerKm, def.Revenue.QuickJobRevenueCoefPerKm) ||
                ValuesDiffer(Revenue.DispatchJobRevenueFixed, def.Revenue.DispatchJobRevenueFixed) ||
                ValuesDiffer(Revenue.DispatchJobRevenueCoefPerKm, def.Revenue.DispatchJobRevenueCoefPerKm) ||
                ValuesDiffer(Revenue.RewardBonusValuable, def.Revenue.RewardBonusValuable) ||
                ValuesDiffer(Revenue.RewardBonusFragile, def.Revenue.RewardBonusFragile) ||
                ValuesDiffer(Revenue.RewardBonusExpress, def.Revenue.RewardBonusExpress) ||
                ValuesDiffer(Revenue.AbandonedJobFine, def.Revenue.AbandonedJobFine))
                return true;

            // 2. Progression
            if (ValuesDiffer(Progression.Streak1Count, def.Progression.Streak1Count) ||
                ValuesDiffer(Progression.Streak1Bonus, def.Progression.Streak1Bonus) ||
                ValuesDiffer(Progression.Streak2Count, def.Progression.Streak2Count) ||
                ValuesDiffer(Progression.Streak2Bonus, def.Progression.Streak2Bonus) ||
                ValuesDiffer(Progression.Streak3Count, def.Progression.Streak3Count) ||
                ValuesDiffer(Progression.Streak3Bonus, def.Progression.Streak3Bonus) ||
                ValuesDiffer(Progression.Streak4Count, def.Progression.Streak4Count) ||
                ValuesDiffer(Progression.Streak4Bonus, def.Progression.Streak4Bonus) ||
                ValuesDiffer(Progression.Tier1Rating, def.Progression.Tier1Rating) ||
                ValuesDiffer(Progression.Tier2Rating, def.Progression.Tier2Rating) ||
                ValuesDiffer(Progression.Tier3Rating, def.Progression.Tier3Rating) ||
                ValuesDiffer(Progression.Tier4Rating, def.Progression.Tier4Rating) ||
                ValuesDiffer(Progression.Tier1RewardBonus, def.Progression.Tier1RewardBonus) ||
                ValuesDiffer(Progression.Tier2RewardBonus, def.Progression.Tier2RewardBonus) ||
                ValuesDiffer(Progression.Tier3RewardBonus, def.Progression.Tier3RewardBonus) ||
                ValuesDiffer(Progression.Tier4RewardBonus, def.Progression.Tier4RewardBonus) ||
                ValuesDiffer(Progression.Tier1MaxDistance, def.Progression.Tier1MaxDistance) ||
                ValuesDiffer(Progression.Tier2MaxDistance, def.Progression.Tier2MaxDistance) ||
                ValuesDiffer(Progression.Tier3MaxDistance, def.Progression.Tier3MaxDistance) ||
                ValuesDiffer(Progression.Tier4MaxDistance, def.Progression.Tier4MaxDistance))
                return true;

            // 3. Simulation
            if (ValuesDiffer(Simulation.SimulationAvgSpeed, def.Simulation.SimulationAvgSpeed) ||
                ValuesDiffer(Simulation.MaximumDrivingTime, def.Simulation.MaximumDrivingTime) ||
                ValuesDiffer(Simulation.SleepingTime, def.Simulation.SleepingTime) ||
                ValuesDiffer(Simulation.DeliveryWindow0, def.Simulation.DeliveryWindow0) ||
                ValuesDiffer(Simulation.DeliveryWindow1, def.Simulation.DeliveryWindow1) ||
                ValuesDiffer(Simulation.DeliveryWindow2, def.Simulation.DeliveryWindow2) ||
                ValuesDiffer(Simulation.DeliveryTimeBuffer0, def.Simulation.DeliveryTimeBuffer0) ||
                ValuesDiffer(Simulation.DeliveryTimeBuffer1, def.Simulation.DeliveryTimeBuffer1) ||
                ValuesDiffer(Simulation.DeliveryTimeBuffer2, def.Simulation.DeliveryTimeBuffer2))
                return true;

            // 4. Satisfaction
            if (ValuesDiffer(Satisfaction.RatingNoPrioNegative, def.Satisfaction.RatingNoPrioNegative) ||
                ValuesDiffer(Satisfaction.RatingNoPrioNeutral, def.Satisfaction.RatingNoPrioNeutral) ||
                ValuesDiffer(Satisfaction.RatingNoPrioPositive, def.Satisfaction.RatingNoPrioPositive) ||
                ValuesDiffer(Satisfaction.RatingWithPrioNegative, def.Satisfaction.RatingWithPrioNegative) ||
                ValuesDiffer(Satisfaction.RatingWithPrioNeutral, def.Satisfaction.RatingWithPrioNeutral) ||
                ValuesDiffer(Satisfaction.RatingWithPrioPositive, def.Satisfaction.RatingWithPrioPositive) ||
                ValuesDiffer(Satisfaction.CustomerBonusNoPrioNegative, def.Satisfaction.CustomerBonusNoPrioNegative) ||
                ValuesDiffer(Satisfaction.CustomerBonusNoPrioNeutral, def.Satisfaction.CustomerBonusNoPrioNeutral) ||
                ValuesDiffer(Satisfaction.CustomerBonusNoPrioPositive, def.Satisfaction.CustomerBonusNoPrioPositive) ||
                ValuesDiffer(Satisfaction.CustomerBonusWithPrioNegative, def.Satisfaction.CustomerBonusWithPrioNegative) ||
                ValuesDiffer(Satisfaction.CustomerBonusWithPrioNeutral, def.Satisfaction.CustomerBonusWithPrioNeutral) ||
                ValuesDiffer(Satisfaction.CustomerBonusWithPrioPositive, def.Satisfaction.CustomerBonusWithPrioPositive) ||
                ValuesDiffer(Satisfaction.NormalCargoDamagePos, def.Satisfaction.NormalCargoDamagePos) ||
                ValuesDiffer(Satisfaction.NormalCargoDamageNeu, def.Satisfaction.NormalCargoDamageNeu) ||
                ValuesDiffer(Satisfaction.FragileCargoDamagePos, def.Satisfaction.FragileCargoDamagePos) ||
                ValuesDiffer(Satisfaction.FragileCargoDamageNeu, def.Satisfaction.FragileCargoDamageNeu) ||
                ValuesDiffer(Satisfaction.NormalCarDamagePos, def.Satisfaction.NormalCarDamagePos) ||
                ValuesDiffer(Satisfaction.NormalCarDamageNeu, def.Satisfaction.NormalCarDamageNeu) ||
                ValuesDiffer(Satisfaction.ValuableCarDamagePos, def.Satisfaction.ValuableCarDamagePos) ||
                ValuesDiffer(Satisfaction.ValuableCarDamageNeu, def.Satisfaction.ValuableCarDamageNeu))
                return true;

            return false;
        }

        public void Import(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return;

            // 1. Revenue
            Revenue.QuickJobRevenueFixed = ExtractValue(content, "quick_job_revenue_fixed", Revenue.QuickJobRevenueFixed);
            Revenue.QuickJobRevenueCoefPerKm = ExtractValue(content, "quick_job_revenue_coef_per_km", Revenue.QuickJobRevenueCoefPerKm);
            Revenue.DispatchJobRevenueFixed = ExtractValue(content, "dispatch_job_revenue_fixed", Revenue.DispatchJobRevenueFixed);
            Revenue.DispatchJobRevenueCoefPerKm = ExtractValue(content, "dispatch_job_revenue_coef_per_km", Revenue.DispatchJobRevenueCoefPerKm);
            Revenue.RewardBonusValuable = ExtractValue(content, "reward_bonus_valuable", Revenue.RewardBonusValuable);
            Revenue.RewardBonusFragile = ExtractValue(content, "reward_bonus_fragile", Revenue.RewardBonusFragile);
            Revenue.RewardBonusExpress = ExtractValue(content, "reward_bonus_express", Revenue.RewardBonusExpress);
            Revenue.AbandonedJobFine = ExtractValue(content, "abandoned_job_fine", Revenue.AbandonedJobFine);

            // 2. Progression
            (Progression.Streak1Count, Progression.Streak1Bonus) =
                ExtractSequentialTuple2(content, "reward_bonus_delivery_streak", 0, Progression.Streak1Count, Progression.Streak1Bonus);
            (Progression.Streak2Count, Progression.Streak2Bonus) =
                ExtractSequentialTuple2(content, "reward_bonus_delivery_streak", 1, Progression.Streak2Count, Progression.Streak2Bonus);
            (Progression.Streak3Count, Progression.Streak3Bonus) =
                ExtractSequentialTuple2(content, "reward_bonus_delivery_streak", 2, Progression.Streak3Count, Progression.Streak3Bonus);
            (Progression.Streak4Count, Progression.Streak4Bonus) =
                ExtractSequentialTuple2(content, "reward_bonus_delivery_streak", 3, Progression.Streak4Count, Progression.Streak4Bonus);

            Progression.Tier1Rating = ExtractSequentialScalar(content, "courier_tier_rating", 0, Progression.Tier1Rating);
            Progression.Tier2Rating = ExtractSequentialScalar(content, "courier_tier_rating", 1, Progression.Tier2Rating);
            Progression.Tier3Rating = ExtractSequentialScalar(content, "courier_tier_rating", 2, Progression.Tier3Rating);
            Progression.Tier4Rating = ExtractSequentialScalar(content, "courier_tier_rating", 3, Progression.Tier4Rating);

            Progression.Tier1RewardBonus = ExtractSequentialScalar(content, "courier_tier_reward_bonus", 0, Progression.Tier1RewardBonus);
            Progression.Tier2RewardBonus = ExtractSequentialScalar(content, "courier_tier_reward_bonus", 1, Progression.Tier2RewardBonus);
            Progression.Tier3RewardBonus = ExtractSequentialScalar(content, "courier_tier_reward_bonus", 2, Progression.Tier3RewardBonus);
            Progression.Tier4RewardBonus = ExtractSequentialScalar(content, "courier_tier_reward_bonus", 3, Progression.Tier4RewardBonus);

            Progression.Tier1MaxDistance = ExtractSequentialScalar(content, "courier_tier_max_distance", 0, Progression.Tier1MaxDistance);
            Progression.Tier2MaxDistance = ExtractSequentialScalar(content, "courier_tier_max_distance", 1, Progression.Tier2MaxDistance);
            Progression.Tier3MaxDistance = ExtractSequentialScalar(content, "courier_tier_max_distance", 2, Progression.Tier3MaxDistance);
            Progression.Tier4MaxDistance = ExtractSequentialScalar(content, "courier_tier_max_distance", 3, Progression.Tier4MaxDistance);

            // 3. Simulation
            Simulation.SimulationAvgSpeed = ExtractValue(content, "simulation_avg_speed", Simulation.SimulationAvgSpeed);
            Simulation.MaximumDrivingTime = ExtractValue(content, "maximum_driving_time", Simulation.MaximumDrivingTime);
            Simulation.SleepingTime = ExtractValue(content, "sleeping_time", Simulation.SleepingTime);

            Simulation.DeliveryWindow0 = ExtractSequentialScalar(content, "delivery_window", 0, Simulation.DeliveryWindow0);
            Simulation.DeliveryWindow1 = ExtractSequentialScalar(content, "delivery_window", 1, Simulation.DeliveryWindow1);
            Simulation.DeliveryWindow2 = ExtractSequentialScalar(content, "delivery_window", 2, Simulation.DeliveryWindow2);

            Simulation.DeliveryTimeBuffer0 = ExtractSequentialScalar(content, "delivery_time_buffer_limit", 0, Simulation.DeliveryTimeBuffer0);
            Simulation.DeliveryTimeBuffer1 = ExtractSequentialScalar(content, "delivery_time_buffer_limit", 1, Simulation.DeliveryTimeBuffer1);
            Simulation.DeliveryTimeBuffer2 = ExtractSequentialScalar(content, "delivery_time_buffer_limit", 2, Simulation.DeliveryTimeBuffer2);

            // 4. Satisfaction
            Satisfaction.RatingNoPrioNegative = ExtractSequentialScalar(content, "rating_bonus_no_prio", 0, Satisfaction.RatingNoPrioNegative);
            Satisfaction.RatingNoPrioNeutral = ExtractSequentialScalar(content, "rating_bonus_no_prio", 1, Satisfaction.RatingNoPrioNeutral);
            Satisfaction.RatingNoPrioPositive = ExtractSequentialScalar(content, "rating_bonus_no_prio", 2, Satisfaction.RatingNoPrioPositive);

            Satisfaction.RatingWithPrioNegative = ExtractSequentialScalar(content, "rating_bonus_with_prio", 0, Satisfaction.RatingWithPrioNegative);
            Satisfaction.RatingWithPrioNeutral = ExtractSequentialScalar(content, "rating_bonus_with_prio", 1, Satisfaction.RatingWithPrioNeutral);
            Satisfaction.RatingWithPrioPositive = ExtractSequentialScalar(content, "rating_bonus_with_prio", 2, Satisfaction.RatingWithPrioPositive);

            Satisfaction.CustomerBonusNoPrioNegative = ExtractSequentialScalar(content, "reward_customer_bonus_no_prio", 0, Satisfaction.CustomerBonusNoPrioNegative);
            Satisfaction.CustomerBonusNoPrioNeutral = ExtractSequentialScalar(content, "reward_customer_bonus_no_prio", 1, Satisfaction.CustomerBonusNoPrioNeutral);
            Satisfaction.CustomerBonusNoPrioPositive = ExtractSequentialScalar(content, "reward_customer_bonus_no_prio", 2, Satisfaction.CustomerBonusNoPrioPositive);

            Satisfaction.CustomerBonusWithPrioNegative = ExtractSequentialScalar(content, "reward_customer_bonus_with_prio", 0, Satisfaction.CustomerBonusWithPrioNegative);
            Satisfaction.CustomerBonusWithPrioNeutral = ExtractSequentialScalar(content, "reward_customer_bonus_with_prio", 1, Satisfaction.CustomerBonusWithPrioNeutral);
            Satisfaction.CustomerBonusWithPrioPositive = ExtractSequentialScalar(content, "reward_customer_bonus_with_prio", 2, Satisfaction.CustomerBonusWithPrioPositive);

            (Satisfaction.NormalCargoDamagePos, Satisfaction.NormalCargoDamageNeu) =
                ExtractTuple2(content, "normal_cargo_damage_limits", Satisfaction.NormalCargoDamagePos, Satisfaction.NormalCargoDamageNeu);
            (Satisfaction.FragileCargoDamagePos, Satisfaction.FragileCargoDamageNeu) =
                ExtractTuple2(content, "fragile_cargo_damage_limits", Satisfaction.FragileCargoDamagePos, Satisfaction.FragileCargoDamageNeu);
            (Satisfaction.NormalCarDamagePos, Satisfaction.NormalCarDamageNeu) =
                ExtractTuple2(content, "normal_cargo_car_damage_limits", Satisfaction.NormalCarDamagePos, Satisfaction.NormalCarDamageNeu);
            (Satisfaction.ValuableCarDamagePos, Satisfaction.ValuableCarDamageNeu) =
                ExtractTuple2(content, "valuable_cargo_car_damage_limits", Satisfaction.ValuableCarDamagePos, Satisfaction.ValuableCarDamageNeu);
        }

        public void Export(ref string content)
        {
            // 1. Revenue
            UpdateParameter(ref content, "quick_job_revenue_fixed", Revenue.QuickJobRevenueFixed);
            UpdateParameter(ref content, "quick_job_revenue_coef_per_km", Revenue.QuickJobRevenueCoefPerKm);
            UpdateParameter(ref content, "dispatch_job_revenue_fixed", Revenue.DispatchJobRevenueFixed);
            UpdateParameter(ref content, "dispatch_job_revenue_coef_per_km", Revenue.DispatchJobRevenueCoefPerKm);
            UpdateParameter(ref content, "reward_bonus_valuable", Revenue.RewardBonusValuable);
            UpdateParameter(ref content, "reward_bonus_fragile", Revenue.RewardBonusFragile);
            UpdateParameter(ref content, "reward_bonus_express", Revenue.RewardBonusExpress);
            UpdateParameter(ref content, "abandoned_job_fine", Revenue.AbandonedJobFine);

            // 2. Progression
            UpdateSequentialTuple2(ref content, "reward_bonus_delivery_streak", 0, ClampMinIntString(Progression.Streak1Count, 1), Progression.Streak1Bonus);
            UpdateSequentialTuple2(ref content, "reward_bonus_delivery_streak", 1, ClampMinIntString(Progression.Streak2Count, 1), Progression.Streak2Bonus);
            UpdateSequentialTuple2(ref content, "reward_bonus_delivery_streak", 2, ClampMinIntString(Progression.Streak3Count, 1), Progression.Streak3Bonus);
            UpdateSequentialTuple2(ref content, "reward_bonus_delivery_streak", 3, ClampMinIntString(Progression.Streak4Count, 1), Progression.Streak4Bonus);

            UpdateSequentialScalar(ref content, "courier_tier_rating", 0, Progression.Tier1Rating);
            UpdateSequentialScalar(ref content, "courier_tier_rating", 1, Progression.Tier2Rating);
            UpdateSequentialScalar(ref content, "courier_tier_rating", 2, Progression.Tier3Rating);
            UpdateSequentialScalar(ref content, "courier_tier_rating", 3, Progression.Tier4Rating);

            UpdateSequentialScalar(ref content, "courier_tier_reward_bonus", 0, Progression.Tier1RewardBonus);
            UpdateSequentialScalar(ref content, "courier_tier_reward_bonus", 1, Progression.Tier2RewardBonus);
            UpdateSequentialScalar(ref content, "courier_tier_reward_bonus", 2, Progression.Tier3RewardBonus);
            UpdateSequentialScalar(ref content, "courier_tier_reward_bonus", 3, Progression.Tier4RewardBonus);

            UpdateSequentialScalar(ref content, "courier_tier_max_distance", 0, Progression.Tier1MaxDistance);
            UpdateSequentialScalar(ref content, "courier_tier_max_distance", 1, Progression.Tier2MaxDistance);
            UpdateSequentialScalar(ref content, "courier_tier_max_distance", 2, Progression.Tier3MaxDistance);
            UpdateSequentialScalar(ref content, "courier_tier_max_distance", 3, Progression.Tier4MaxDistance);

            // 3. Simulation
            UpdateParameter(ref content, "simulation_avg_speed", Simulation.SimulationAvgSpeed);
            UpdateParameter(ref content, "maximum_driving_time", Simulation.MaximumDrivingTime);
            UpdateParameter(ref content, "sleeping_time", Simulation.SleepingTime);

            UpdateSequentialScalar(ref content, "delivery_window", 0, Simulation.DeliveryWindow0);
            UpdateSequentialScalar(ref content, "delivery_window", 1, Simulation.DeliveryWindow1);
            UpdateSequentialScalar(ref content, "delivery_window", 2, Simulation.DeliveryWindow2);

            UpdateSequentialScalar(ref content, "delivery_time_buffer_limit", 0, Simulation.DeliveryTimeBuffer0);
            UpdateSequentialScalar(ref content, "delivery_time_buffer_limit", 1, Simulation.DeliveryTimeBuffer1);
            UpdateSequentialScalar(ref content, "delivery_time_buffer_limit", 2, Simulation.DeliveryTimeBuffer2);

            // 4. Satisfaction
            UpdateSequentialScalar(ref content, "rating_bonus_no_prio", 0, Satisfaction.RatingNoPrioNegative);
            UpdateSequentialScalar(ref content, "rating_bonus_no_prio", 1, Satisfaction.RatingNoPrioNeutral);
            UpdateSequentialScalar(ref content, "rating_bonus_no_prio", 2, Satisfaction.RatingNoPrioPositive);

            UpdateSequentialScalar(ref content, "rating_bonus_with_prio", 0, Satisfaction.RatingWithPrioNegative);
            UpdateSequentialScalar(ref content, "rating_bonus_with_prio", 1, Satisfaction.RatingWithPrioNeutral);
            UpdateSequentialScalar(ref content, "rating_bonus_with_prio", 2, Satisfaction.RatingWithPrioPositive);

            UpdateSequentialScalar(ref content, "reward_customer_bonus_no_prio", 0, Satisfaction.CustomerBonusNoPrioNegative);
            UpdateSequentialScalar(ref content, "reward_customer_bonus_no_prio", 1, Satisfaction.CustomerBonusNoPrioNeutral);
            UpdateSequentialScalar(ref content, "reward_customer_bonus_no_prio", 2, Satisfaction.CustomerBonusNoPrioPositive);

            UpdateSequentialScalar(ref content, "reward_customer_bonus_with_prio", 0, Satisfaction.CustomerBonusWithPrioNegative);
            UpdateSequentialScalar(ref content, "reward_customer_bonus_with_prio", 1, Satisfaction.CustomerBonusWithPrioNeutral);
            UpdateSequentialScalar(ref content, "reward_customer_bonus_with_prio", 2, Satisfaction.CustomerBonusWithPrioPositive);

            UpdateTuple2(ref content, "normal_cargo_damage_limits", Satisfaction.NormalCargoDamagePos, Satisfaction.NormalCargoDamageNeu);
            UpdateTuple2(ref content, "fragile_cargo_damage_limits", Satisfaction.FragileCargoDamagePos, Satisfaction.FragileCargoDamageNeu);
            UpdateTuple2(ref content, "normal_cargo_car_damage_limits", Satisfaction.NormalCarDamagePos, Satisfaction.NormalCarDamageNeu);
            UpdateTuple2(ref content, "valuable_cargo_car_damage_limits", Satisfaction.ValuableCarDamagePos, Satisfaction.ValuableCarDamageNeu);
        }

        private static string ClampMinIntString(string? val, int minVal)
        {
            string? safe = NormalizeNumericValue(val);
            if (safe == null) return string.Empty;
            if (double.TryParse(safe, NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
            {
                return Math.Max(minVal, (int)Math.Round(d)).ToString(CultureInfo.InvariantCulture);
            }
            return string.Empty;
        }

        private static string ExtractValue(string content, string paramName, string fallback)
        {
            Match m = Regex.Match(content, $@"\b{paramName}:\s*(?<val>[0-9eE.+-]+)");
            return m.Success ? m.Groups["val"].Value : fallback;
        }

        private static void UpdateParameter(ref string content, string paramName, string newVal)
        {
            string? safe = NormalizeNumericValue(newVal);
            if (safe == null) return;
            content = Regex.Replace(content, $@"(\b{paramName}:\s*)[0-9eE.+-]+", $"${{1}}{safe}");
        }

        private static (string a, string b) ExtractTuple2(string content, string paramName, string fallbackA, string fallbackB)
        {
            Match m = Regex.Match(content, $@"\b{paramName}:\s*\(\s*(?<a>[0-9eE.+-]+)\s*,\s*(?<b>[0-9eE.+-]+)\s*\)");
            return m.Success ? (m.Groups["a"].Value, m.Groups["b"].Value) : (fallbackA, fallbackB);
        }

        private static void UpdateTuple2(ref string content, string paramName, string valA, string valB)
        {
            string? safeA = NormalizeNumericValue(valA);
            string? safeB = NormalizeNumericValue(valB);
            if (safeA == null || safeB == null) return;
            content = Regex.Replace(content,
                $@"(\b{paramName}:\s*)\(\s*[0-9eE.+-]+\s*,\s*[0-9eE.+-]+\s*\)",
                $"${{1}}({safeA}, {safeB})");
        }

        private static string ExtractSequentialScalar(string content, string arrayName, int index, string fallback)
        {
            MatchCollection matches = Regex.Matches(content, $@"\b{arrayName}\[\]:\s*(?<val>[0-9eE.+-]+)");
            if (index >= 0 && index < matches.Count)
            {
                return matches[index].Groups["val"].Value;
            }
            return fallback;
        }

        private static void UpdateSequentialScalar(ref string content, string arrayName, int index, string val)
        {
            string? safeVal = NormalizeNumericValue(val);
            if (safeVal == null) return;

            Regex r = new Regex($@"(\b{arrayName}\[\]:\s*)[0-9eE.+-]+");
            int currentIdx = 0;
            content = r.Replace(content, m =>
            {
                if (currentIdx++ == index)
                    return $"{m.Groups[1].Value}{safeVal}";
                return m.Value;
            });
        }

        private static (string a, string b) ExtractSequentialTuple2(string content, string arrayName, int index, string fallbackA, string fallbackB)
        {
            MatchCollection matches = Regex.Matches(content, $@"\b{arrayName}\[\]:\s*\(\s*(?<a>[0-9eE.+-]+)\s*,\s*(?<b>[0-9eE.+-]+)\s*\)");
            if (index >= 0 && index < matches.Count)
            {
                Match m = matches[index];
                return (m.Groups["a"].Value, m.Groups["b"].Value);
            }
            return (fallbackA, fallbackB);
        }

        private static void UpdateSequentialTuple2(ref string content, string arrayName, int index, string valA, string valB)
        {
            string? safeA = NormalizeNumericValue(valA);
            string? safeB = NormalizeNumericValue(valB);
            if (safeA == null || safeB == null) return;

            Regex r = new Regex($@"(\b{arrayName}\[\]:\s*)\(\s*[0-9eE.+-]+\s*,\s*[0-9eE.+-]+\s*\)");
            int currentIdx = 0;
            content = r.Replace(content, m =>
            {
                if (currentIdx++ == index)
                    return $"{m.Groups[1].Value}({safeA}, {safeB})";
                return m.Value;
            });
        }
    }

    public class CarRevenueSettings
    {
        [DisplayName("Schnellauftrag: Grundbetrag ($)")]
        [Description("Fester Grundbetrag pro schnellem Pkw-Kurierauftrag in Dollar (Standard: 140).")]
        public string QuickJobRevenueFixed { get; set; } = "140";

        [DisplayName("Schnellauftrag: Vergütung ($/km | ≈ 3.22 $/mi)")]
        [Description("Kilometerabhängige Vergütung bei schnellen Pkw-Kurieraufträgen (Standard: 2.0 $/km ≈ 3.22 $/mi).")]
        public string QuickJobRevenueCoefPerKm { get; set; } = "2.0";

        [DisplayName("Eigener Pkw (Dispatch): Grundbetrag ($)")]
        [Description("Fester Grundbetrag pro eigenem Pkw-Dispatch-Auftrag in Dollar (Standard: 140).")]
        public string DispatchJobRevenueFixed { get; set; } = "140";

        [DisplayName("Eigener Pkw (Dispatch): Vergütung ($/km | ≈ 3.86 $/mi)")]
        [Description("Kilometerabhängige Vergütung bei Aufträgen mit eigenem Pkw (Standard: 2.4 $/km ≈ 3.86 $/mi).")]
        public string DispatchJobRevenueCoefPerKm { get; set; } = "2.4";

        [DisplayName("Bonus: Wertvolle Kurierfracht (15 %)")]
        [Description("Prozentualer Aufschlag für hochwertige Kurierfracht (0.15 = +15 %, Standard: 0.15).")]
        public string RewardBonusValuable { get; set; } = "0.15";

        [DisplayName("Bonus: Zerbrechliche Kurierfracht (15 %)")]
        [Description("Prozentualer Aufschlag für zerbrechliche Kurierfracht (0.15 = +15 %, Standard: 0.15).")]
        public string RewardBonusFragile { get; set; } = "0.15";

        [DisplayName("Bonus: Express-Kurierfracht (15 %)")]
        [Description("Prozentualer Aufschlag für eilige Express-Kurierfracht (0.15 = +15 %, Standard: 0.15).")]
        public string RewardBonusExpress { get; set; } = "0.15";

        [DisplayName("Strafe bei Auftragsabbruch ($)")]
        [Description("Vertragsstrafe in Dollar beim Abbrechen eines laufenden Kurierauftrags (Standard: 4000).")]
        public string AbandonedJobFine { get; set; } = "4000";
    }

    public class CarProgressionSettings
    {
        [DisplayName("Serie Stufe 1: Benötigte Lieferungen")]
        [Description("Anzahl perfekter Lieferungen in Folge für Serien-Bonus Stufe 1 (Standard: 2).")]
        public string Streak1Count { get; set; } = "2";

        [DisplayName("Serie Stufe 1: Umsatzbonus")]
        [Description("Umsatzbonus bei Erreichen von Serie Stufe 1 (0.01 = +1 %, Standard: 0.01).")]
        public string Streak1Bonus { get; set; } = "0.01";

        [DisplayName("Serie Stufe 2: Benötigte Lieferungen")]
        [Description("Anzahl perfekter Lieferungen in Folge für Serien-Bonus Stufe 2 (Standard: 5).")]
        public string Streak2Count { get; set; } = "5";

        [DisplayName("Serie Stufe 2: Umsatzbonus")]
        [Description("Umsatzbonus bei Erreichen von Serie Stufe 2 (0.03 = +3 %, Standard: 0.03).")]
        public string Streak2Bonus { get; set; } = "0.03";

        [DisplayName("Serie Stufe 3: Benötigte Lieferungen")]
        [Description("Anzahl perfekter Lieferungen in Folge für Serien-Bonus Stufe 3 (Standard: 10).")]
        public string Streak3Count { get; set; } = "10";

        [DisplayName("Serie Stufe 3: Umsatzbonus")]
        [Description("Umsatzbonus bei Erreichen von Serie Stufe 3 (0.05 = +5 %, Standard: 0.05).")]
        public string Streak3Bonus { get; set; } = "0.05";

        [DisplayName("Serie Stufe 4: Benötigte Lieferungen")]
        [Description("Anzahl perfekter Lieferungen in Folge für Serien-Bonus Stufe 4 (Standard: 20).")]
        public string Streak4Count { get; set; } = "20";

        [DisplayName("Serie Stufe 4: Umsatzbonus")]
        [Description("Umsatzbonus bei Erreichen von Serie Stufe 4 (0.1 = +10 %, Standard: 0.1).")]
        public string Streak4Bonus { get; set; } = "0.1";

        [DisplayName("Tier 1: Min. Kurier-Bewertung (Sterne)")]
        [Description("Erforderliche Mindestbewertung für Kurier-Stufe 1 (Standard: 0).")]
        public string Tier1Rating { get; set; } = "0";

        [DisplayName("Tier 2: Min. Kurier-Bewertung (Sterne)")]
        [Description("Erforderliche Mindestbewertung für Kurier-Stufe 2 (Standard: 2.6).")]
        public string Tier2Rating { get; set; } = "2.6";

        [DisplayName("Tier 3: Min. Kurier-Bewertung (Sterne)")]
        [Description("Erforderliche Mindestbewertung für Kurier-Stufe 3 (Standard: 3.6).")]
        public string Tier3Rating { get; set; } = "3.6";

        [DisplayName("Tier 4: Min. Kurier-Bewertung (Sterne)")]
        [Description("Erforderliche Mindestbewertung für Kurier-Stufe 4 (Standard: 4.6).")]
        public string Tier4Rating { get; set; } = "4.6";

        [DisplayName("Tier 1: Umsatzbonus-Koeffizient")]
        [Description("Umsatzbonus auf Kurier-Stufe 1 (0 = +0 %, Standard: 0).")]
        public string Tier1RewardBonus { get; set; } = "0";

        [DisplayName("Tier 2: Umsatzbonus-Koeffizient")]
        [Description("Umsatzbonus auf Kurier-Stufe 2 (0.1 = +10 %, Standard: 0.1).")]
        public string Tier2RewardBonus { get; set; } = "0.1";

        [DisplayName("Tier 3: Umsatzbonus-Koeffizient")]
        [Description("Umsatzbonus auf Kurier-Stufe 3 (0.2 = +20 %, Standard: 0.2).")]
        public string Tier3RewardBonus { get; set; } = "0.2";

        [DisplayName("Tier 4: Umsatzbonus-Koeffizient")]
        [Description("Umsatzbonus auf Kurier-Stufe 4 (0.3 = +30 %, Standard: 0.3).")]
        public string Tier4RewardBonus { get; set; } = "0.3";

        [DisplayName("Tier 1: Max. Distanz (km | ≈ 280 mi)")]
        [Description("Maximale Auftragsdistanz auf Kurier-Stufe 1 in km (Standard: 450 ≈ 280 mi).")]
        public string Tier1MaxDistance { get; set; } = "450";

        [DisplayName("Tier 2: Max. Distanz (km | ≈ 391 mi)")]
        [Description("Maximale Auftragsdistanz auf Kurier-Stufe 2 in km (Standard: 630 ≈ 391 mi).")]
        public string Tier2MaxDistance { get; set; } = "630";

        [DisplayName("Tier 3: Max. Distanz (km | ≈ 475 mi)")]
        [Description("Maximale Auftragsdistanz auf Kurier-Stufe 3 in km (Standard: 765 ≈ 475 mi).")]
        public string Tier3MaxDistance { get; set; } = "765";

        [DisplayName("Tier 4: Max. Distanz (km | ≈ 559 mi)")]
        [Description("Maximale Auftragsdistanz auf Kurier-Stufe 4 in km (Standard: 900 ≈ 559 mi).")]
        public string Tier4MaxDistance { get; set; } = "900";
    }

    public class CarSimulationSettings
    {
        [DisplayName("Simulierte Durchschnittsgeschwindigkeit (km/h | ≈ 49.7 mph)")]
        [Description("Kalkulierte Durchschnittsgeschwindigkeit für Pkw-Lieferfristen (Standard: 80.0 km/h; LKW: 62.0).")]
        public string SimulationAvgSpeed { get; set; } = "80.0";

        [DisplayName("Maximale Lenkzeit (Min)")]
        [Description("Maximale Pkw-Lenkzeit zwischen zwei Schlafpausen in Minuten (Standard: 840 = 14 Std.).")]
        public string MaximumDrivingTime { get; set; } = "840";

        [DisplayName("Schlafenszeit / Ruhepause (Min)")]
        [Description("Dauer einer Pkw-Ruhepause in Minuten (Standard: 600 = 10 Std.).")]
        public string SleepingTime { get; set; } = "600";

        [DisplayName("Lieferfenster: Standard (Min)")]
        [Description("Breite des Lieferzeitfensters bei Standard-Aufträgen in Minuten (Standard: 400).")]
        public string DeliveryWindow0 { get; set; } = "400";

        [DisplayName("Lieferfenster: Mittel / Eilig (Min)")]
        [Description("Breite des Lieferzeitfensters bei mittlerer Dringlichkeit in Minuten (Standard: 250).")]
        public string DeliveryWindow1 { get; set; } = "250";

        [DisplayName("Lieferfenster: Express (Min)")]
        [Description("Breite des Lieferzeitfensters bei Express-Aufträgen in Minuten (Standard: 90).")]
        public string DeliveryWindow2 { get; set; } = "90";

        [DisplayName("Zeitpuffer neutral: Standard (Min)")]
        [Description("Zeitpuffer bei Standard-Aufträgen, in dem die Kundenbewertung noch neutral bleibt (Standard: 20).")]
        public string DeliveryTimeBuffer0 { get; set; } = "20";

        [DisplayName("Zeitpuffer neutral: Mittel (Min)")]
        [Description("Zeitpuffer bei mittlerer Dringlichkeit, in dem die Kundenbewertung noch neutral bleibt (Standard: 10).")]
        public string DeliveryTimeBuffer1 { get; set; } = "10";

        [DisplayName("Zeitpuffer neutral: Express (Min)")]
        [Description("Zeitpuffer bei Express-Aufträgen, in dem die Kundenbewertung noch neutral bleibt (Standard: 0).")]
        public string DeliveryTimeBuffer2 { get; set; } = "0";
    }

    public class CarCustomerSatisfactionSettings
    {
        [DisplayName("Sterne ohne Priorität: Negativ")]
        [Description("Sterne-Anteil bei negativer Teilbewertung ohne Kunden-Priorität (Standard: 0.2).")]
        public string RatingNoPrioNegative { get; set; } = "0.2";

        [DisplayName("Sterne ohne Priorität: Neutral")]
        [Description("Sterne-Anteil bei neutraler Teilbewertung ohne Kunden-Priorität (Standard: 1.0).")]
        public string RatingNoPrioNeutral { get; set; } = "1.0";

        [DisplayName("Sterne ohne Priorität: Positiv")]
        [Description("Sterne-Anteil bei positiver Teilbewertung ohne Kunden-Priorität (Standard: 1.5).")]
        public string RatingNoPrioPositive { get; set; } = "1.5";

        [DisplayName("Sterne mit Priorität: Negativ")]
        [Description("Sterne-Anteil bei negativer Teilbewertung mit Kunden-Priorität (Standard: 0.0).")]
        public string RatingWithPrioNegative { get; set; } = "0.0";

        [DisplayName("Sterne mit Priorität: Neutral")]
        [Description("Sterne-Anteil bei neutraler Teilbewertung mit Kunden-Priorität (Standard: 1.5).")]
        public string RatingWithPrioNeutral { get; set; } = "1.5";

        [DisplayName("Sterne mit Priorität: Positiv")]
        [Description("Sterne-Anteil bei positiver Teilbewertung mit Kunden-Priorität (Standard: 2.0).")]
        public string RatingWithPrioPositive { get; set; } = "2.0";

        [DisplayName("Geld-Bonus/-Abzug ohne Priorität: Negativ")]
        [Description("Vergütungsfaktor bei negativer Bewertung ohne Priorität; negative Werte möglich (Standard: -0.2 = -20 %).")]
        public string CustomerBonusNoPrioNegative { get; set; } = "-0.2";

        [DisplayName("Geld-Bonus/-Abzug ohne Priorität: Neutral")]
        [Description("Vergütungsfaktor bei neutraler Bewertung ohne Priorität (Standard: 0.0).")]
        public string CustomerBonusNoPrioNeutral { get; set; } = "0.0";

        [DisplayName("Geld-Bonus/-Abzug ohne Priorität: Positiv")]
        [Description("Vergütungsfaktor bei positiver Bewertung ohne Priorität (Standard: 0.1 = +10 %).")]
        public string CustomerBonusNoPrioPositive { get; set; } = "0.1";

        [DisplayName("Geld-Bonus/-Abzug mit Priorität: Negativ")]
        [Description("Vergütungsfaktor bei negativer Bewertung mit Priorität; negative Werte möglich (Standard: -0.5 = -50 %).")]
        public string CustomerBonusWithPrioNegative { get; set; } = "-0.5";

        [DisplayName("Geld-Bonus/-Abzug mit Priorität: Neutral")]
        [Description("Vergütungsfaktor bei neutraler Bewertung mit Priorität (Standard: 0.0).")]
        public string CustomerBonusWithPrioNeutral { get; set; } = "0.0";

        [DisplayName("Geld-Bonus/-Abzug mit Priorität: Positiv")]
        [Description("Vergütungsfaktor bei positiver Bewertung mit Priorität (Standard: 0.2 = +20 %).")]
        public string CustomerBonusWithPrioPositive { get; set; } = "0.2";

        [DisplayName("Frachtschaden-Grenze Standard: Positiv bis (%)")]
        [Description("Maximaler Frachtschaden (%) für eine positive Kundenbewertung bei Standardfracht (Standard: 8.0).")]
        public string NormalCargoDamagePos { get; set; } = "8.0";

        [DisplayName("Frachtschaden-Grenze Standard: Neutral bis (%)")]
        [Description("Maximaler Frachtschaden (%) für eine neutrale Bewertung bei Standardfracht; darüber negativ (Standard: 50.0).")]
        public string NormalCargoDamageNeu { get; set; } = "50.0";

        [DisplayName("Frachtschaden-Grenze Zerbrechlich: Positiv bis (%)")]
        [Description("Maximaler Frachtschaden (%) für eine positive Bewertung bei zerbrechlicher Fracht (Standard: 4.0).")]
        public string FragileCargoDamagePos { get; set; } = "4.0";

        [DisplayName("Frachtschaden-Grenze Zerbrechlich: Neutral bis (%)")]
        [Description("Maximaler Frachtschaden (%) für eine neutrale Bewertung bei zerbrechlicher Fracht (Standard: 40.0).")]
        public string FragileCargoDamageNeu { get; set; } = "40.0";

        [DisplayName("Pkw-Schaden-Grenze Standard: Positiv bis (%)")]
        [Description("Maximaler Pkw-Schaden (%) für eine positive Bewertung bei Standardfracht (Standard: 8.0).")]
        public string NormalCarDamagePos { get; set; } = "8.0";

        [DisplayName("Pkw-Schaden-Grenze Standard: Neutral bis (%)")]
        [Description("Maximaler Pkw-Schaden (%) für eine neutrale Bewertung bei Standardfracht (Standard: 50.0).")]
        public string NormalCarDamageNeu { get; set; } = "50.0";

        [DisplayName("Pkw-Schaden-Grenze Wertvolle Fracht: Positiv bis (%)")]
        [Description("Maximaler Pkw-Schaden (%) für eine positive Bewertung bei wertvoller Fracht (Standard: 4.0).")]
        public string ValuableCarDamagePos { get; set; } = "4.0";

        [DisplayName("Pkw-Schaden-Grenze Wertvolle Fracht: Neutral bis (%)")]
        [Description("Maximaler Pkw-Schaden (%) für eine neutrale Bewertung bei wertvoller Fracht (Standard: 40.0).")]
        public string ValuableCarDamageNeu { get; set; } = "40.0";
    }
}
