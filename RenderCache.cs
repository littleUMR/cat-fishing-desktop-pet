using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;

partial class Pet {
 Bitmap backgroundCache;int backgroundPond=-1;bool backgroundKeys;
 Dictionary<string,CatVisual> catSprites;
 Bitmap[] pawSprites;
 void DrawCachedBackground(Graphics graphics){
  DrawAnimatedPond(graphics);
  bool keys=data.ShowKeys!=false;
  if(backgroundCache==null||backgroundPond!=data.Pond||backgroundKeys!=keys){
   if(backgroundCache!=null)backgroundCache.Dispose();backgroundCache=new Bitmap(340,210,PixelFormat.Format32bppPArgb);backgroundPond=data.Pond;backgroundKeys=keys;
   using(var g=Graphics.FromImage(backgroundCache)){
    g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
    if(keys)using(var pen=new Pen(Color.FromArgb(220,244,255,251),.8f))using(var fill=new SolidBrush(Color.FromArgb(155,19,65,75)))using(var font=new Font("Microsoft YaHei UI",7.2f,FontStyle.Bold))using(var brush=new SolidBrush(Color.FromArgb(255,255,255,249)))using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})for(int i=0;i<45;i++){var cell=KeyRectangle(i);var rectangle=new Rectangle((int)cell.X,(int)cell.Y,Math.Max(1,(int)cell.Width-1),Math.Max(1,(int)cell.Height-1));using(var path=UiOutline(rectangle,4)){g.FillPath(fill,path);g.DrawPath(pen,path);}g.DrawString(labels[i],font,brush,cell,format);}
   }
  }
  if(keys)graphics.DrawImageUnscaled(backgroundCache,0,0);
 }
 void DrawCatSprite(Graphics graphics,int x,int y,int width,int height,int skin,int body,int clothes){
  if(catSprites==null)catSprites=new Dictionary<string,CatVisual>();string key=body+":"+skin+":"+clothes+":"+width+":"+height;CatVisual sprite;
  if(!catSprites.TryGetValue(key,out sprite)){if(catSprites.Count>=80){foreach(var old in catSprites.Values)old.Dispose();catSprites.Clear();}sprite=MakeCatVisual(width,height,skin,body,clothes);catSprites.Add(key,sprite);}
  int blink=(frame+body*13)%100;Bitmap image=blink>=2&&blink<=4?sprite.Closed:blink==1||blink==5?sprite.Half:sprite.Open;
  graphics.DrawImageUnscaled(image,x,y-sprite.Padding);
 }
 void DrawPawSprite(Graphics graphics,float x,float y,int animation){
  if(animation<5)return;
  if(pawSprites==null){
   pawSprites=new Bitmap[3];int[] widths={10,13,10},heights={5,7,4};
   for(int i=0;i<3;i++){
    var sprite=new Bitmap(20,16,PixelFormat.Format32bppPArgb);pawSprites[i]=sprite;int top=10-heights[i];
    using(var g=Graphics.FromImage(sprite)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(catPaw,new Rectangle(10-widths[i]/2,top,widths[i],heights[i]),new Rectangle(440,760,441,201),GraphicsUnit.Pixel);}
    // Fade the wrist into the water so the isolated paw never has a cut-off edge.
    var pixels=sprite.LockBits(new Rectangle(0,0,20,16),ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
    try{var row=new byte[80];for(int yy=top;yy<Math.Min(top+3,16);yy++){Marshal.Copy(IntPtr.Add(pixels.Scan0,yy*pixels.Stride),row,0,80);float alpha=(yy-top+1)/3f;for(int xx=0;xx<80;xx++)row[xx]=(byte)(row[xx]*alpha);Marshal.Copy(row,0,IntPtr.Add(pixels.Scan0,yy*pixels.Stride),80);}}finally{sprite.UnlockBits(pixels);}
   }
  }
  int phase=animation>=9?0:animation>=7?1:2;graphics.DrawImageUnscaled(pawSprites[phase],(int)x-10,(int)y-9);
  using(var waterline=new Pen(Color.FromArgb(95,222,249,247),0.8f))graphics.DrawArc(waterline,x-8,y-1,16,4,10,160);
 }
 void DisposeRenderCache(){
  DisposeLotteryArt();
  DisposePondMotion();
  if(backgroundCache!=null){backgroundCache.Dispose();backgroundCache=null;}
  if(catSprites!=null){foreach(var image in catSprites.Values)image.Dispose();catSprites.Clear();}
  if(pawSprites!=null){foreach(var image in pawSprites)image.Dispose();pawSprites=null;}
  if(shadowFrames!=null){foreach(var image in shadowFrames)if(image!=null)image.Dispose();shadowFrames=null;}
  if(nightShadowFrames!=null){foreach(var image in nightShadowFrames)if(image!=null)image.Dispose();nightShadowFrames=null;}
 }
}

