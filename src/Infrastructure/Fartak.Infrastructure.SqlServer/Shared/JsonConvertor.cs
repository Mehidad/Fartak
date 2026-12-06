using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Fartak.Domain.Plot;

namespace Fartak.Infrastructure.SqlServer.Shared
{
    // کلاس تبدیل مقدارهای jsonb برای استفاده داخل expression treeهای ValueConverter
    // (متدهای JsonSerializer دارای آرگومان اختیاری هستند و داخل expression tree مجاز نیستند)
    public static class JsonConvertor
    {
        // case_status_transitions.allowed_role_codes (jsonb)
        public static string RoleCodesToJson(IReadOnlyList<string> codes)
            => JsonSerializer.Serialize(codes);

        public static List<string> RoleCodesFromJson(string json)
            => JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();

        // soil_tests.params (jsonb) — کلیدها مطابق SoilAnalysis.ToDictionary
        public static string SoilAnalysisToJson(Fartak.Domain.Plot.SoilAnalysis analysis)
            => JsonSerializer.Serialize(analysis.ToDictionary());

        public static Fartak.Domain.Plot.SoilAnalysis SoilAnalysisFromJson(string json)
        {
            var d = JsonSerializer.Deserialize<Dictionary<string, decimal>>(json)
                    ?? throw new InvalidOperationException("Invalid soil analysis json: " + json);
            return Fartak.Domain.Plot.SoilAnalysis.Create(
                d["ph"], d["ec_ds_m"], d["n_ppm"], d["p_ppm"], d["k_ppm"], d["oc_pct"]);
        }
    }
}