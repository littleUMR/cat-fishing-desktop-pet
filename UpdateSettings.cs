using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

partial class Pet {
 bool updateSettings,preparingUpdate;string updateJob,updateNotice="";
 void RenderSettingsTabs(){
  foreach(bool updates in new[]{false,true}){
   bool target=updates;var tab=MakeButton(updates?"更新与数据":"常规",107,27,updateSettings==updates);tab.Location=new Point(updates?125:12,29);
   tab.Enabled=!preparingUpdate;tab.Click+=(s,e)=>{updateSettings=target;RenderPage();};content.Controls.Add(tab);
  }
  var quit=MakeButton("退出桌宠",100,27,false);quit.Location=new Point(344,29);quit.Enabled=!preparingUpdate;quit.Click+=(s,e)=>Close();content.Controls.Add(quit);
 }
 void RenderUpdateSettings(){
  bool ready=updateJob!=null;
  content.Controls.Add(MakeLabel(ready?"新版已就绪":"换包更新 · 保留全部进度",12,63,430,25,true));
  content.Controls.Add(MakeLabel(ready?"更新时会退出桌宠，完成后自动重新打开。":"选择完整游戏 ZIP，金币、鱼获、装扮和设置都会保留。",12,91,432,22,false));
  string message=updateNotice;
  string result=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,".updates","result.txt");
  if(message.Length==0&&File.Exists(result))try{message=File.ReadAllText(result);}catch{message="无法读取上次更新结果。";}
  if(message.Length==0)message="更新前自动备份程序和存档，失败时尝试恢复旧版本。";
  var notice=MakeLabel(message,12,119,432,42,false);notice.Font=new Font("Microsoft YaHei UI",8);content.Controls.Add(notice);
  var folder=MakeButton("打开存档目录",120,28,false);folder.Location=new Point(12,166);folder.Click+=(s,e)=>{try{Process.Start("explorer.exe",AppDomain.CurrentDomain.BaseDirectory);}catch(Exception ex){updateNotice="打开目录失败："+ex.Message;RenderPage();}};content.Controls.Add(folder);
  content.Controls.Add(MakeLabel("存档：save.json  /  自动备份：.updates",140,168,304,23,false));
  var action=MakeButton(preparingUpdate?"正在检查…":ready?"退出并更新":"选择新版 ZIP",158,29,true);action.Location=new Point(286,201);action.Enabled=!preparingUpdate;action.Click+=(s,e)=>{if(updateJob!=null)ApplyPreparedUpdate();else ChooseUpdatePackage();};content.Controls.Add(action);
  if(ready){var cancel=MakeButton("取消更新",112,29,false);cancel.Location=new Point(12,201);cancel.Click+=(s,e)=>{updateJob=null;updateNotice="已取消，程序和存档均未更改。";RenderPage();};content.Controls.Add(cancel);}
 }
 async void ChooseUpdatePackage(){
  using(var picker=new OpenFileDialog{Title="选择完整的新版小猫捕鱼 ZIP",Filter="游戏更新包 (*.zip)|*.zip",CheckFileExists=true}){
   if(picker.ShowDialog(menu)!=DialogResult.OK)return;
   preparingUpdate=true;updateNotice="正在检查程序和素材，请稍候。";RenderPage();
   updateJob=null;
   try{string zip=picker.FileName;updateJob=await System.Threading.Tasks.Task.Run(()=>PackageUpdate.Prepare(zip,AppDomain.CurrentDomain.BaseDirectory));updateNotice="检查通过，正在退出并更新…";}
   catch(Exception ex){updateNotice="无法使用这个更新包："+ex.Message;}
   finally{preparingUpdate=false;if(menu!=null&&!menu.IsDisposed&&pageName=="设置")RenderPage();}
   if(updateJob!=null&&!IsDisposed&&!Disposing)ApplyPreparedUpdate();
  }
 }
 void ApplyPreparedUpdate(){
  if(!Save()){updateNotice="存档保存失败，已停止更新。请检查目录权限和剩余空间。";RenderPage();return;}
  try{
   string script=Path.Combine(updateJob,"ApplyUpdate.ps1");
   var start=new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"WindowsPowerShell\\v1.0\\powershell.exe"));
   start.Arguments="-NoProfile -ExecutionPolicy Bypass -File \""+script+"\" -ParentId "+Process.GetCurrentProcess().Id+" -InstallDirectory \""+AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\')+"\"";
   start.UseShellExecute=false;start.CreateNoWindow=true;start.WindowStyle=ProcessWindowStyle.Hidden;
   Process.Start(start);Close();
  }catch(Exception ex){updateNotice="无法启动更新："+ex.Message;RenderPage();}
 }
}
