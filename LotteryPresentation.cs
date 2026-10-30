using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

class LotteryReveal : Control {
 readonly Action<Graphics,Size,double> draw;
 public double Elapsed;
 public LotteryReveal(Action<Graphics,Size,double> paint){draw=paint;SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);BackColor=Color.FromArgb(255,248,230);}
 protected override void OnPaint(PaintEventArgs e){e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;draw(e.Graphics,ClientSize,Elapsed);}
}

partial class Pet {
 bool lotteryAnimating;Timer lotteryTimer;readonly Stopwatch lotteryClock=new Stopwatch();LotteryReveal lotteryCanvas;
 Bitmap[] lotteryBoxes;readonly Dictionary<string,Bitmap> lotteryIcons=new Dictionary<string,Bitmap>();
 void StartLotteryAnimation(){
  StopLotteryAnimation();lotteryAnimating=true;lotteryClock.Restart();RenderPage();lotteryTimer=new Timer{Interval=33};
  lotteryTimer.Tick+=(s,e)=>{if(lotteryCanvas==null||lotteryCanvas.IsDisposed||menu==null||menu.IsDisposed){StopLotteryAnimation();return;}double elapsed=lotteryClock.Elapsed.TotalSeconds;if(elapsed>=1.4+Math.Max(0,recentDrops.Count-1)*0.13){StopLotteryAnimation();RenderPage();return;}lotteryCanvas.Elapsed=elapsed;lotteryCanvas.Invalidate();};lotteryTimer.Start();
 }
 void StopLotteryAnimation(){if(lotteryTimer!=null){lotteryTimer.Stop();lotteryTimer.Dispose();lotteryTimer=null;}lotteryClock.Stop();lotteryAnimating=false;lotteryCanvas=null;}
 void PrepareLotteryBoxes(){
  if(lotteryBoxes!=null)return;lotteryBoxes=new Bitmap[2];using(var source=LoadAsset("抽奖鱼箱.png")){
   Rectangle common=Rectangle.Empty;if(source!=null){var first=SpriteBounds(source,0,2,1);var second=SpriteBounds(source,1,2,1);second.Offset(-source.Width/2,0);common=Rectangle.Union(first,second);}
   for(int i=0;i<2;i++){lotteryBoxes[i]=new Bitmap(112,86,PixelFormat.Format32bppPArgb);using(var g=Graphics.FromImage(lotteryBoxes[i])){g.InterpolationMode=InterpolationMode.HighQualityBicubic;if(source!=null){var cell=common;cell.Offset(i*source.Width/2,0);DrawFitted(g,source,cell,new Rectangle(3,2,106,82));}else{using(var box=new SolidBrush(Color.FromArgb(220,165,93)))g.FillRectangle(box,18,25,76,49);}}}
  }
 }
 void DrawLootIcon(Graphics graphics,OutfitDrop drop,Rectangle destination){
  string key=(drop.Clothes?"clothes:":drop.Body?"body:":"hat:")+drop.Index;Bitmap icon;
  if(!lotteryIcons.TryGetValue(key,out icon)){icon=new Bitmap(80,56,PixelFormat.Format32bppPArgb);using(var g=Graphics.FromImage(icon)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;if(drop.Clothes&&drop.Index==4){if(frogCoatLayer==null)frogCoatLayer=LoadAsset(System.IO.Path.Combine("青蛙雨衣-正式图层.png"));if(frogCoatLayer!=null)DrawFitted(g,frogCoatLayer,SpriteBounds(frogCoatLayer,0,1,1),new Rectangle(3,3,74,50));}else if(!drop.Clothes&&!drop.Body&&drop.Index==3){if(frogHatLayer==null)frogHatLayer=LoadAsset(System.IO.Path.Combine("青蛙帽-完整画布.png"));if(frogHatLayer!=null)DrawFitted(g,frogHatLayer,SpriteBounds(frogHatLayer,0,1,1),new Rectangle(3,3,74,50));}else if(drop.Clothes&&clothesArt!=null)DrawFitted(g,clothesArt,SpriteBounds(clothesArt,drop.Index-1,3,2),new Rectangle(3,3,74,50));else if(drop.Body)DrawBodyArt(g,drop.Index,new Rectangle(0,0,80,56));else if(hatArt!=null)DrawFitted(g,hatArt,SpriteBounds(hatArt,drop.Index-1,3,2),new Rectangle(3,3,74,50));}lotteryIcons.Add(key,icon);}
  DrawFitted(graphics,icon,new Rectangle(0,0,80,56),destination);
 }
 void DrawLotteryReveal(Graphics graphics,Size size,double elapsed){
  if(elapsed<0.85){
   PrepareLotteryBoxes();float opening=(float)Math.Max(0,Math.Min(1,(elapsed-0.55)/0.30));float cx=size.Width/2f,cy=51;
   using(var ellipse=new GraphicsPath()){ellipse.AddEllipse(cx-72,cy-48,144,96);using(var glow=new PathGradientBrush(ellipse)){glow.CenterColor=Color.FromArgb((int)(35+opening*90),255,208,79);glow.SurroundColors=new[]{Color.FromArgb(0,255,208,79)};graphics.FillPath(glow,ellipse);}}
   var state=graphics.Save();graphics.TranslateTransform(cx+(float)Math.Sin(elapsed*48)*(1-opening)*3,cy);graphics.RotateTransform((float)Math.Sin(elapsed*35)*(1-opening)*4);graphics.DrawImageUnscaled(lotteryBoxes[opening>0?1:0],-56,-43);graphics.Restore(state);
   if(opening>0)for(int i=0;i<10;i++){double angle=i*Math.PI*2/10;float distance=16+opening*32;using(var star=new SolidBrush(Color.FromArgb((int)(opening*190),255,204,71)))graphics.FillEllipse(star,cx+(float)Math.Cos(angle)*distance-2,cy+(float)Math.Sin(angle)*distance-2,4,4);}
   using(var font=new Font("Microsoft YaHei UI",8.5f,FontStyle.Bold))TextRenderer.DrawText(graphics,opening>0?"好运出现了！":"鱼箱正在打开…",font,new Rectangle(0,98,size.Width,23),ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);return;
  }
  for(int i=0;i<recentDrops.Count;i++){
   var drop=recentDrops[i];double progress=Math.Max(0,Math.Min(1,(elapsed-0.85-i*0.13)/0.34));Rectangle bounds=recentDrops.Count==1?new Rectangle((size.Width-110)/2,6,110,110):new Rectangle(5+(i%5)*87,7+(i/5)*55,80,48);
   var state=graphics.Save();graphics.TranslateTransform(bounds.X+bounds.Width/2f,bounds.Y+bounds.Height/2f);float flip=(float)(progress<0.5?1-progress*2:(progress-0.5)*2);graphics.ScaleTransform(Math.Max(0.025f,flip),1);
   var rect=new Rectangle(-bounds.Width/2,-bounds.Height/2,bounds.Width,bounds.Height);Color quality=QualityColor(drop.Quality);
   using(var path=UiOutline(rect,12))using(var brush=new SolidBrush(progress<0.5?Color.FromArgb(242,216,171):Color.FromArgb(255,247,223)))using(var pen=new Pen(progress<0.5?Color.FromArgb(182,137,90):quality,2)){graphics.FillPath(brush,path);graphics.DrawPath(pen,path);}
   if(progress<0.5){using(var font=new Font("Microsoft YaHei UI",18,FontStyle.Bold))TextRenderer.DrawText(graphics,"？",font,rect,Color.FromArgb(178,132,83),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);}
   else if(recentDrops.Count==1){DrawLootIcon(graphics,drop,new Rectangle(-43,-44,86,58));using(var font=new Font("Microsoft YaHei UI",10,FontStyle.Bold))TextRenderer.DrawText(graphics,drop.Name,font,new Rectangle(-53,17,106,23),quality,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);using(var font=new Font("Microsoft YaHei UI",7.5f))TextRenderer.DrawText(graphics,drop.Duplicate?"重复返还 "+drop.Refund+" 金币":GameBalance.QualityNames[drop.Quality]+" · 新获得",font,new Rectangle(-53,39,106,15),ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);}
   else{DrawLootIcon(graphics,drop,new Rectangle(rect.X+3,rect.Y+8,29,29));using(var font=new Font("Microsoft YaHei UI",6.8f,FontStyle.Bold))TextRenderer.DrawText(graphics,drop.Name,font,new Rectangle(rect.X+33,rect.Y+6,45,16),quality,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);using(var font=new Font("Microsoft YaHei UI",6.5f))TextRenderer.DrawText(graphics,drop.Duplicate?"返"+drop.Refund+"币":GameBalance.QualityNames[drop.Quality]+"·新",font,new Rectangle(rect.X+33,rect.Y+26,45,15),ink,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);}
   graphics.Restore(state);
  }
 }
 void DisposeLotteryArt(){StopLotteryAnimation();if(lotteryBoxes!=null){foreach(var bitmap in lotteryBoxes)bitmap.Dispose();lotteryBoxes=null;}foreach(var bitmap in lotteryIcons.Values)bitmap.Dispose();lotteryIcons.Clear();}
}

