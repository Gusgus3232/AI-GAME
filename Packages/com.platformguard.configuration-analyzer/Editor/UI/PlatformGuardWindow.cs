using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace PlatformGuard {
 public sealed class PlatformGuardWindow : EditorWindow {
  AnalysisResult result; ConfigurationSnapshot previous; Vector2 scroll; int tab;
  [MenuItem("Tools/PlatformGuard/Configuration Analyzer")]
  public static void Open() { var w=GetWindow<PlatformGuardWindow>("PlatformGuard"); w.minSize=new Vector2(650,440); w.Show(); }
  void OnGUI() {
   EditorGUILayout.Space(8); EditorGUILayout.LabelField("PlatformGuard",EditorStyles.boldLabel);
   EditorGUILayout.LabelField("Cross-platform configuration analysis and build readiness",EditorStyles.miniLabel);
   using(new EditorGUILayout.HorizontalScope()) {
    if(GUILayout.Button("Scan Project",GUILayout.Height(30))) Scan();
    using(new EditorGUI.DisabledScope(result==null)) {
     if(GUILayout.Button("Save Snapshot")) SnapshotStorage.Save(result.snapshot);
     if(GUILayout.Button("Export HTML")) ReportExporter.Html(result);
     if(GUILayout.Button("Export JSON")) ReportExporter.Json(result);
    }
    if(GUILayout.Button("Load Snapshot")) Load();
   }
   if(result!=null) using(new EditorGUILayout.HorizontalScope()) {
    if(GUILayout.Button("Export Diagnostics")) ExportDiagnostics();
    GUILayout.Label("Local history: "+SnapshotHistory.Count+" snapshots",EditorStyles.miniLabel);
   }
   tab=GUILayout.Toolbar(tab,new[]{"Health","Findings","Compare","Diagnostics"});
   scroll=EditorGUILayout.BeginScrollView(scroll);
   if(result==null) EditorGUILayout.HelpBox("Run a scan to inspect installed build modules and accessible Player Settings. This tool is read-only.",MessageType.Info);
   else if(tab==0) Overview(); else if(tab==1) Findings(); else if(tab==2) Compare(); else ShowDiagnostics();
   EditorGUILayout.EndScrollView();
  }
  void Scan() {
   try {
    previous=SnapshotHistory.LoadLatest();
    var s=ConfigurationScanner.Scan();
    result=new AnalysisResult { snapshot=s,findings=ConfigurationValidator.Validate(s),completedUtc=DateTime.UtcNow.ToString("o") };
    SnapshotHistory.Save(s);
   } catch(Exception ex) { Debug.LogException(ex); EditorUtility.DisplayDialog("PlatformGuard scan failed",ex.Message,"OK"); }
  }
  void Load() {
   string path=EditorUtility.OpenFilePanel("Load PlatformGuard snapshot",Application.dataPath,"json"); if(string.IsNullOrEmpty(path)) return;
   try {
    var loaded=SnapshotStorage.Load(path);
    if(result==null) Scan();
    previous=loaded;
    tab=2;
   } catch(Exception ex) { EditorUtility.DisplayDialog("Could not load snapshot",ex.Message,"OK"); }
  }
  void Overview() {
   var s=result.snapshot; var health=HealthAnalyzer.Calculate(result);
   EditorGUILayout.BeginVertical("box");
   EditorGUILayout.LabelField("Project health",EditorStyles.boldLabel);
   EditorGUILayout.LabelField(health.inspectedPlatforms==0?"Not enough platform data to calculate health":health.score+"/100 — "+health.status,EditorStyles.largeLabel);
   EditorGUILayout.LabelField("Inspection coverage: "+health.inspectedPlatforms+"/"+health.totalPlatforms+" platforms ("+health.coveragePercent+"%)",EditorStyles.miniLabel);
   EditorGUILayout.LabelField("Health is a rule-based indicator, not a guarantee that a build will succeed.",EditorStyles.wordWrappedMiniLabel);
   EditorGUILayout.EndVertical();
   EditorGUILayout.LabelField("Project: "+s.projectName);
   EditorGUILayout.LabelField("Unity: "+s.unityVersion+" | Captured: "+s.capturedUtc);
   using(new EditorGUILayout.HorizontalScope()) { Metric("Platforms",s.platforms.Count.ToString()); Metric("Errors",result.findings.Count(x=>x.severity==FindingSeverity.Error).ToString()); Metric("Warnings",result.findings.Count(x=>x.severity==FindingSeverity.Warning).ToString()); }
   foreach(var p in health.platforms) {
    EditorGUILayout.BeginVertical("box");
    EditorGUILayout.LabelField(p.platformName+" — "+(p.inspected?p.status+" ("+p.score+"/100)":"Not Inspected"),EditorStyles.boldLabel);
    EditorGUILayout.LabelField(p.inspected?"Errors: "+p.errors+" | Warnings: "+p.warnings+" | Info: "+p.infos:"Build module unavailable; no health score assigned.",EditorStyles.miniLabel);
    EditorGUILayout.EndVertical();
   }
   if(previous!=null) {
    var oldResult=new AnalysisResult { snapshot=previous,findings=ConfigurationValidator.Validate(previous) };
    var regression=RegressionAnalyzer.Compare(result,oldResult);
    EditorGUILayout.HelpBox("Since the baseline: "+regression.newFindings+" new findings, "+regression.resolvedFindings+" resolved.",regression.newFindings>0?MessageType.Warning:MessageType.Info);
   }
   EditorGUILayout.LabelField("Platform availability",EditorStyles.boldLabel);
   foreach(var p in s.platforms) { var m=p.settings.FirstOrDefault(x=>x.key=="module"); EditorGUILayout.LabelField(p.platformName+" — "+(m==null?"Unknown":m.value),EditorStyles.wordWrappedLabel); }
  }
  void Metric(string label,string value) { using(new EditorGUILayout.VerticalScope("box")) { EditorGUILayout.LabelField(label,EditorStyles.miniLabel); EditorGUILayout.LabelField(value,EditorStyles.largeLabel); } }
  void Findings() {
   if(result.findings.Count==0) { EditorGUILayout.HelpBox("No findings from the enabled rule set.",MessageType.Info); return; }
   foreach(var f in result.findings) {
    var type=f.severity==FindingSeverity.Error?MessageType.Error:f.severity==FindingSeverity.Warning?MessageType.Warning:MessageType.Info;
    EditorGUILayout.BeginVertical("box");
    EditorGUILayout.LabelField(f.severity+" — "+f.title,EditorStyles.boldLabel);
    EditorGUILayout.LabelField("Platform: "+(string.IsNullOrEmpty(f.platformId)?"Project":f.platformId)+" | Confidence: "+f.confidence,EditorStyles.miniLabel);
    EditorGUILayout.HelpBox(f.message,type);
    if(!string.IsNullOrEmpty(f.evidence)) EditorGUILayout.LabelField("Evidence: "+f.evidence,EditorStyles.wordWrappedMiniLabel);
    EditorGUILayout.LabelField("Recommendation: "+f.recommendation,EditorStyles.wordWrappedLabel);
    EditorGUILayout.EndVertical();
   }
  }
  void Compare() {
   if(previous==null) { EditorGUILayout.HelpBox("No baseline loaded. Load a saved snapshot or run a scan after a previous scan to compare with local history.",MessageType.Info); return; }
   var oldResult=new AnalysisResult { snapshot=previous,findings=ConfigurationValidator.Validate(previous) };
   var regressions=RegressionAnalyzer.Compare(result,oldResult);
   EditorGUILayout.LabelField("Finding regression summary",EditorStyles.boldLabel);
   EditorGUILayout.LabelField("New: "+regressions.newFindings+" | Resolved: "+regressions.resolvedFindings+" | Persistent: "+regressions.persistentFindings);
   foreach(var f in regressions.introduced) EditorGUILayout.HelpBox("NEW — "+f.platformId+": "+f.title+" — "+f.message,MessageType.Warning);
   foreach(var f in regressions.resolved) EditorGUILayout.HelpBox("RESOLVED — "+f.platformId+": "+f.title,MessageType.Info);
   EditorGUILayout.Space(8); EditorGUILayout.LabelField("Setting differences",EditorStyles.boldLabel);
   foreach(var p in result.snapshot.platforms) {
    var old=previous.platforms.FirstOrDefault(x=>x.platformId==p.platformId); if(old==null) continue;
    EditorGUILayout.LabelField(p.platformName,EditorStyles.boldLabel);
    foreach(var setting in p.settings) {
     var before=old.settings.FirstOrDefault(x=>x.key==setting.key);
     if(before!=null&&before.value!=setting.value) EditorGUILayout.LabelField(setting.label,before.value+"  →  "+setting.value,EditorStyles.wordWrappedLabel);
    }
   }
  }
  void ShowDiagnostics() {
   var d=Diagnostics.Create(result);
   EditorGUILayout.LabelField("Analysis diagnostics",EditorStyles.boldLabel);
   EditorGUILayout.LabelField("Unity: "+d.unityVersion+" | Package: "+d.productVersion);
   EditorGUILayout.LabelField("Platforms inspected: "+d.platformsInspected+" | unavailable: "+d.platformsUnavailable);
   EditorGUILayout.LabelField("Registered rules: "+d.registeredRules+" | findings: "+d.findings);
   EditorGUILayout.LabelField("Errors: "+d.errors+" | warnings: "+d.warnings+" | info: "+d.infos);
   EditorGUILayout.LabelField("Executed rule set",EditorStyles.boldLabel);
   foreach(var id in d.ruleIds??new string[0]) EditorGUILayout.LabelField("• "+id);
  }
  void ExportDiagnostics() {
   string path=EditorUtility.SaveFilePanel("Export PlatformGuard diagnostics",Application.dataPath,"PlatformGuard-Diagnostics","json");
   if(string.IsNullOrEmpty(path)) return;
   try { System.IO.File.WriteAllText(path,JsonUtility.ToJson(Diagnostics.Create(result),true)); }
   catch(Exception ex) { Debug.LogException(ex); EditorUtility.DisplayDialog("Diagnostics export failed",ex.Message,"OK"); }
  }
 }
}