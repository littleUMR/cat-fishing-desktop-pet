using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

partial class Pet {
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool LogicalToPhysicalPointForPerMonitorDPI(IntPtr window,ref Point point);
 public static void CheckMouseFishing(){
  using(var pet=new Pet()){
   pet.timer.Stop();pet.input.Dispose();
   InputMonitor.InputEvent pending;while(pet.input.TryRead(out pending)){}
   foreach(int scale in PetScaleOptions){pet.SetPetScale(scale);
   if(pet.Size!=new Size(340*scale/100,210*scale/100)||pet.LoadSave().PetScalePercent!=scale)throw new Exception("Scale size or persistence failed");
   for(int layout=0;layout<5;layout++){
    pet.data.Pond=layout;pet.fishes.Clear();pet.frame+=10;
    var target=new Fish{X=110-pet.pond.X,Y=130-pet.pond.Y,Type=0,Size=1};
    var mouse=pet.KeyPoint(44);
    var other=new Fish{X=mouse.X-pet.pond.X,Y=mouse.Y-pet.pond.Y,Type=1,Size=1};
    pet.fishes.Add(target);pet.fishes.Add(other);int before=pet.data.Inventory[0];
    var click=new Point((int)Math.Round(110*pet.Width/340f),(int)Math.Round(130*pet.Height/210f));
    pet.Show();var physical=pet.PointToScreen(click);LogicalToPhysicalPointForPerMonitorDPI(pet.Handle,ref physical);
    pet.active=-1;pet.paw=0;pet.flash=0;
    typeof(InputMonitor).GetMethod("Queue",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(pet.input,new object[]{new InputMonitor.InputEvent{Key=InputMonitor.MouseClick,Button=0x201,X=physical.X,Y=physical.Y,Window=IntPtr.Zero}});
    pet.ReadInput();
    if(pet.paw!=0||pet.flash!=0||pet.active!=-1||!pet.fishes.Contains(other))throw new Exception("Physical hook animated mouse key BEFORE local mouse down: pond "+layout+" scale "+scale);
    pet.OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,click.X,click.Y,0));
    if(!pet.fishes.Contains(target))throw new Exception("Mouse down caught fish before drag detection");
    pet.OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,click.X,click.Y,0));
    if(pet.fishes.Contains(target)||!pet.fishes.Contains(other)||pet.data.Inventory[0]!=before+1)throw new Exception("Clicked fish not caught immediately: "+layout);
    pet.frame+=10;
    typeof(InputMonitor).GetMethod("Queue",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(pet.input,new object[]{new InputMonitor.InputEvent{Key=InputMonitor.MouseClick,Button=0x201,Window=pet.Handle}});
    pet.ReadInput();
    if(!pet.fishes.Contains(other))throw new Exception("Hook caught unrelated mouse-area fish");
   var screen=physical;
   typeof(InputMonitor).GetMethod("Queue",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(pet.input,new object[]{new InputMonitor.InputEvent{Key=InputMonitor.MouseClick,Button=0x201,X=screen.X,Y=screen.Y,Window=IntPtr.Zero}});
   pet.ReadInput();
   if(!pet.fishes.Contains(other)||pet.active!=-1)throw new Exception("Transparent pond hook triggered mouse key");
    var empty=new Point(180*pet.Width/340,130*pet.Height/210);
    pet.OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,empty.X,empty.Y,0));
    pet.OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,empty.X,empty.Y,0));
    if(!pet.fishes.Contains(other))throw new Exception("Empty water caught unrelated fish");
    typeof(InputMonitor).GetMethod("Queue",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(pet.input,new object[]{new InputMonitor.InputEvent{Key=InputMonitor.MouseClick,Button=0x201,X=-32000,Y=-32000,Window=IntPtr.Zero}});
    pet.ReadInput();
    if(pet.fishes.Contains(other)||pet.active!=44)throw new Exception("Outside mouse fishing regressed");
    pet.fishes.Add(target);pet.frame+=10;var start=pet.Location;
    pet.OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,click.X,click.Y,0));
    pet.OnMouseMove(new MouseEventArgs(MouseButtons.Left,0,click.X+40,click.Y+30,0));
    pet.OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,click.X,click.Y,0));
    if(pet.Location!=new Point(start.X+40,start.Y+30)||!pet.fishes.Contains(target))throw new Exception("Drag moved incorrectly or caught fish");
    pet.OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,click.X,click.Y,0));pet.Capture=false;
    pet.OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,click.X,click.Y,0));
    if(!pet.fishes.Contains(target))throw new Exception("Cancelled gesture caught fish");
    pet.OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,click.X,click.Y,0));
    pet.OnMouseMove(new MouseEventArgs(MouseButtons.Left,0,click.X+1,click.Y,0));
    pet.OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,click.X+1,click.Y,0));
    if(pet.fishes.Contains(target))throw new Exception("Small hand movement did not click");
    Console.WriteLine("PASS click / drag / no duplicate / empty water / keyboard: pond "+layout+" scale "+scale);
   }
   pet.PresentSurface();pet.surfaceBitmap.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"桌宠-"+scale+".png"));
   }
   using(var stream=new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes("{\"Coins\":1234}")))pet.data=(SaveData)new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(SaveData)).ReadObject(stream);
   pet.NormalizeSave();if(pet.data.PetScalePercent!=100||pet.data.Coins!=1234)throw new Exception("Old save migration failed");
   Console.WriteLine("PASS scale persistence / old save migration / capture cancellation / small hand movement");
  }
 }
}
class MouseFishingTest {
 [STAThread] static int Main(){try{Pet.CheckMouseFishing();return 0;}catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
