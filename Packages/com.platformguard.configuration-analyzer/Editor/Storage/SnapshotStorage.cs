using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace PlatformGuard {
 internal static class SnapshotStorage {
  internal static string Save(ConfigurationSnapshot snapshot) {
   if(snapshot==null) throw new ArgumentNullException(nameof(snapshot));
   string path=EditorUtility.SaveFilePanel("Save PlatformGuard snapshot",Application.dataPath,"PlatformGuard-Snapshot","json");
   if(string.IsNullOrEmpty(path)) return null;
   File.WriteAllText(path,JsonUtility.ToJson(snapshot,true)); return path;
  }
  internal static ConfigurationSnapshot Load(string path) {
   if(string.IsNullOrEmpty(path)||!File.Exists(path)) throw new FileNotFoundException("Snapshot file not found.",path);
   var s=JsonUtility.FromJson<ConfigurationSnapshot>(File.ReadAllText(path));
   if(s==null||s.schemaVersion!=1||s.platforms==null) throw new InvalidDataException("Unsupported PlatformGuard snapshot.");
   return s;
  }
 }
}