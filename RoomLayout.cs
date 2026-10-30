using System;
using System.Collections.Generic;
using System.Drawing;

partial class Pet {
 static readonly Rectangle[] GuestSeats={
  new Rectangle(0,48,106,71),new Rectangle(103,30,106,71),
  new Rectangle(0,123,106,71),new Rectangle(112,130,106,71),new Rectangle(234,122,106,71)
 };
 readonly Dictionary<int,int> guestSeats=new Dictionary<int,int>();
 void DrawRoom(Graphics graphics){DrawRoomGuests(graphics,room.Snapshot(),room.Id);}
 void DrawRoomGuests(Graphics graphics,List<RoomPlayer> players,int ownId){
  var present=new HashSet<int>();foreach(var player in players)if(player.Id!=ownId)present.Add(player.Id);
  var gone=new List<int>();foreach(int id in guestSeats.Keys)if(!present.Contains(id))gone.Add(id);foreach(int id in gone)guestSeats.Remove(id);
  foreach(var player in players){if(player.Id==ownId||guestSeats.ContainsKey(player.Id))continue;for(int seat=0;seat<GuestSeats.Length;seat++)if(!guestSeats.ContainsValue(seat)){guestSeats.Add(player.Id,seat);break;}}
  foreach(var player in players){int seat;if(player.Id==ownId||!guestSeats.TryGetValue(player.Id,out seat))continue;DrawGuest(graphics,player,seat);}
 }
 void DrawGuest(Graphics graphics,RoomPlayer player,int seat){
  Rectangle area=GuestSeats[seat];long elapsed=DateTime.UtcNow.Ticks-player.CatchAt;int animation=player.CatchType>=0&&elapsed>=0&&elapsed<TimeSpan.FromMilliseconds(500).Ticks?10-(int)(elapsed/TimeSpan.FromMilliseconds(50).Ticks):0;
  var saved=graphics.Save();if(seat==0||seat==2){graphics.TranslateTransform(area.Left+area.Right,0);graphics.ScaleTransform(-1,1);}
  DrawCat(graphics,area.X,area.Y,area.Width,area.Height,player.Skin,animation,player.Body,player.Clothes);graphics.Restore(saved);
  using(var font=new Font("Microsoft YaHei UI",8.5f,FontStyle.Bold))using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap}){
   var label=new RectangleF(area.X+5,area.Y+area.Height*.85f,area.Width-10,18);using(var paper=new SolidBrush(Color.FromArgb(245,255,250,234)))graphics.FillRectangle(paper,label);graphics.DrawString(player.Name,font,Brushes.SaddleBrown,label,format);
  }
  if(player.CatchType>=0&&elapsed>=0&&elapsed<TimeSpan.FromSeconds(3).Ticks){var bubble=graphics.Save();graphics.TranslateTransform(area.X+area.Width*.36f,Math.Max(2,area.Y-23));graphics.ScaleTransform(.85f,.85f);DrawCatchBubble(graphics,0,0,player.CatchType);graphics.Restore(bubble);}
 }
}
