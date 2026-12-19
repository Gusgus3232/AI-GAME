using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace PlatformGuard {
 public sealed class PlatformGuardWindow : EditorWindow {
  AnalysisResult result; ConfigurationSnapshot previous; Vector2 scroll; int tab;
  [MenuItem("Tools/PlatformGuard/Configuration Analyzer")]
  public static void Open() { var w=GetWindow<PlatformGuardWindow>("PlatformGuard"); w.minSize=new Vector2(650,420); w.Show(); }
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
   tab=GUILayout.Toolbar(tab,new[]{"Overview","Findings","Compare"}); scroll=EditorGUILayout.BeginScrollView(scroll);
   if(result==null) EditorGUILayout.HelpBox("Run a scan to inspect installed build modules and accessible Player Settings. This tool is read-only.",MessageType.Info);
   else if(tab==0) Overview(); else if(tab==1) Findings(); else Compare();
   EditorGUILayout.EndScrollView();
  }
  void Scan() {
   try { var s=ConfigurationScanner.Scan(); result=new AnalysisResult { snapshot=s,findings=ConfigurationValidator.Validate(s),completedUtc=DateTime.UtcNow.ToString("o") }; }
   catch(Exception ex) { Debug.LogException(ex); EditorUtility.DisplayDialog("PlatformGuard scan failed",ex.Message,"OK"); }
  }
  void Load() {
   string path=EditorUtility.OpenFilePanel("Load PlatformGuard snapshot",Application.dataPath,"json"); if(string.IsNullOrEmpty(path)) return;
   try { previous=SnapshotStorage.Load(path); if(result==null) result=new AnalysisResult { snapshot=previous,findings=ConfigurationValidator.Validate(previous) }; tab=2; }
   catch(Exception ex) { EditorUtility.DisplayDialog("Could not load snapshot",ex.Message,"OK"); }
  }
  void Overview() {
   var s=result.snapshot; EditorGUILayout.LabelField("Project",s.projectName); EditorGUILayout.LabelField("Unity version",s.unityVersion); EditorGUILayout.LabelField("Captured UTC",s.capturedUtc);
   using(new EditorGUILayout.HorizontalScope()) { Metric("Platforms",s.platforms.Count.ToString()); Metric("Errors",result.findings.Count(x=>x.severity==FindingSeverity.Error).ToString()); Metric("Warnings",result.findings.Count(x=>x.severity==FindingSeverity.Warning).ToString()); }
   foreach(var p in s.platforms) { var module=p.settings.FirstOrDefault(x=>x.key=="module"); EditorGUILayout.LabelField(p.platformName+" — "+(module==null?"Unknown":module.value),EditorStyles.boldLabel); if(module!=null) EditorGUILayout.LabelField(module.note,EditorStyles.miniLabel); }
  }
  void Metric(string label,string value) { using(new EditorGUILayout.VerticalScope("box")) { EditorGUILayout.LabelField(label,EditorStyles.miniLabel); EditorGUILayout.LabelField(value,EditorStyles.largeLabel); } }
  void Findings() {
   if(result.findings.Count==0) { EditorGUILayout.HelpBox("No findings from the current rule set.",MessageType.Info); return; }
   foreach(var f in result.findings) { var type=f.severity==FindingSeverity.Error?MessageType.Error:f.severity==FindingSeverity.Warning?MessageType.Warning:MessageType.Info; EditorGUILayout.BeginVertical("box"); EditorGUILayout.LabelField(f.severity+" — "+f.title,EditorStyles.boldLabel); EditorGUILayout.HelpBox(f.message,type); EditorGUILayout.LabelField("Recommendation: "+f.recommendation,EditorStyles.wordWrappedLabel); EditorGUILayout.EndVertical(); }
  }
  void Compare() {
   if(previous==null) { EditorGUILayout.HelpBox("Load a saved JSON snapshot to compare it with the current scan.",MessageType.Info); return; }
   foreach(var p in result.snapshot.platforms) { var old=previous.platforms.FirstOrDefault(x=>x.platformId==p.platformId); if(old==null) continue; EditorGUILayout.LabelField(p.platformName,EditorStyles.boldLabel);
    foreach(var setting in p.settings) { var before=old.settings.FirstOrDefault(x=>x.key==setting.key); if(before!=null&&before.value!=setting.value) EditorGUILayout.LabelField(setting.label,before.value+"  →  "+setting.value,EditorStyles.wordWrappedLabel); }
   }
  }
 }
}