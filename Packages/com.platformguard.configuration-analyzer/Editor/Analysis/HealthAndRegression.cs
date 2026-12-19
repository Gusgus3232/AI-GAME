using System;
using System.Collections.Generic;
using System.Linq;
namespace PlatformGuard {
 public enum ProjectHealthStatus { Healthy, Attention, Critical, NotInspected, Unknown }
 [Serializable] public sealed class PlatformHealth {
  public string platformId,platformName;
  public ProjectHealthStatus status;
  public int errors,warnings,infos,score;
  public bool inspected;
 }
 [Serializable] public sealed class ProjectHealthSummary {
  public int score,inspectedPlatforms,totalPlatforms,coveragePercent;
  public ProjectHealthStatus status;
  public List<PlatformHealth> platforms=new List<PlatformHealth>();
 }
 [Serializable] public sealed class RegressionSummary {
  public int newFindings,resolvedFindings,persistentFindings;
  public List<ConfigurationFinding> introduced=new List<ConfigurationFinding>();
  public List<ConfigurationFinding> resolved=new List<ConfigurationFinding>();
 }
 public static class HealthAnalyzer {
  public static ProjectHealthSummary Calculate(AnalysisResult result) {
   var summary=new ProjectHealthSummary();
   if(result==null||result.snapshot==null||result.snapshot.platforms==null) return summary;
   int totalScore=0;
   foreach(var p in result.snapshot.platforms) {
    var settings=p.settings??new List<SettingValue>();
    var module=settings.FirstOrDefault(x=>x!=null&&x.key=="module");
    bool inspected=module!=null&&string.Equals(module.value,"Installed",StringComparison.OrdinalIgnoreCase);
    var fs=(result.findings??new List<ConfigurationFinding>()).Where(x=>x!=null&&x.platformId==p.platformId).ToList();
    int e=fs.Count(x=>x.severity==FindingSeverity.Error);
    int w=fs.Count(x=>x.severity==FindingSeverity.Warning);
    int i=fs.Count(x=>x.severity==FindingSeverity.Info);
    if(!inspected) {
     summary.platforms.Add(new PlatformHealth { platformId=p.platformId,platformName=p.platformName,status=ProjectHealthStatus.NotInspected,score=-1,errors=e,warnings=w,infos=i,inspected=false });
     continue;
    }
    int score=Math.Max(0,100-e*30-w*12);
    var status=e>0?ProjectHealthStatus.Critical:w>0?ProjectHealthStatus.Attention:ProjectHealthStatus.Healthy;
    summary.platforms.Add(new PlatformHealth { platformId=p.platformId,platformName=p.platformName,status=status,score=score,errors=e,warnings=w,infos=i,inspected=true });
    totalScore+=score;
    summary.inspectedPlatforms++;
   }
   summary.totalPlatforms=summary.platforms.Count;
   summary.coveragePercent=summary.totalPlatforms==0?0:(int)Math.Round(100.0*summary.inspectedPlatforms/summary.totalPlatforms);
   summary.score=summary.inspectedPlatforms==0?0:(int)Math.Round((double)totalScore/summary.inspectedPlatforms);
   summary.status=summary.inspectedPlatforms==0?ProjectHealthStatus.Unknown:
    summary.platforms.Any(x=>x.inspected&&x.status==ProjectHealthStatus.Critical)?ProjectHealthStatus.Critical:
    summary.platforms.Any(x=>x.inspected&&x.status==ProjectHealthStatus.Attention)?ProjectHealthStatus.Attention:ProjectHealthStatus.Healthy;
   return summary;
  }
 }
 public static class RegressionAnalyzer {
  public static RegressionSummary Compare(AnalysisResult current,AnalysisResult previous) {
   var r=new RegressionSummary(); if(current==null||previous==null) return r;
   var old=(previous.findings??new List<ConfigurationFinding>()).Where(x=>x!=null).GroupBy(Key).ToDictionary(g=>g.Key,g=>g.First(),StringComparer.Ordinal);
   var now=(current.findings??new List<ConfigurationFinding>()).Where(x=>x!=null).GroupBy(Key).ToDictionary(g=>g.Key,g=>g.First(),StringComparer.Ordinal);
   foreach(var pair in now) { if(old.ContainsKey(pair.Key)) r.persistentFindings++; else { r.newFindings++; r.introduced.Add(pair.Value); } }
   foreach(var pair in old) if(!now.ContainsKey(pair.Key)) { r.resolvedFindings++; r.resolved.Add(pair.Value); }
   return r;
  }
  static string Key(ConfigurationFinding f) { return (f.platformId??"")+"|"+(f.id??"")+"|"+(f.settingKey??"")+"|"+(f.evidence??f.message??""); }
 }
}