using System;
using System.Collections.Generic;
using System.Linq;
namespace PlatformGuard {
 internal static class ConfigurationValidator {
  internal static List<ConfigurationFinding> Validate(ConfigurationSnapshot snapshot) {
   var result=new List<ConfigurationFinding>();
   if(snapshot==null||snapshot.platforms==null) { result.Add(Make("snapshot.invalid","","Snapshot unavailable","No configuration snapshot was supplied.",FindingSeverity.Error,"Run a new scan.")); return result; }
   foreach(var p in snapshot.platforms) {
    if(p==null||p.settings==null) continue;
    Func<string,string> get=key=>p.settings.FirstOrDefault(x=>x!=null&&x.key==key)?.value;
    if(string.Equals(get("module"),"Unavailable",StringComparison.OrdinalIgnoreCase)) {
     result.Add(Make("module.missing",p.platformId,"Build module unavailable",p.platformName+" build support is not installed. Platform-specific settings were not inspected.",FindingSeverity.Info,"Install the matching Build Support module if you intend to build for this platform."));
     continue;
    }
    string backend=get("scriptingBackend");
    if((p.platformId=="ios"||p.platformId=="webgl")&&!string.IsNullOrEmpty(backend)&&!string.Equals(backend,"IL2CPP",StringComparison.OrdinalIgnoreCase))
     result.Add(Make("backend.expected_il2cpp",p.platformId,"Unexpected scripting backend",p.platformName+" is configured with "+backend+".",FindingSeverity.Error,"Review the scripting backend in Player Settings; confirm requirements for your Unity version."));
    string id=get("applicationIdentifier");
    if(!string.IsNullOrEmpty(id)&&(id.Contains("Company.Product")||id.Contains("com.Company")||id.Contains("DefaultCompany")))
     result.Add(Make("identifier.placeholder",p.platformId,"Placeholder application identifier","Identifier appears to contain a Unity template value: "+id,FindingSeverity.Warning,"Set a unique reverse-DNS identifier before publishing."));
    foreach(string warning in p.captureWarnings??new List<string>())
     result.Add(Make("capture.warning",p.platformId,"Setting could not be read",warning,FindingSeverity.Warning,"Check this setting manually. PlatformGuard does not modify project settings."));
   }
   return result;
  }
  static ConfigurationFinding Make(string id,string platform,string title,string message,FindingSeverity severity,string recommendation) {
   return new ConfigurationFinding { id=id,platformId=platform,title=title,message=message,severity=severity,recommendation=recommendation };
  }
 }
}