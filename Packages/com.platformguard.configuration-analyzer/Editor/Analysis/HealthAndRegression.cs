using System;
using System.Collections.Generic;
using System.Linq;
namespace PlatformGuard {
 public enum ProjectHealthStatus { Healthy, Attention, Critical, Unknown }
 [Serializable] public sealed class PlatformHealth { public string platformId,platformName; public ProjectHealthStatus status; public int errors,warnings,infos,score; }
 [Serializable] public sealed class ProjectHealthSummary { public int score; public ProjectHealthStatus status; public List<PlatformHealth> platforms=new List<PlatformHealth>(); }
 [Serializable] public sealed class RegressionSummary { public int newFindings,resolvedFindings,persistentFindings; public List<ConfigurationFinding> introduced=new List<ConfigurationFinding>(); public List<ConfigurationFinding> resolved=new List<ConfigurationFinding>(); }
 public static class HealthAnalyzer {
  public static ProjectHealthSummary Calculate(AnalysisResult result) {
   var summary=new ProjectHealthSummary(); if(result==null||result.snapshot==null) return summary;
   int total=0,count=0;
   foreach(var p in result.snapshot.platforms??new List<PlatformConfiguration>()) {
    var fs=(result.findings??new List<ConfigurationFinding>()).Where(x=>x.platformId==p.platformId).ToList();
    int e=fs.Count(x=>x.severity==FindingSeverity.Error),w=fs.Count(x=>x.severity==FindingSeverity.Warning),i=fs.Count(x=>x.severity==FindingSeverity.Info);
    int score=Math.Max(0,100-e*30-w*12-i*2);
    summary.platforms.Add(new PlatformHealth { platformId=p.platformId,platformName=p.platformName,errors=e,warnings=w,infos=i,score=score,status=e>0?ProjectHealthStatus.Critical:w>0?ProjectHealthStatus.Attention:ProjectHealthStatus.Healthy });
    total+=score; count++;
   }
   summary.score=count==0?0:total/count;
   summary.status=summary.platforms.Any(x=>x.status==ProjectHealthStatus.Critical)?ProjectHealthStatus.Critical:summary.platforms.Any(x=>x.status==ProjectHealthStatus.Attention)?ProjectHealthStatus.Attention:count==0?ProjectHealthStatus.Unknown:ProjectHealthStatus.Healthy;
   return summary;
  }
 }
 public static class RegressionAnalyzer {
  public static RegressionSummary Compare(AnalysisResult current,AnalysisResult previous) {
   var r=new RegressionSummary(); if(current==null||previous==null) return r;
   var old=(previous.findings??new List<ConfigurationFinding>()).GroupBy(Key).ToDictionary(g=>g.Key,g=>g.First(),StringComparer.Ordinal);
   var now=(current.findings??new List<ConfigurationFinding>()).GroupBy(Key).ToDictionary(g=>g.Key,g=>g.First(),StringComparer.Ordinal);
   foreach(var pair in now) { if(old.ContainsKey(pair.Key)) r.persistentFindings++; else { r.newFindings++; r.introduced.Add(pair.Value); } }
   foreach(var pair in old) if(!now.ContainsKey(pair.Key)) { r.resolvedFindings++; r.resolved.Add(pair.Value); }
   return r;
  }
  static string Key(ConfigurationFinding f) { return (f.platformId??"")+"|"+(f.id??"")+"|"+(f.settingKey??"")+"|"+(f.evidence??f.message??""); }
 }
}