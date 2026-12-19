using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
namespace PlatformGuard {
 internal static class ReportExporter {
  internal static void Json(AnalysisResult r) {
   string p=EditorUtility.SaveFilePanel("Export PlatformGuard JSON",Application.dataPath,"PlatformGuard-Report","json");
   if(!string.IsNullOrEmpty(p)) File.WriteAllText(p,UnityEngine.JsonUtility.ToJson(r,true));
  }
  internal static void Html(AnalysisResult r) {
   if(r==null||r.snapshot==null) return;
   string p=EditorUtility.SaveFilePanel("Export PlatformGuard HTML",Application.dataPath,"PlatformGuard-Report","html");
   if(string.IsNullOrEmpty(p)) return;
   var health=HealthAnalyzer.Calculate(r);
   var b=new StringBuilder("<!doctype html><html><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><title>PlatformGuard report</title><style>body{font:14px system-ui,sans-serif;max-width:1100px;margin:2rem auto;padding:0 1rem;color:#20242a}table{border-collapse:collapse;width:100%;margin:1rem 0 2rem}td,th{padding:.65rem;border:1px solid #ddd;text-align:left;vertical-align:top}th{background:#f2f4f7}.score{font-size:2rem;font-weight:700}.muted{color:#667085}.card{border:1px solid #ddd;border-radius:8px;padding:1rem;margin:1rem 0}</style></head><body>");
   b.Append("<h1>PlatformGuard configuration report</h1><p class=\"muted\">Project: ").Append(E(r.snapshot.projectName)).Append(" | Unity: ").Append(E(r.snapshot.unityVersion)).Append(" | Captured: ").Append(E(r.snapshot.capturedUtc)).Append("</p>");
   b.Append("<section class=\"card\"><h2>Project health</h2><div class=\"score\">").Append(health.inspectedPlatforms==0?"Not available":health.score+"/100 — "+health.status).Append("</div>");
   b.Append("<p>Inspection coverage: ").Append(health.inspectedPlatforms).Append("/").Append(health.totalPlatforms).Append(" platforms (").Append(health.coveragePercent).Append("%)</p>");
   b.Append("<p class=\"muted\">Health is calculated only from inspected platforms. Unavailable platforms are excluded from the score; informational findings do not reduce it. This is not a guarantee of build success.</p></section>");
   b.Append("<h2>Platform summary</h2><table><tr><th>Platform</th><th>Status</th><th>Inspection</th><th>Score</th><th>Errors</th><th>Warnings</th><th>Info</th></tr>");
   foreach(var h in health.platforms) b.Append("<tr><td>").Append(E(h.platformName)).Append("</td><td>").Append(h.status).Append("</td><td>").Append(h.inspected?"Inspected":"Not inspected").Append("</td><td>").Append(h.inspected?h.score.ToString():"—").Append("</td><td>").Append(h.errors).Append("</td><td>").Append(h.warnings).Append("</td><td>").Append(h.infos).Append("</td></tr>");
   b.Append("</table><h2>Findings</h2><table><tr><th>Severity</th><th>Platform</th><th>Finding</th><th>Details</th><th>Evidence</th><th>Confidence</th><th>Recommendation</th></tr>");
   foreach(var f in r.findings??new System.Collections.Generic.List<ConfigurationFinding>()) b.Append("<tr><td>").Append(f.severity).Append("</td><td>").Append(E(f.platformId)).Append("</td><td>").Append(E(f.title)).Append("</td><td>").Append(E(f.message)).Append("</td><td>").Append(E(f.evidence)).Append("</td><td>").Append(f.confidence).Append("</td><td>").Append(E(f.recommendation)).Append("</td></tr>");
   b.Append("</table><h2>Captured settings</h2>");
   foreach(var platform in r.snapshot.platforms??new System.Collections.Generic.List<PlatformConfiguration>()) {
    b.Append("<h3>").Append(E(platform.platformName)).Append("</h3><table><tr><th>Setting</th><th>Value</th><th>Scope</th></tr>");
    foreach(var s in platform.settings??new System.Collections.Generic.List<SettingValue>()) b.Append("<tr><td>").Append(E(s.label)).Append("</td><td>").Append(E(s.value)).Append("</td><td>").Append(E(s.scope)).Append("</td></tr>");
    b.Append("</table>");
   }
   b.Append("<p class=\"muted\">Findings are advisory. Verify project-specific requirements before release. PlatformGuard is read-only and does not guarantee build success.</p></body></html>");
   File.WriteAllText(p,b.ToString(),Encoding.UTF8);
  }
  static string E(string value) { return System.Security.SecurityElement.Escape(value??"")??""; }
 }
}