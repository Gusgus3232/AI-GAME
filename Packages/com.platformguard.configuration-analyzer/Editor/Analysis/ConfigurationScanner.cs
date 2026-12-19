using System;
using UnityEditor;
using UnityEngine;
namespace PlatformGuard {
 internal static class ConfigurationScanner {
  internal static ConfigurationSnapshot Scan() {
   var s=new ConfigurationSnapshot { projectName=Application.productName, unityVersion=Application.unityVersion, capturedUtc=DateTime.UtcNow.ToString("o") };
   foreach(var t in PlatformCatalog.Get()) {
    var p=new PlatformConfiguration { platformId=t.Id, platformName=t.Name, capturedUtc=DateTime.UtcNow.ToString("o") };
    p.settings.Add(new SettingValue { key="module",label="Build module",value=t.Supported?"Installed":"Unavailable",scope="Platform",note=t.SupportMessage });
    if(t.Supported) {
     Capture(p,"scriptingBackend","Scripting backend",()=>PlayerSettings.GetScriptingBackend(t.Group).ToString(),"Platform group");
     Capture(p,"apiCompatibility","API compatibility",()=>PlayerSettings.GetApiCompatibilityLevel(t.Group).ToString(),"Platform group");
     Capture(p,"managedStripping","Managed stripping level",()=>PlayerSettings.GetManagedStrippingLevel(t.Group).ToString(),"Platform group");
     Capture(p,"defines","Scripting define symbols",()=>PlayerSettings.GetScriptingDefineSymbolsForGroup(t.Group),"Platform group");
     Capture(p,"applicationIdentifier","Application identifier",()=>PlayerSettings.GetApplicationIdentifier(t.Group),"Platform group");
     Capture(p,"colorSpace","Color space",()=>PlayerSettings.colorSpace.ToString(),"Project-wide");
     Capture(p,"companyName","Company name",()=>PlayerSettings.companyName,"Project-wide");
     Capture(p,"productName","Product name",()=>PlayerSettings.productName,"Project-wide");
    }
    s.platforms.Add(p);
   }
   return s;
  }
  static void Capture(PlatformConfiguration p,string key,string label,Func<string> get,string scope) {
   try { p.settings.Add(new SettingValue { key=key,label=label,value=get()??"",scope=scope }); }
   catch(Exception ex) { p.captureWarnings.Add(label+": "+ex.Message); }
  }
 }
}