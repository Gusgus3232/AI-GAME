using System;
using System.Linq;
namespace PlatformGuard {
 [Serializable] public sealed class DiagnosticSummary { public string productVersion,unityVersion,capturedUtc; public int registeredRules,platformsInspected,platformsUnavailable,findings,errors,warnings,infos; public string[] ruleIds; }
 internal static class Diagnostics {
  internal static DiagnosticSummary Create(AnalysisResult r) {
   var rules=PlatformGuardRules.RegisteredRules;
   var d=new DiagnosticSummary { productVersion=r?.snapshot?.productVersion,unityVersion=r?.snapshot?.unityVersion,capturedUtc=DateTime.UtcNow.ToString("o"),registeredRules=rules.Count,ruleIds=rules.Select(x=>x.Id).ToArray(),findings=r?.findings?.Count??0 };
   if(r?.snapshot?.platforms!=null) {
    d.platformsInspected=r.snapshot.platforms.Count(x=>x.settings!=null&&x.settings.Any(s=>s!=null&&s.key=="module"&&s.value=="Installed"));
    d.platformsUnavailable=r.snapshot.platforms.Count-d.platformsInspected;
   }
   d.errors=r?.findings?.Count(x=>x.severity==FindingSeverity.Error)??0; d.warnings=r?.findings?.Count(x=>x.severity==FindingSeverity.Warning)??0; d.infos=r?.findings?.Count(x=>x.severity==FindingSeverity.Info)??0;
   return d;
  }
 }
}