using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class PondPopup : Form {
 public PondPopup(){DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;}
 protected override CreateParams CreateParams {get{var value=base.CreateParams;value.ExStyle|=0x02000000;return value;}}
}
class PondPage : Panel {
 public PondPage(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.SupportsTransparentBackColor,true);BackColor=Color.Transparent;}
}
class PondButton : Control {
 bool hover;
 public PondButton(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.SupportsTransparentBackColor|ControlStyles.StandardClick,true);BackColor=Color.Transparent;TabStop=true;AccessibleRole=AccessibleRole.PushButton;}
 protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}protected override void OnMouseLeave(EventArgs e){hover=false;Invalidate();base.OnMouseLeave(e);}
 protected override void OnEnabledChanged(EventArgs e){Invalidate();base.OnEnabledChanged(e);}protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(Enabled&&(e.KeyCode==Keys.Space||e.KeyCode==Keys.Enter)){OnClick(EventArgs.Empty);e.Handled=true;}}
 protected override void OnPaint(PaintEventArgs e){e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;using(var path=Pet.UiOutline(new Rectangle(1,1,Width-3,Height-3),12))using(var fill=new SolidBrush(!Enabled?Color.FromArgb(225,221,205):hover?ControlPaint.Light(FillColor):FillColor))using(var border=new Pen(Color.FromArgb(173,135,86),1.3f)){e.Graphics.FillPath(fill,path);e.Graphics.DrawPath(border,path);}TextRenderer.DrawText(e.Graphics,Text,Font,new Rectangle(3,1,Width-6,Height-3),Enabled?ForeColor:Color.FromArgb(145,133,115),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);}
 public Color FillColor=Color.FromArgb(249,235,207);
}
class PondCard : Panel {
 public PondCard(){SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.SupportsTransparentBackColor,true);BackColor=Color.Transparent;}
 protected override void OnPaint(PaintEventArgs e){e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;using(var path=Pet.UiOutline(new Rectangle(1,1,Width-3,Height-3),15))using(var brush=new SolidBrush(Color.FromArgb(248,235,208)))using(var border=new Pen(Color.FromArgb(224,199,158),1.4f)){e.Graphics.FillPath(brush,path);e.Graphics.DrawPath(border,path);}base.OnPaint(e);}
}
partial class Pet {
 Panel content; Label windowTitle; Bitmap popupFrame; string pageName="鱼类图鉴"; int selectedFish=-1,fishPage=0,fishPondIndex=-1,skinPage=0,pondPage=0,goalPage=0;
 readonly Color ink=Color.FromArgb(92,57,36), paper=Color.FromArgb(255,248,230), card=Color.FromArgb(247,230,197), green=Color.FromArgb(122,175,94);
 void OpenMenu(){if(menu!=null&&!menu.IsDisposed){menu.Activate();return;}if(windowArt!=null)popupFrame=new Bitmap(windowArt,new Size(500,430));menu=new PondPopup{Text="小猫捉鱼",ClientSize=new Size(500,430),StartPosition=FormStartPosition.Manual,FormBorderStyle=FormBorderStyle.None,ShowInTaskbar=false,TopMost=true,BackColor=paper,BackgroundImage=popupFrame,BackgroundImageLayout=ImageLayout.None,Font=new Font("Microsoft YaHei UI",9)};
 var header=new Panel{Left=22,Top=38,Width=177,Height=48,BackColor=Color.Transparent};windowTitle=MakeLabel(pageName,7,11,165,27,true);windowTitle.Font=new Font("Microsoft YaHei UI",12,FontStyle.Bold);header.Controls.Add(windowTitle);menu.Controls.Add(header);
 var navigation=new FlowLayoutPanel{Left=22,Top=100,Width=456,Height=29,Padding=new Padding(0),BackColor=Color.Transparent,WrapContents=false};string[] pages={"鱼类图鉴","鱼篓","猫猫衣橱","鱼塘选择","成长目标","设置","联机房间"};foreach(string name in pages){string target=name;var button=MakeButton(name,63,27,false);button.Margin=new Padding(0,0,2,0);button.Click+=(s,e)=>{if(pageName==target&&!(target=="鱼塘选择"&&pondInfoIndex>=0))return;if(target=="鱼塘选择")pondInfoIndex=-1;if(target=="鱼类图鉴"||target=="鱼篓"){fishPondIndex=data.Pond;fishPage=0;selectedFish=-1;}pageName=target;RenderPage();};navigation.Controls.Add(button);}menu.Controls.Add(navigation);
 content=new PondPage{Left=22,Top=136,Width=456,Height=236,AutoScroll=false};menu.Controls.Add(content);
 var close=MakeButton("×",25,24,false);close.Location=new Point(463,48);close.Click+=(s,e)=>menu.Close();menu.Controls.Add(close);
 header.MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left){ReleaseCapture();SendMessage(menu.Handle,0xA1,2,0);}};
 Rectangle area=Screen.FromControl(this).WorkingArea;menu.Location=new Point(Math.Max(area.Left,Math.Min(Left+Width-menu.Width,area.Right-menu.Width)),Math.Max(area.Top,Math.Min(Top-menu.Height-6,area.Bottom-menu.Height)));
 menu.Region=CreatePopupShape(popupFrame);
 menu.FormClosed+=(s,e)=>{StopLotteryAnimation();roomList=null;roomStatus=null;content=null;menu.BackgroundImage=null;if(popupFrame!=null){popupFrame.Dispose();popupFrame=null;}};RenderPage();menu.Show(this);}
 PondButton MakeButton(string text,int width,int height,bool primary){return new PondButton{Text=text,Width=width,Height=height,FillColor=primary?green:Color.FromArgb(249,236,211),ForeColor=ink,Font=new Font("Microsoft YaHei UI",8.5f),Cursor=Cursors.Hand};}
 Label MakeLabel(string text,int x,int y,int width,int height,bool bold){return new Label{Text=text,Left=x,Top=y,Width=width,Height=height,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft,ForeColor=ink,BackColor=Color.Transparent,Font=new Font("Microsoft YaHei UI",bold?10:9,bold?FontStyle.Bold:FontStyle.Regular)};}
 void RenderPage(){
  if(content==null||content.IsDisposed)return;
  if(pageName!="猫猫衣橱"||wardrobeMode!="金币抽奖")StopLotteryAnimation();
  if(windowTitle!=null&&windowTitle.Text!=pageName)windowTitle.Text=pageName;
  var previous=content;var next=new PondPage{Bounds=previous.Bounds,Visible=false};content=next;roomList=null;roomStatus=null;menu.SuspendLayout();
  try{
   content.Controls.Add(MakeLabel("金币 "+data.Coins+"   熟练度 "+data.Experience,9,2,440,24,false));
   if(pageName=="鱼类图鉴"||pageName=="鱼篓")RenderFish();else if(pageName=="猫猫衣橱")RenderSkins();else if(pageName=="鱼塘选择")RenderPonds();else if(pageName=="设置")RenderSettings();else if(pageName=="成长目标")RenderGoals();else RenderRoom();
   menu.Controls.Add(next);next.BringToFront();next.Visible=true;menu.Controls.Remove(previous);previous.Dispose();
  }catch{content=previous;next.Dispose();throw;}
  finally{menu.ResumeLayout(false);}
 }
 void RenderFish(){
  bool inventory=pageName=="鱼篓";if(fishPondIndex<0)fishPondIndex=data.Pond;var pondFish=GameBalance.PondFish(fishPondIndex);int first=fishPage*6,last=Math.Min(pondFish.Count,first+6);if(pondFish.IndexOf(selectedFish)<first||pondFish.IndexOf(selectedFish)>=last)selectedFish=-1;
  var pondTitle=MakeLabel(GameBalance.PondNames[fishPondIndex],38,29,114,25,true);pondTitle.Font=new Font("Microsoft YaHei UI",9,FontStyle.Bold);pondTitle.TextAlign=ContentAlignment.MiddleCenter;content.Controls.Add(pondTitle);foreach(int direction in new[]{-1,1}){int step=direction;var switchPond=MakeButton(direction<0?"‹":"›",25,25,false);switchPond.Location=new Point(direction<0?9:155,29);switchPond.Click+=(s,e)=>{fishPondIndex=(fishPondIndex+step+GameBalance.PondNames.Length)%GameBalance.PondNames.Length;fishPage=0;selectedFish=-1;RenderPage();};content.Controls.Add(switchPond);}int discovered=0;foreach(int id in pondFish)if(data.Seen[id])discovered++;var progress=MakeLabel("已发现 "+discovered+" / "+pondFish.Count,187,29,110,25,false);progress.Font=new Font("Microsoft YaHei UI",8.5f);content.Controls.Add(progress);
  for(int i=first;i<last;i++){int fish=pondFish[i];int slot=i-first;var tile=new Panel{Left=9+(slot%3)*96,Top=62+(slot/3)*62,Width=89,Height=54,BackColor=Color.Transparent,Cursor=Cursors.Hand};tile.Paint+=(s,e)=>{e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;using(var path=RoundedPond(1,1,86,51,8))using(var fill=new SolidBrush(card))using(var border=new Pen(selectedFish==fish?Color.OliveDrab:Color.FromArgb(214,181,135),selectedFish==fish?2:1)){e.Graphics.FillPath(fill,path);e.Graphics.DrawPath(border,path);}if(data.Seen[fish]){DrawFishArt(e.Graphics,fish,new Rectangle(inventory?5:9,3,inventory?45:70,30));}else using(var f=new Font("Microsoft YaHei UI",18,FontStyle.Bold))using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})e.Graphics.DrawString("？",f,Brushes.SaddleBrown,new RectangleF(5,4,78,29),format);using(var f=new Font("Microsoft YaHei UI",9f)){TextRenderer.DrawText(e.Graphics,data.Seen[fish]?names[fish]:"未发现",f,new Rectangle(3,33,82,18),data.Seen[fish]?FishNameColor(fish):ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);}if(inventory)using(var f=new Font("Microsoft YaHei UI",7.5f)){TextRenderer.DrawText(e.Graphics,"×"+UiCount(data.Inventory[fish]),f,new Rectangle(52,9,33,18),ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding|TextFormatFlags.SingleLine);}};tile.Click+=(s,e)=>{if(selectedFish==fish)return;selectedFish=fish;RenderPage();};content.Controls.Add(tile);}
  AddPager(fishPage,(pondFish.Count+5)/6,9,187,p=>{fishPage=p;RenderPage();});int x=304;int stock=selectedFish>=0?data.Inventory[selectedFish]:0;
  RenderFishInfo(selectedFish,inventory,x);
  if(inventory){content.Controls.Add(MakeLabel("出售数量",x,96,65,23,false));var quantity=new NumericUpDown{Left=x+67,Top=94,Width=73,Minimum=1,Maximum=Math.Max(1,stock),Value=Math.Max(1,stock),Enabled=stock>0,Font=new Font("Microsoft YaHei UI",8.5f)};content.Controls.Add(quantity);
   var sell=MakeButton("出售所选数量",140,29,true);sell.Location=new Point(x,125);sell.Enabled=stock>0;sell.Click+=(s,e)=>{if(SellFish(selectedFish,(int)quantity.Value)>0){Save();RenderPage();}};content.Controls.Add(sell);
   var species=MakeButton("此鱼种全部出售",140,29,false);species.Location=new Point(x,160);species.Enabled=stock>0;species.Click+=(s,e)=>{if(selectedFish>=0&&SellFish(selectedFish,data.Inventory[selectedFish])>0){Save();RenderPage();}};content.Controls.Add(species);
   int total=0,value=0;for(int i=0;i<data.Inventory.Length;i++){total+=data.Inventory[i];value+=data.Inventory[i]*prices[i];}var all=MakeButton("全部出售 · "+UiCount(value)+"币",140,29,true);all.Location=new Point(x,194);all.Enabled=total>0;all.Click+=(s,e)=>{SellAllFish();Save();RenderPage();};content.Controls.Add(all);
  }
 }
 static string UiCount(int value){return value>=100000000?(value/100000000d).ToString("0.#")+"亿":value>=10000?(value/10000d).ToString("0.#")+"万":value.ToString();}
 int SellFish(int fish,int quantity){if(fish<0||fish>=data.Inventory.Length||quantity<=0)return 0;int count=GameBalance.AvailableQuantity(data.Inventory[fish],quantity);data.Inventory[fish]-=count;data.Coins+=count*prices[fish];return count;}
 void SellAllFish(){for(int i=0;i<data.Inventory.Length;i++)SellFish(i,data.Inventory[i]);}
 void RenderSkins(){RenderWardrobe();}
 void RenderPonds(){if(pondInfoIndex>=0){RenderPondSpecies();return;}
  for(int i=pondPage*3;i<Math.Min(GameBalance.PondNames.Length,(pondPage+1)*3);i++){int index=i,slot=i%3;var tile=new PondCard{Left=9+slot*151,Top=31,Width=142,Height=164,Cursor=Cursors.Hand};tile.MouseClick+=(s,e)=>{if(e.Y<75)ShowPondFish(index);};tile.Paint+=(s,e)=>{DrawPondArt(e.Graphics,index,new Rectangle(6,7,130,64));float progress=data.UnlockedPonds[index]?1:Math.Min(1,data.Experience/(float)Math.Max(1,requirements[index]));using(var b=new SolidBrush(Color.FromArgb(225,212,185)))e.Graphics.FillRectangle(b,11,122,120,4);using(var b=new SolidBrush(Color.FromArgb(128,175,176)))e.Graphics.FillRectangle(b,11,122,120*progress,4);};tile.Controls.Add(MakeLabel(GameBalance.PondNames[i],11,75,125,23,true));tile.Controls.Add(MakeLabel(data.UnlockedPonds[i]?"累计捕获 "+UiCount(data.PondCatches[i]):"熟练度 "+UiCount(data.Experience)+" / "+UiCount(requirements[i]),11,100,129,19,false));var button=MakeButton(data.Pond==i?"当前鱼塘":data.UnlockedPonds[i]?"前往鱼塘":"尚未解锁",120,27,true);button.Location=new Point(11,132);button.Enabled=data.UnlockedPonds[i];button.Click+=(s,e)=>{data.Pond=index;fishes.Clear();respawns.Clear();for(int j=0;j<4;j++)Spawn();Save();RenderPage();};tile.Controls.Add(button);content.Controls.Add(tile);}
  AddPager(pondPage,(GameBalance.PondNames.Length+2)/3,9,201,p=>{pondPage=p;RenderPage();});content.Controls.Add(MakeLabel(NextGoal(),139,202,305,22,false));
 }
 void RenderGoals(){
  for(int i=goalPage*3;i<Math.Min(GameBalance.Milestones.Length,(goalPage+1)*3);i++){int index=i;int y=31+(i%3)*55;var tile=new PondCard{Left=9,Top=y,Width=446,Height=51};tile.Controls.Add(MakeLabel(GameBalance.MilestoneNames[i],11,4,150,23,true));tile.Controls.Add(MakeLabel("奖励 "+GameBalance.MilestoneRewards[i]+" 金币 + "+GameBalance.MilestoneOutfitName(i),11,28,318,19,false));tile.Controls.Add(MakeLabel(data.Experience+" / "+GameBalance.Milestones[i],170,6,160,20,false));var claim=MakeButton(data.ClaimedGoals[i]?"已领取":data.Experience>=GameBalance.Milestones[i]?"领取奖励":"继续积累",93,29,true);claim.Location=new Point(340,10);claim.Enabled=!data.ClaimedGoals[i]&&data.Experience>=GameBalance.Milestones[i];claim.Click+=(s,e)=>{if(!data.ClaimedGoals[index]&&data.Experience>=GameBalance.Milestones[index]){data.ClaimedGoals[index]=true;data.Coins+=GameBalance.MilestoneRewards[index];GrantGoalCosmetic(index,true);Save();RenderPage();}};tile.Controls.Add(claim);content.Controls.Add(tile);}
  AddPager(goalPage,(GameBalance.Milestones.Length+2)/3,9,201,p=>{goalPage=p;RenderPage();});
 }
 void AddPager(int page,int pages,int x,int y,Action<int> changed){if(pages<=1)return;var previous=MakeButton("‹",28,23,false);previous.Location=new Point(x,y);previous.Enabled=page>0;previous.Click+=(s,e)=>changed(page-1);content.Controls.Add(previous);content.Controls.Add(MakeLabel((page+1)+" / "+pages,x+35,y+2,52,21,false));var next=MakeButton("›",28,23,false);next.Location=new Point(x+87,y);next.Enabled=page+1<pages;next.Click+=(s,e)=>changed(page+1);content.Controls.Add(next);}
 public static GraphicsPath UiOutline(Rectangle bounds,int diameter){var p=new GraphicsPath();p.AddArc(bounds.X,bounds.Y,diameter,diameter,180,90);p.AddArc(bounds.Right-diameter,bounds.Y,diameter,diameter,270,90);p.AddArc(bounds.Right-diameter,bounds.Bottom-diameter,diameter,diameter,0,90);p.AddArc(bounds.X,bounds.Bottom-diameter,diameter,diameter,90,90);p.CloseFigure();return p;}
 void RenderSettings(){var panel=new PondCard{Left=12,Top=35,Width=438,Height=94};panel.Controls.Add(MakeLabel("显示键位",20,18,220,30,true));panel.Controls.Add(MakeLabel("关闭后仍可通过键盘和鼠标捕鱼",20,55,300,25,false));var toggle=new CheckBox{Appearance=Appearance.Button,TextAlign=ContentAlignment.MiddleCenter,Left=327,Top=23,Width=92,Height=34,Checked=data.ShowKeys!=false,FlatStyle=FlatStyle.Flat,Font=new Font("Microsoft YaHei UI",10,FontStyle.Bold)};Action refresh=()=>{toggle.Text=toggle.Checked?"已开启":"已关闭";toggle.BackColor=toggle.Checked?green:Color.LightGray;};refresh();toggle.CheckedChanged+=(s,e)=>{data.ShowKeys=toggle.Checked;refresh();Save();Invalidate();};panel.Controls.Add(toggle);content.Controls.Add(panel);var quit=MakeButton("退出桌宠",120,38,false);quit.Location=new Point(12,164);quit.Click+=(s,e)=>Close();content.Controls.Add(quit);}
 void RenderRoom(){
  content.Controls.Add(MakeLabel("昵称",12,30,136,20,false));content.Controls.Add(MakeLabel("房间号 · 同一局域网",166,30,270,20,false));
  var name=new TextBox{Left=12,Top=54,Width=86,MaxLength=16,Text=data.Nickname??"小猫",Font=new Font("Microsoft YaHei UI",10)};
  var code=new TextBox{Left=166,Top=54,Width=172,MaxLength=9,CharacterCasing=CharacterCasing.Upper,Text=activeRoomCode,Font=new Font("Microsoft YaHei UI",10)};
  content.Controls.Add(name);content.Controls.Add(code);
  var rename=MakeButton("改名",50,26,false);rename.Location=new Point(103,53);rename.Click+=(s,e)=>{string nickname=name.Text.Trim();if(nickname.Length==0){roomNotice="昵称不能为空。";UpdateRoomList();return;}data.Nickname=nickname;Save();if(room!=null&&room.Connected){room.Send("NAME\t"+Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(nickname)));roomNotice="昵称已更新。";}else roomNotice="昵称已保存。";UpdateRoomList();};content.Controls.Add(rename);
  var copy=MakeButton("复制",86,26,false);copy.Location=new Point(350,53);copy.Enabled=activeRoomCode.Length>0;copy.Click+=(s,e)=>{if(activeRoomCode.Length>0){Clipboard.SetText(activeRoomCode);roomNotice="房间号已复制，发给同一局域网的朋友即可。";UpdateRoomList();}};content.Controls.Add(copy);
  var create=MakeButton("创建房间",105,29,true);create.Location=new Point(12,91);var join=MakeButton("加入房间",105,29,true);join.Location=new Point(128,91);var leave=MakeButton("离开房间",105,29,false);leave.Location=new Point(244,91);content.Controls.Add(create);content.Controls.Add(join);content.Controls.Add(leave);
  roomStatus=MakeLabel("",12,126,438,35,false);roomStatus.Font=new Font("Microsoft YaHei UI",8.5f);content.Controls.Add(roomStatus);
  roomList=new ListBox{Left=12,Top=166,Width=438,Height=57,BackColor=Color.FromArgb(255,252,242),ForeColor=ink,Font=new Font("Microsoft YaHei UI",10),BorderStyle=BorderStyle.FixedSingle};content.Controls.Add(roomList);
  Action<bool> connect=async hosting=>{string address,newCode;try{address=hosting?RoomCode.LocalAddress():RoomCode.Decode(code.Text);newCode=RoomCode.Encode(address);}catch(Exception ex){roomNotice=ex.Message;UpdateRoomList();return;}
   LeaveRoom();roomNotice="正在连接房间…";UpdateRoomList();create.Enabled=join.Enabled=leave.Enabled=false;
   RoomClient connected=null;try{if(hosting)roomServer=new RoomServer(roomPort);string nickname=name.Text.Trim();if(nickname.Length==0)nickname="小猫";data.Nickname=nickname;Save();connected=await System.Threading.Tasks.Task.Run(()=>new RoomClient(hosting?"127.0.0.1":address,roomPort,nickname));if(menu==null||menu.IsDisposed){connected.Close();LeaveRoom();return;}room=connected;activeRoomCode=newCode;roomNotice="";room.Send("SKIN\t"+data.Skin);room.Send("BODY\t"+data.Body);room.Send("CLOTHES\t"+data.Clothes);if(!code.IsDisposed)code.Text=newCode;if(!copy.IsDisposed)copy.Enabled=true;}
   catch(Exception){if(connected!=null)connected.Close();LeaveRoom();roomNotice=hosting?"创建失败：房间端口被占用，请先关闭其他游戏实例。":"加入失败：请确认房主已开房、房间号正确，且双方在同一局域网。\n若仍无法连接，请检查房主防火墙或 Wi-Fi 设备隔离。";}
   finally{if(!create.IsDisposed)create.Enabled=true;if(!join.IsDisposed)join.Enabled=true;if(!leave.IsDisposed)leave.Enabled=true;UpdateRoomList();}
  };
  create.Click+=(s,e)=>connect(true);join.Click+=(s,e)=>connect(false);leave.Click+=(s,e)=>{LeaveRoom();code.Text="";copy.Enabled=false;UpdateRoomList();};UpdateRoomList();
 }
}












