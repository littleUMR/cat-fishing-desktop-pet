using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;

// Only program files and artwork are copied. A package can never supply save files or an updater script.
static class PackageUpdate {
 public static string Prepare(string zipPath,string installDirectory){
  string jobs=Path.Combine(installDirectory,".updates"),job=Path.Combine(jobs,Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(job);string stage=Path.Combine(job,"package");Directory.CreateDirectory(stage);
  try{
   using(var zip=ZipFile.OpenRead(zipPath)){
    ZipArchiveEntry program=null;int candidates=0;
    foreach(var entry in zip.Entries){
     string name=entry.FullName.Replace('\\','/');
     if(name.StartsWith("/")||name.IndexOf(':')>=0||Array.IndexOf(name.Split('/'),"..")>=0)throw new InvalidDataException("压缩包包含不安全的路径。");
     if(String.Equals(Path.GetFileName(name),"CatFishing.exe",StringComparison.OrdinalIgnoreCase)){program=entry;candidates++;}
    }
    if(candidates!=1)throw new InvalidDataException("请选择只包含一个 CatFishing.exe 的完整游戏 ZIP。");
    string root=program.FullName.Substring(0,program.FullName.Length-"CatFishing.exe".Length);
    var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);long total=0;
    foreach(var entry in zip.Entries){
     if(!entry.FullName.StartsWith(root,StringComparison.Ordinal))continue;
     string name=entry.FullName.Substring(root.Length);
     if(name.Length==0||name.IndexOfAny(new[]{'/','\\'})>=0)continue;
     if(!String.Equals(name,"CatFishing.exe",StringComparison.OrdinalIgnoreCase)&&!String.Equals(Path.GetExtension(name),".png",StringComparison.OrdinalIgnoreCase))continue;
     if(name!=name.TrimEnd(' ','.')||!seen.Add(name))throw new InvalidDataException("压缩包包含重复或无效的文件名。");
     total+=entry.Length;if(total>256L*1024*1024)throw new InvalidDataException("更新包解压后过大，请检查文件。");
     entry.ExtractToFile(Path.Combine(stage,name));
    }
    foreach(string asset in Directory.GetFiles(installDirectory,"*.png"))if(!seen.Contains(Path.GetFileName(asset)))throw new InvalidDataException("更新包缺少素材："+Path.GetFileName(asset));
   }
   AssemblyName identity=AssemblyName.GetAssemblyName(Path.Combine(stage,"CatFishing.exe"));
   if(identity.Name!="CatFishing")throw new InvalidDataException("这不是小猫捕鱼的程序包。");
   // Use the currently installed helper, never code supplied by the selected ZIP.
   File.Copy(Path.Combine(installDirectory,"ApplyUpdate.ps1"),Path.Combine(job,"ApplyUpdate.ps1"));
   return job;
  }catch{Directory.Delete(job,true);throw;}
 }
}
