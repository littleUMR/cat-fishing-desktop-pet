using System;
using System.IO;
using System.IO.Compression;
using System.Text;

class PackageUpdateTest {
 static void Require(bool value,string message){if(!value)throw new Exception(message);}
 static void Zip(string file,string exe,string mode){
  using(var zip=ZipFile.Open(file,ZipArchiveMode.Create)){
   zip.CreateEntryFromFile(exe,"release/CatFishing.exe");
   if(mode!="missing")using(var writer=new StreamWriter(zip.CreateEntry("release/cat.png").Open()))writer.Write("new art");
   using(var writer=new StreamWriter(zip.CreateEntry("release/save.json").Open()))writer.Write("package save must not be copied");
   using(var writer=new StreamWriter(zip.CreateEntry("release/ApplyUpdate.ps1").Open()))writer.Write("untrusted helper");
   if(mode=="traversal")zip.CreateEntry("../escape.txt");
   if(mode=="duplicate")zip.CreateEntryFromFile(exe,"other/CatFishing.exe");
   if(mode=="duplicate-art")zip.CreateEntry("release/CAT.PNG");
  }
 }
 static int Main(string[] args){try{
  string root=args[0],exe=args[1];Directory.CreateDirectory(root);
  string install=Path.Combine(root,"install");Directory.CreateDirectory(install);
  File.WriteAllText(Path.Combine(install,"cat.png"),"old art");File.WriteAllText(Path.Combine(install,"save.json"),"local progress");File.WriteAllText(Path.Combine(install,"ApplyUpdate.ps1"),"trusted helper");
  foreach(string mode in new[]{"valid","missing","traversal","duplicate","duplicate-art"}){
   string zip=Path.Combine(root,mode+".zip");Zip(zip,exe,mode);bool rejected=false;
   try{string job=PackageUpdate.Prepare(zip,install);Require(mode=="valid","invalid package accepted: "+mode);Require(!File.Exists(Path.Combine(job,"package/save.json")),"package save leaked");Require(!File.Exists(Path.Combine(job,"package/ApplyUpdate.ps1")),"package helper leaked");Require(File.ReadAllText(Path.Combine(job,"ApplyUpdate.ps1"))=="trusted helper","helper replaced");}
   catch(InvalidDataException){rejected=true;}
   Require(rejected==(mode!="valid"),"unexpected validation: "+mode);Require(File.ReadAllText(Path.Combine(install,"save.json"))=="local progress","save changed");Console.WriteLine("PASS package "+mode);
  }
  return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
