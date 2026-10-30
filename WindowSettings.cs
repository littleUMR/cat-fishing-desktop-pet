using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

partial class Pet {
 [StructLayout(LayoutKind.Sequential)] struct WindowRect {public int Left,Top,Right,Bottom;}
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window,out WindowRect rect);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr window,StringBuilder name,int count);
 [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr window,int command);
 double nextVisibilityCheck;bool hiddenForFullscreen;
 static bool CoversMonitor(Rectangle window,Rectangle monitor){return window.Left<=monitor.Left&&window.Top<=monitor.Top&&window.Right>=monitor.Right&&window.Bottom>=monitor.Bottom;}
 bool FullscreenOnPetMonitor(){
  IntPtr foreground=GetForegroundWindow();if(foreground==IntPtr.Zero||foreground==Handle||(menu!=null&&!menu.IsDisposed&&foreground==menu.Handle))return false;
  var name=new StringBuilder(128);GetClassName(foreground,name,name.Capacity);string kind=name.ToString();if(kind=="Progman"||kind=="WorkerW"||kind=="Shell_TrayWnd"||kind=="Shell_SecondaryTrayWnd")return false;
  WindowRect rect;if(!GetWindowRect(foreground,out rect))return false;
  return CoversMonitor(Rectangle.FromLTRB(rect.Left,rect.Top,rect.Right,rect.Bottom),Screen.FromRectangle(Bounds).Bounds);
 }
 void ApplyWindowSettings(){
  TopMost=data.AlwaysOnTop!=false;bool hide=data.HideOnFullscreen==true&&FullscreenOnPetMonitor();
  if(hide!=hiddenForFullscreen){hiddenForFullscreen=hide;ShowWindow(Handle,hide?0:4);if(!hide)PresentSurface();}
 }
 void AddSettingToggle(string title,string description,int top,bool enabled,Action<bool> changed){
  var row=new PondCard{Left=12,Top=top,Width=438,Height=51};row.Controls.Add(MakeLabel(title,12,4,290,22,true));var hint=MakeLabel(description,12,27,300,18,false);hint.Font=new Font("Microsoft YaHei UI",7.5f);row.Controls.Add(hint);
  var toggle=new CheckBox{Appearance=Appearance.Button,TextAlign=ContentAlignment.MiddleCenter,Left=335,Top=10,Width=88,Height=30,Checked=enabled,FlatStyle=FlatStyle.Flat,Font=new Font("Microsoft YaHei UI",9,FontStyle.Bold)};
  Action refresh=()=>{toggle.Text=toggle.Checked?"已开启":"已关闭";toggle.BackColor=toggle.Checked?green:Color.LightGray;};refresh();toggle.CheckedChanged+=(s,e)=>{refresh();changed(toggle.Checked);Save();};row.Controls.Add(toggle);content.Controls.Add(row);
 }
}
