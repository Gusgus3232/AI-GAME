using System;
using System.Collections.Generic;
namespace PlatformGuard {
 public enum FindingSeverity { Info, Warning, Error }
 public enum FindingConfidence { Low, Medium, High }
 [Serializable] public sealed class SettingValue { public string key,label,value,scope,note; }
 [Serializable] public sealed class PlatformConfiguration { public string platformId,platformName,capturedUtc; public List<SettingValue> settings=new List<SettingValue>(); public List<string> captureWarnings=new List<string>(); }
 [Serializable] public sealed class ConfigurationSnapshot { public int schemaVersion=1; public string productVersion="0.2.0",projectName,unityVersion,capturedUtc; public List<PlatformConfiguration> platforms=new List<PlatformConfiguration>(); }
 [Serializable] public sealed class ConfigurationFinding { public string id,platformId,platformName,settingKey,title,message,recommendation,evidence; public FindingSeverity severity; public FindingConfidence confidence=FindingConfidence.Medium; }
 [Serializable] public sealed class AnalysisResult { public ConfigurationSnapshot snapshot; public List<ConfigurationFinding> findings=new List<ConfigurationFinding>(); public string completedUtc; }
}