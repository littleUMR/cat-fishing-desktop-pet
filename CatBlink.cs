using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

sealed class CatVisual : IDisposable {
 public Bitmap Open,Half,Closed;public int Padding;
 public void Dispose(){Open.Dispose();Half.Dispose();Closed.Dispose();}
}
partial class Pet {
 CatVisual MakeCatVisual(int width,int height,int skin,int body,int clothes){
  int padding=Math.Max(8,skin==2?(int)Math.Ceiling(height*.42f):height/5),w=width*2,h=height*2,pad=padding*2;
  using(var large=new Bitmap(w,(height+padding)*2,PixelFormat.Format32bppPArgb)){
   using(var g=Graphics.FromImage(large)){
    g.InterpolationMode=InterpolationMode.HighQualityBicubic;var bodyState=g.Save();
    if(skin==3){using(var coveredEar=new GraphicsPath()){coveredEar.AddPolygon(new[]{new PointF(w*.17f,pad+h*.08f),new PointF(w*.34f,pad+h*.08f),new PointF(w*.31f,pad+h*.30f),new PointF(w*.17f,pad+h*.30f)});g.SetClip(coveredEar,CombineMode.Exclude);}}
    DrawBodyArt(g,body,new Rectangle(0,pad,w,h));
    if(clothes>0)DrawClothes(g,0,pad,w,h,clothes);
    if(clothes>0){var saved=g.Save();using(var head=new GraphicsPath()){head.AddLine(0,pad,w*.43f,pad);head.AddLine(w*.43f,pad,w*.43f,pad+h*.16f);head.AddBezier(w*.43f,pad+h*.16f,w*.61f,pad+h*.12f,w*.70f,pad+h*.35f,w*.66f,pad+h*.54f);head.AddBezier(w*.66f,pad+h*.54f,w*.64f,pad+h*.66f,w*.56f,pad+h*.73f,w*.48f,pad+h*.75f);head.AddLine(w*.48f,pad+h*.75f,0,pad+h*.79f);head.CloseFigure();g.SetClip(head,CombineMode.Intersect);DrawBodyArt(g,body,new Rectangle(0,pad,w,h));}g.Restore(saved);}
    if(clothes>0){var saved=g.Save();using(var paw=new GraphicsPath()){paw.AddPolygon(new[]{new PointF(w*.50f,pad+h*.80f),new PointF(w*.62f,pad+h*.75f),new PointF(w*.66f,pad+h*.77f),new PointF(w*.63f,pad+h*.84f),new PointF(w*.53f,pad+h*.86f)});g.SetClip(paw,CombineMode.Intersect);DrawBodyArt(g,body,new Rectangle(0,pad,w,h));}g.Restore(saved);}
    g.Restore(bodyState);DrawHat(g,0,pad,w,h,skin);
   }
   Rectangle left=FindCatEye(large,new Rectangle((int)(w*.16f),pad+(int)(h*.47f),(int)(w*.16f),(int)(h*.22f)),new PointF(w*.23f,pad+h*.57f),w,h);
   Rectangle right=FindCatEye(large,new Rectangle((int)(w*.31f),pad+(int)(h*.50f),(int)(w*.17f),(int)(h*.23f)),new PointF(w*.39f,pad+h*.61f),w,h);
   using(var half=new Bitmap(large))using(var closed=new Bitmap(large)){
    PaintCatEyelid(half,large,left,false);PaintCatEyelid(half,large,right,false);PaintCatEyelid(closed,large,left,true);PaintCatEyelid(closed,large,right,true);
    return new CatVisual{Open=SmallCatFrame(large,width,height+padding),Half=SmallCatFrame(half,width,height+padding),Closed=SmallCatFrame(closed,width,height+padding),Padding=padding};
   }
  }
 }
 static Bitmap SmallCatFrame(Bitmap source,int width,int height){var image=new Bitmap(width,height,PixelFormat.Format32bppPArgb);using(var g=Graphics.FromImage(image)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(source,0,0,width,height);}return image;}
 static Rectangle FindCatEye(Bitmap source,Rectangle search,PointF expected,int width,int height){
  search=Rectangle.Intersect(search,new Rectangle(0,0,source.Width,source.Height));var data=source.LockBits(search,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var pixels=new byte[search.Width*search.Height*4];
  try{for(int y=0;y<search.Height;y++)Marshal.Copy(IntPtr.Add(data.Scan0,y*data.Stride),pixels,y*search.Width*4,search.Width*4);}finally{source.UnlockBits(data);}
  var visited=new bool[search.Width*search.Height];Rectangle best=Rectangle.Empty;double bestScore=double.MaxValue;
  for(int i=0;i<visited.Length;i++){
   if(visited[i])continue;int pixel=i*4;if(pixels[pixel+3]<180||pixels[pixel+2]>130||pixels[pixel+1]>105||pixels[pixel]>105)continue;
   var queue=new Queue<int>();queue.Enqueue(i);visited[i]=true;int minX=search.Width,minY=search.Height,maxX=0,maxY=0,count=0;
   while(queue.Count>0){int point=queue.Dequeue(),x=point%search.Width,y=point/search.Width;count++;minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);for(int yy=Math.Max(0,y-1);yy<=Math.Min(search.Height-1,y+1);yy++)for(int xx=Math.Max(0,x-1);xx<=Math.Min(search.Width-1,x+1);xx++){int next=yy*search.Width+xx,k=next*4;if(!visited[next]&&pixels[k+3]>=180&&pixels[k+2]<=130&&pixels[k+1]<=105&&pixels[k]<=105){visited[next]=true;queue.Enqueue(next);}}}
   var rect=new Rectangle(search.X+minX,search.Y+minY,maxX-minX+1,maxY-minY+1);float ratio=rect.Width/(float)rect.Height;
   if(count<3||rect.Width>width*.12f||rect.Height>height*.16f||ratio<.3f||ratio>1.8f)continue;
   double dx=rect.X+rect.Width/2f-expected.X,dy=rect.Y+rect.Height/2f-expected.Y,score=dx*dx+dy*dy*1.2;if(score<bestScore){bestScore=score;best=rect;}
  }
  if(best.IsEmpty)best=new Rectangle((int)(expected.X-width*.025f),(int)(expected.Y-height*.045f),Math.Max(3,(int)(width*.05f)),Math.Max(4,(int)(height*.09f)));
  best.Inflate(2,2);return Rectangle.Intersect(best,new Rectangle(0,0,source.Width,source.Height));
 }
 static void PaintCatEyelid(Bitmap target,Bitmap original,Rectangle eye,bool closed){
  int r=0,g=0,b=0,count=0;for(int y=Math.Max(0,eye.Top-3);y<Math.Min(original.Height,eye.Bottom+3);y++)for(int x=Math.Max(0,eye.Left-3);x<Math.Min(original.Width,eye.Right+3);x++)if(!eye.Contains(x,y)){Color color=original.GetPixel(x,y);if(color.A>180&&color.R>160&&Math.Abs(color.R-color.G)<45&&Math.Abs(color.G-color.B)<45){r+=color.R;g+=color.G;b+=color.B;count++;}}
  Color face=count>0?Color.FromArgb(r/count,g/count,b/count):Color.FromArgb(255,250,248);
  using(var graphics=Graphics.FromImage(target))using(var fill=new SolidBrush(face))using(var lid=new Pen(Color.FromArgb(76,40,26),Math.Max(1.5f,eye.Width*.11f))){graphics.SmoothingMode=SmoothingMode.AntiAlias;graphics.FillEllipse(fill,eye);float left=eye.Left+2,right=eye.Right-2,cy=eye.Top+eye.Height*.55f;
   if(closed)graphics.DrawBezier(lid,left,cy,left+eye.Width*.25f,cy+2,right-eye.Width*.25f,cy+2,right,cy);else using(var pupil=new SolidBrush(lid.Color))graphics.FillEllipse(pupil,left,cy-1,Math.Max(2,right-left),2.8f);
  }
 }
}
