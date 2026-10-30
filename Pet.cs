using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Windows.Forms;

[DataContract] public class SaveData {
 [DataMember] public string Nickname="小猫";
 [DataMember] public bool? AlwaysOnTop; [DataMember] public bool? HideOnFullscreen; [DataMember] public bool? ShowKeys; [DataMember] public int Coins=0; [DataMember] public int Experience=0; [DataMember] public int Pond=0; [DataMember] public int Skin=0;
  [DataMember] public int[] Inventory=new int[50]; [DataMember] public bool[] Seen=new bool[50]; [DataMember] public bool[] Skins=new bool[]{true,false,false,false,false,false,false};
 [DataMember] public int Clothes=0; [DataMember] public bool[] OwnedClothes=new bool[]{true,false,false,false,false,false,false};
 [DataMember] public int Body=0; [DataMember] public bool[] BodySkins=new bool[]{true,false,false,false,false,false,false}; [DataMember] public int TotalDraws=0; [DataMember] public int PityRare=0; [DataMember] public int PityLegend=0;
 [DataMember] public int EconomyVersion=1; [DataMember] public bool[] UnlockedPonds=new bool[]{true,false,false,false,false}; [DataMember] public int[] PondCatches=new int[5]; [DataMember] public bool[] ClaimedGoals=new bool[7]; [DataMember] public bool[] GoalCosmetics=new bool[7];
}
class Fish { public float X,Y,V,Phase,Heading,TargetHeading,TargetSpeed,Depth,Size; public int Type,Shape,TurnIn; }
partial class Pet : Form {
 [DllImport("user32.dll")] static extern bool ReleaseCapture();
 [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int m,int w,int l);
 readonly string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"save.json");
 readonly string[] names=GameBalance.FishNames;
 readonly int[] prices=GameBalance.FishPrices;
 readonly int[] requirements=GameBalance.PondRequirements;
 SaveData data; Random random=new Random(); List<Fish> fishes=new List<Fish>(); InputMonitor input; Timer timer; readonly System.Diagnostics.Stopwatch gameClock=System.Diagnostics.Stopwatch.StartNew(); double logicTime,roomRefreshTime,lastSaveTime; bool savePending,caughtIsNew; int frame=0; int active=-1,flash=0,paw=0,caughtType=-1,caughtTicks=0,caughtCell=-1; string toast=""; int toastTicks=0; Form menu; Image cat; Image scene; Image roomCat; Image catPaw; Image fishArt; Image lateFishArt; Image pondArt; Image hatArt; Image windowArt; Image bodyArt; Image clothesArt; Image[] extraFishArt; readonly Queue<int> respawns=new Queue<int>(); int lastCatchFrame=-100; RoomServer roomServer; RoomClient room; ListBox roomList; Label roomStatus; const int roomPort=37428; string cachedAddress; string activeRoomCode="",roomNotice="";
 const int cols=11, rows=4; string[] labels={"Q","W","E","R","T","Y","U","I","O","P","⌁","A","S","D","F","G","H","J","K","L",";","'","Z","X","C","V","B","N","M",",",".","/","空","1","2","3","4","5","6","7","8","9","0","↵","鼠标"};
 public Pet() {
  data=LoadSave();NormalizeSave(); Text="小猫捉鱼桌宠"; FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.Manual; Size=new Size(340,210); Location=new Point(Screen.PrimaryScreen.WorkingArea.Right-Width-20,Screen.PrimaryScreen.WorkingArea.Bottom-Height-10); TopMost=data.AlwaysOnTop!=false; ShowInTaskbar=false; DoubleBuffered=false;
  fishShadowArt=LoadAsset("水下鱼影.png");bodyArt=LoadAsset("猫咪皮肤.png");lateFishArt=LoadAsset("后期鱼种.png");pondArt=LoadAsset("清新四季鱼塘.png")??LoadAsset("四季鱼塘.png");hatArt=LoadAsset("时装帽子.png");windowArt=LoadAsset("异形窗口.png")??LoadAsset("手绘窗口.png");clothesArt=LoadAsset("猫咪衣服.png");extraFishArt=new[]{LoadAsset("花园扩展鱼.png"),LoadAsset("月光扩展鱼.png"),LoadAsset("海边扩展鱼.png"),LoadAsset("莲花扩展鱼.png"),LoadAsset("雪境扩展鱼.png")};
  string fishArtPath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"鱼图鉴.png");if(File.Exists(fishArtPath))fishArt=Image.FromFile(fishArtPath);
  string pawPath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"猫爪.png");if(File.Exists(pawPath))catPaw=Image.FromFile(pawPath);
  string roomCatPath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"猫咪身体.png"); if(File.Exists(roomCatPath)) roomCat=Image.FromFile(roomCatPath);
  string scenePath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"清新鱼塘.png"); if(File.Exists(scenePath)) scene=Image.FromFile(scenePath);
  string asset=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"cat.png"); if(File.Exists(asset)) cat=Image.FromFile(asset);
  for(int i=0;i<4;i++) Spawn();
  input=new InputMonitor();
  timer=new Timer(); timer.Interval=33; timer.Tick+=(s,e)=>Tick(); timer.Start();
  MouseDown+=(s,e)=>{ if(e.Button==MouseButtons.Left && e.Y<78 && e.X<300){ReleaseCapture(); SendMessage(Handle,0xA1,2,0);} };
  MouseClick+=(s,e)=>{ if(e.Button==MouseButtons.Left && e.X>300 && e.Y<80) OpenMenu(); if(e.Button==MouseButtons.Right) OpenMenu(); };
