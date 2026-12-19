using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace PlatformGuard {
 internal static class SnapshotHistory {
  const int MaxHistory=30;
  static string DirectoryPath { get { return Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Library","PlatformGuard","History"); } }
  internal static string Save(ConfigurationSnapshot snapshot) {
   if(snapshot==null) return null;
   Directory.CreateDirectory(DirectoryPath);
   string stamp=DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
   string safe=new string((snapshot.projectName??"Project").Select(c=>Path.GetInvalidFileNameChars().Contains(c)||c=='/'||c=='\\'?'_':c).ToArray());
   string path=Path.Combine(DirectoryPath,safe+"-"+stamp+".json");
   File.WriteAllText(path,JsonUtility.ToJson(snapshot,true));
   var files=new DirectoryInfo(DirectoryPath).GetFiles("*.json").OrderByDescending(x=>x.CreationTimeUtc).ToArray();
   foreach(var f in files.Skip(MaxHistory)) try { f.Delete(); } catch { }
   return path;
  }
  internal static ConfigurationSnapshot LoadLatest() {
   if(!Directory.Exists(DirectoryPath)) return null;
   var files=new DirectoryInfo(DirectoryPath).GetFiles("*.json").OrderByDescending(x=>x.CreationTimeUtc);
   foreach(var file in files) {
    try { return SnapshotStorage.Load(file.FullName); }
    catch(Exception ex) { Debug.LogWarning("[PlatformGuard] Ignoring invalid history snapshot '"+file.Name+"': "+ex.Message); }
   }
   return null;
  }
  internal static int Count { get { return Directory.Exists(DirectoryPath)?Directory.GetFiles(DirectoryPath,"*.json").Length:0; } }
 }
}