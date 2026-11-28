using System;
using System.Drawing;
using System.Windows.Forms;

partial class Pet {
 static readonly int[] PetScaleOptions={50,75,100,125,150};
 bool pointerDown,dragging;Point pointerStart,dragOrigin;
 Size ScaledPetSize {get{return new Size(340*data.PetScalePercent/100,210*data.PetScalePercent/100);}}
 PointF LogicalPoint(Point point){return new PointF(point.X*340f/Width,point.Y*210f/Height);}
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool PhysicalToLogicalPointForPerMonitorDPI(IntPtr window,ref Point point);
 bool IsPondScreenPoint(int x,int y){
  if(!Visible)return false;
  var screen=new Point(x,y);PhysicalToLogicalPointForPerMonitorDPI(Handle,ref screen);
  var point=LogicalPoint(PointToClient(screen));
  return FishInsideWater(point.X-pond.X,point.Y-pond.Y,0);
 }
 void PetPointerDown(object sender,MouseEventArgs e){
  if(e.Button!=MouseButtons.Left)return;
  pointerStart=PointToScreen(e.Location);dragOrigin=Location;dragging=false;pointerDown=true;Capture=true;
 }
 void MovePetPointer(Point screen){
  if(!pointerDown)return;
  var threshold=SystemInformation.DragSize;
  if(!dragging&&!new Rectangle(pointerStart.X-threshold.Width/2,pointerStart.Y-threshold.Height/2,threshold.Width,threshold.Height).Contains(screen))dragging=true;
  if(dragging){Location=new Point(dragOrigin.X+screen.X-pointerStart.X,dragOrigin.Y+screen.Y-pointerStart.Y);PresentSurface();}
 }
 void PetPointerMove(object sender,MouseEventArgs e){MovePetPointer(PointToScreen(e.Location));}
 void PetPointerUp(object sender,MouseEventArgs e){
  if(e.Button!=MouseButtons.Left||!pointerDown)return;
  MovePetPointer(PointToScreen(e.Location));bool moved=dragging;pointerDown=false;Capture=false;
  if(moved)return;
  var point=LogicalPoint(e.Location);
  if(FishInsideWater(point.X-pond.X,point.Y-pond.Y,0))CatchAt(point,-1);
  else if(point.X>300&&point.Y<80)OpenMenu();
 }
 void SetPetScale(int percent){
  if(Array.IndexOf(PetScaleOptions,percent)<0)return;
  var area=Screen.FromControl(this).WorkingArea;var bottomRight=new Point(Right,Bottom);
  data.PetScalePercent=percent;Size=ScaledPetSize;
  Location=new Point(Math.Max(area.Left,Math.Min(bottomRight.X-Width,area.Right-Width)),Math.Max(area.Top,Math.Min(bottomRight.Y-Height,area.Bottom-Height)));
  PresentSurface();Save();
 }
 void AddPetScaleSetting(){
  var row=new PondCard{Left=12,Top=190,Width=438,Height=40};
  row.Controls.Add(MakeLabel("整体尺寸",12,7,95,25,true));
  for(int i=0;i<PetScaleOptions.Length;i++){
   int percent=PetScaleOptions[i];var choice=MakeButton(percent+"%",59,27,data.PetScalePercent==percent);
   choice.Location=new Point(110+i*63,7);choice.Click+=(s,e)=>{SetPetScale(percent);RenderPage();};row.Controls.Add(choice);
  }
  content.Controls.Add(row);
 }
}