#if UITEST
  Shown+=(s,e)=>{OpenMenu();var qa=new Timer{Interval=1500};qa.Tick+=(o,a)=>{qa.Stop();using(var bmp=new Bitmap(menu.Width,menu.Height)){menu.DrawToBitmap(bmp,new Rectangle(0,0,bmp.Width,bmp.Height));bmp.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"界面布局检查.png"));}Close();};qa.Start();};
#endif
  FormClosed+=(s,e)=>{timer.Stop();input.Dispose();LeaveRoom();Save();DisposeRenderCache();};
 }
 SaveData LoadSave(){foreach(string file in new[]{path,path+".bak"})try {using(var f=File.OpenRead(file))return (SaveData)new DataContractJsonSerializer(typeof(SaveData)).ReadObject(f);}catch{}return new SaveData();}
 void Save(){try {string temp=path+".tmp";using(var f=File.Create(temp))new DataContractJsonSerializer(typeof(SaveData)).WriteObject(f,data);if(File.Exists(path))File.Replace(temp,path,path+".bak");else File.Move(temp,path);}catch(Exception e){System.Diagnostics.Debug.WriteLine("存档失败："+e.Message);}}
 void Spawn(){
  int type=GameBalance.PickFish(data.Pond,random.NextDouble(),random.NextDouble());PointF start=KeyPoint(random.Next(45));float heading=(float)(random.NextDouble()*Math.PI*2),speed=0.28f+(float)random.NextDouble()*0.44f;
  fishes.Add(new Fish{X=start.X-pond.X,Y=start.Y-pond.Y,V=speed,TargetSpeed=speed,Heading=heading,TargetHeading=heading,Phase=(float)(random.NextDouble()*Math.PI*2),Depth=0.18f+(float)random.NextDouble()*0.63f,Size=0.86f+(float)random.NextDouble()*0.31f,TurnIn=random.Next(55,125),Type=type,Shape=type%6});
 }
 void ReadInput(){InputMonitor.InputEvent value;int count=0;while(count++<128&&input.TryRead(out value)){if(room!=null&&room.Connected)room.Send("INPUT");if(value.Key==InputMonitor.MouseClick&&value.Window==Handle){var point=PointToClient(new Point(value.X,value.Y));if(value.Button==0x201&&FishInsideWater(point.X-pond.X,point.Y-pond.Y,0))CatchAt(point,-1);continue;}int key=value.Key==InputMonitor.MouseClick?44:KeyIndex(value.Key);if(key>=0)Catch(key);}}
 int KeyIndex(int vk){string rows1="QWERTYUIOP",rows2="ASDFGHJKL",rows3="ZXCVBNM"; char c=(char)vk; int i=rows1.IndexOf(c); if(i>=0)return i; i=rows2.IndexOf(c);if(i>=0)return 11+i; i=rows3.IndexOf(c);if(i>=0)return 22+i; if(vk>=48&&vk<=57)return 33+(vk==48?9:vk-49); if(vk>=96&&vk<=105)return 33+(vk==96?9:vk-97); if(vk==8)return 10; if(vk==32)return 32; if(vk==13)return 43; if(vk==186)return 20;if(vk==222)return 21;if(vk==188)return 29;if(vk==190)return 30;if(vk==191)return 31; return -1;}
 PointF attackPoint;
 void Catch(int index){CatchAt(KeyPoint(index),index);}
 void CatchAt(PointF point,int index){attackPoint=point;active=index; flash=7; paw=10; if(frame-lastCatchFrame<6){Invalidate();return;} float x=point.X-pond.X,y=point.Y-pond.Y; Fish found=null; float distance=float.MaxValue; foreach(var f in fishes){float dx=f.X-x,dy=f.Y-y,d=(float)Math.Sqrt(dx*dx+dy*dy);bool hit;if(index<0)hit=d<=16;else{var cell=KeyRectangle(index);float radius=12*f.Size;float nearestX=Math.Max(cell.Left,Math.Min(pond.X+f.X,cell.Right)),nearestY=Math.Max(cell.Top,Math.Min(pond.Y+f.Y,cell.Bottom));float ox=pond.X+f.X-nearestX,oy=pond.Y+f.Y-nearestY;hit=ox*ox+oy*oy<=radius*radius;}if(hit&&d<distance){distance=d;found=f;}} if(found!=null){int t=found.Type; caughtType=t;caughtCell=index;caughtTicks=60; fishes.Remove(found); data.Inventory[t]++; bool first=!data.Seen[t]; caughtIsNew=first; data.Seen[t]=true; data.Experience++;data.PondCatches[data.Pond]++;lastCatchFrame=frame;UnlockEarnedPonds(); if(room!=null&&room.Connected)room.Send("CATCH\t"+t); toast=(first?"新鱼！":"捕获！")+names[t];toastTicks=45;respawns.Enqueue(frame+random.Next(60,121));savePending=true;} Invalidate();}
 void Tick(){
  ReadInput();double now=gameClock.Elapsed.TotalMilliseconds;int steps=0;
  while(now-logicTime>=50&&steps++<4){logicTime+=50;frame++;while(respawns.Count>0&&respawns.Peek()<=frame){respawns.Dequeue();if(fishes.Count<4)Spawn();}foreach(var fish in fishes)MoveFish(fish);if(flash>0)flash--;if(paw>0)paw--;if(caughtTicks>0)caughtTicks--;if(toastTicks>0)toastTicks--;}
  if(now-logicTime>200)logicTime=now;
  if(now>=nextVisibilityCheck){ApplyWindowSettings();nextVisibilityCheck=now+350;}
  if(now>=roomRefreshTime){UpdateRoomList();roomRefreshTime=now+250;}
  if(savePending&&now-lastSaveTime>=2000){Save();savePending=false;lastSaveTime=now;}
  PresentSurface();
 }
 static GraphicsPath RoundedPond(int x,int y,int width,int height,int radius){var p=new GraphicsPath();int d=radius*2;p.AddArc(x,y,d,d,180,90);p.AddArc(x+width-d,y,d,d,270,90);p.AddArc(x+width-d,y+height-d,d,d,0,90);p.AddArc(x,y+height-d,d,d,90,90);p.CloseFigure();return p;}
 protected override void OnPaint(PaintEventArgs e){}
 protected override void OnPaintBackground(PaintEventArgs e){}
 void RenderScene(Graphics g){g.SmoothingMode=SmoothingMode.AntiAlias;
 DrawCachedBackground(g);
 foreach(var f in fishes)DrawFishShadow(g,f);
 if(flash>0){PointF point=attackPoint;float x=point.X,y=point.Y;using(var p=new Pen(Color.White,2)){g.DrawEllipse(p,x-9,y-5,18,10);g.DrawEllipse(p,x-4,y-3,8,6);}}
 if(scene==null){if(cat!=null)g.DrawImage(cat,112,paw>0?1:0,105,100);else {using(var b=new SolidBrush(Color.FloralWhite))g.FillEllipse(b,130,14,80,65);}}
 if(room!=null&&room.Connected)DrawRoom(g);DrawCat(g,205,35,115,78,data.Skin,paw);
 DrawCatchEffects(g);
 using(var paper=new SolidBrush(Color.FromArgb(252,245,230)))using(var outline=new Pen(Color.FromArgb(194,157,111),1))using(var ink=new SolidBrush(Color.FromArgb(133,83,43))){
  g.FillEllipse(paper,306,55,27,27);g.DrawEllipse(outline,306.5f,55.5f,26,26);
  var teeth=new PointF[32];for(int i=0;i<teeth.Length;i++){double angle=(i-.5)*Math.PI/16;float radius=i%4==1||i%4==2?8.6f:6.4f;teeth[i]=new PointF(319.5f+(float)Math.Cos(angle)*radius,68.5f+(float)Math.Sin(angle)*radius);}
  using(var gear=new GraphicsPath()){gear.AddPolygon(teeth);gear.AddEllipse(316.3f,65.3f,6.4f,6.4f);g.FillPath(ink,gear);}
 }

 }
 void DrawCat(Graphics g,int x,int y,int w,int h,int skin,int animation=0,int body=-1,int clothes=-1){
  int fittedW=Math.Min(w,(int)(h*1.5f)),fittedH=(int)(fittedW/1.5f);x+=(w-fittedW)/2;y+=(h-fittedH)/2;w=fittedW;h=fittedH;
  int bob=(int)(Math.Sin(frame*0.045)*1.4);float lean=animation>0?(float)Math.Sin(Math.Max(0,Math.Min(1,(10-animation)/10.0))*Math.PI):0;
  y+=bob;var pose=g.Save();if(lean>0){float stretch=lean*0.025f,tilt=lean*0.055f;using(var transform=new Matrix(1+stretch,-tilt,0,1,-(x+w)*stretch,(x+w)*tilt))g.MultiplyTransform(transform);}
  DrawCatSprite(g,x,y,w,h,skin,body<0?data.Body:body,clothes<0?data.Clothes:clothes);
  g.Restore(pose);
 }
 void DrawCatchEffects(Graphics g){

  if(paw>0&&catPaw!=null){PointF point=attackPoint;float x=point.X,y=point.Y;DrawPawSprite(g,x,y,paw);}
  if(caughtTicks>0&&caughtType>=0) DrawCatchBubble(g,215,4,caughtType,caughtIsNew); }
 void DrawCatchBubble(Graphics g,int x,int y,int fish,bool isNew=false){
  int quality=GameBalance.FishQuality[fish];bool rare=quality>=2;Color tint=FishNameColor(fish);Color fill=new[]{Color.FromArgb(255,250,232),Color.FromArgb(231,246,211),Color.FromArgb(222,240,255),Color.FromArgb(243,227,255),Color.FromArgb(255,239,184)}[quality];using(var bg=new SolidBrush(fill))using(var border=new Pen(tint,1.8f)){g.FillEllipse(bg,x,y,48,35);g.FillPolygon(bg,new Point[]{new Point(x+22,y+30),new Point(x+29,y+30),new Point(x+26,y+40)});g.DrawEllipse(border,x,y,48,35);}
  DrawFishArt(g,fish,new Rectangle(x+3,y+3,42,28));if(rare)using(var sparkle=new SolidBrush(tint)){g.FillPolygon(sparkle,new[]{new Point(x+44,y-2),new Point(x+46,y+2),new Point(x+50,y+4),new Point(x+46,y+6),new Point(x+44,y+10),new Point(x+42,y+6),new Point(x+38,y+4),new Point(x+42,y+2)});}
  if(isNew)using(var badge=UiOutline(new Rectangle(x-18,y-2,32,14),6))using(var badgeFill=new SolidBrush(Color.FromArgb(225,84,51)))using(var font=new Font("Arial",7.5f,FontStyle.Bold))using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){g.FillPath(badgeFill,badge);g.DrawString("NEW",font,Brushes.White,new RectangleF(x-18,y-2,32,14),format);}
 }
 void BuildRoomTab(TabPage page){var name=new TextBox{Left=15,Top=25,Width=115,Text="小猫"};var host=new TextBox{Left=145,Top=25,Width=155,Text="127.0.0.1"};page.Controls.Add(new Label{Left=15,Top=6,Text="昵称"});page.Controls.Add(new Label{Left=145,Top=6,Text="房主局域网 IP"});page.Controls.Add(name);page.Controls.Add(host);var create=new Button{Left=15,Top=55,Width=110,Text="创建房间"};var join=new Button{Left=135,Top=55,Width=110,Text="加入房间"};var leave=new Button{Left=255,Top=55,Width=110,Text="离开房间"};page.Controls.Add(create);page.Controls.Add(join);page.Controls.Add(leave);roomStatus=new Label{Left=15,Top=90,Width=350,Height=40};page.Controls.Add(roomStatus);roomList=new ListBox{Left=15,Top=135,Width=350,Height=150};page.Controls.Add(roomList);create.Click+=(s,e)=>{try{LeaveRoom();roomServer=new RoomServer(roomPort);room=new RoomClient("127.0.0.1",roomPort,name.Text);room.Send("SKIN\t"+data.Skin);UpdateRoomList();}catch(Exception ex){LeaveRoom();MessageBox.Show("创建房间失败："+ex.Message);}};join.Click+=(s,e)=>{try{LeaveRoom();room=new RoomClient(host.Text.Trim(),roomPort,name.Text);room.Send("SKIN\t"+data.Skin);UpdateRoomList();}catch(Exception ex){LeaveRoom();MessageBox.Show("加入房间失败："+ex.Message);}};leave.Click+=(s,e)=>{LeaveRoom();UpdateRoomList();};UpdateRoomList();}
 void UpdateRoomList(){if(roomList==null||roomList.IsDisposed)return;var players=room!=null?room.Snapshot():new List<RoomPlayer>();var lines=new List<string>();foreach(var p in players)lines.Add(p.Name+"    操作 "+p.Inputs+"    捕鱼 "+p.Fish);string current=String.Join("\n",lines.ToArray());string old="";foreach(var item in roomList.Items)old+=item.ToString()+"\n";if(old.TrimEnd('\n')!=current){roomList.Items.Clear();roomList.Items.AddRange(lines.ToArray());}roomStatus.Text=roomNotice.Length>0?roomNotice:room!=null&&room.Connected?(roomServer!=null?"房间号 "+activeRoomCode+" · "+players.Count+"/6只猫":"已加入房间 "+activeRoomCode+" · "+players.Count+"/6只猫"):(room!=null?(room.Error.Length>0?room.Error:"房间已关闭或连接已断开"):"先创建房间，或输入朋友的房间号加入（同一局域网）。");}
 string LocalAddress(){if(cachedAddress!=null)return cachedAddress;try{foreach(var a in Dns.GetHostEntry(Dns.GetHostName()).AddressList)if(a.AddressFamily==AddressFamily.InterNetwork&&!IPAddress.IsLoopback(a))return cachedAddress=a.ToString();}catch{}return cachedAddress="请查询本机局域网 IP";}
 void LeaveRoom(){activeRoomCode="";roomNotice="";if(room!=null){room.Close();room=null;}if(roomServer!=null){roomServer.Close();roomServer=null;}}
 [STAThread] static void Main(){bool created;using(var instance=new System.Threading.Mutex(true,"Local\\CatFishingDesktopPet",out created)){if(!created)return;try{Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Pet());}finally{instance.ReleaseMutex();}}}
}































