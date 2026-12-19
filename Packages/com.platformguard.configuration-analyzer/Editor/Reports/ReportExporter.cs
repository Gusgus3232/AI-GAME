using System.IO;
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
   string p=EditorUtility.SaveFilePanel("Export PlatformGuard HTML",Application.dataPath,"PlatformGuard-Report","html");
   if(string.IsNullOrEmpty(p)) return;
   var b=new StringBuilder("<!doctype html><html><head><meta charset=\"utf-8\"><title>PlatformGuard report</title><style>body{font:14px system-ui;margin:2rem;color:#20242a}table{border-collapse:collapse;width:100%}td,th{padding:.55rem;border:1px solid #ddd;text-align:left}th{background:#f2f4f7}</style></head><body>");
   b.Append("<h1>PlatformGuard configuration report</h1><p>Project: ").Append(E(r.snapshot.projectName)).Append(" | Unity: ").Append(E(r.snapshot.unityVersion)).Append("</p><h2>Findings</h2><table><tr><th>Severity</th><th>Platform</th><th>Finding</th><th>Details</th><th>Recommendation</th></tr>");
   foreach(var f in r.findings) b.Append("<tr><td>").Append(f.severity).Append("</td><td>").Append(E(f.platformId)).Append("</td><td>").Append(E(f.title)).Append("</td><td>").Append(E(f.message)).Append("</td><td>").Append(E(f.recommendation)).Append("</td></tr>");
   b.Append("</table><h2>Captured settings</h2>");
   foreach(var platform in r.snapshot.platforms) { b.Append("<h3>").Append(E(platform.platformName)).Append("</h3><table><tr><th>Setting</th><th>Value</th><th>Scope</th></tr>");
    foreach(var s in platform.settings) b.Append("<tr><td>").Append(E(s.label)).Append("</td><td>").Append(E(s.value)).Append("</td><td>").Append(E(s.scope)).Append("</td></tr>");
    b.Append("</table>"); }
   b.Append("<p>Findings are advisory. Verify project-specific requirements before release.</p></body></html>");
   File.WriteAllText(p,b.ToString(),Encoding.UTF8);
  }
  static string E(string value) { return System.Security.SecurityElement.Escape(value??"")??""; }
 }
}