using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class Pet {
 Image fishShadowArt;
 Bitmap[,,] shadowFrames,nightShadowFrames;
 const int ShadowPhases=16;
 void MoveFish(Fish fish){
  fish.Phase=(fish.Phase+0.17f+fish.V*0.12f)%(float)(Math.PI*2);
  if(--fish.TurnIn<=0){fish.TargetHeading=fish.Heading+(float)(random.NextDouble()-0.5)*1.7f;fish.TargetSpeed=0.28f+(float)random.NextDouble()*0.44f;fish.TurnIn=random.Next(55,125);}
  float aheadX=fish.X+(float)Math.Cos(fish.Heading)*29,aheadY=fish.Y+(float)Math.Sin(fish.Heading)*21;
  if(!FishInsideWater(aheadX,aheadY,2))fish.TargetHeading=(float)Math.Atan2(pond.Height/2f-fish.Y,pond.Width/2f-fish.X);
  float delta=WrapAngle(fish.TargetHeading-fish.Heading);fish.Heading=WrapAngle(fish.Heading+Math.Max(-0.045f,Math.Min(0.045f,delta)));
  fish.V+=(fish.TargetSpeed-fish.V)*0.035f;
  float nx=fish.X+(float)Math.Cos(fish.Heading)*fish.V,ny=fish.Y+(float)Math.Sin(fish.Heading)*fish.V*.62f;if(FishInsideWater(nx,ny,1)){fish.X=nx;fish.Y=ny;}
 }
 static float WrapAngle(float angle){while(angle>Math.PI)angle-=(float)(Math.PI*2);while(angle<-Math.PI)angle+=(float)(Math.PI*2);return angle;}
 void DrawFishShadow(Graphics graphics,Fish fish){
  if(fishShadowArt==null)return;
  bool moon=data.Pond==1;PrepareShadowFrames(moon);var frames=moon?nightShadowFrames:shadowFrames;
  int phase=(int)(fish.Phase/(Math.PI*2)*ShadowPhases)%ShadowPhases,depth=Math.Max(0,Math.Min(2,(int)(fish.Depth*3)));
  float scale=fish.Size*(0.96f-fish.Depth*0.12f);
  var state=graphics.Save();graphics.TranslateTransform(pond.X+fish.X,pond.Y+fish.Y);graphics.RotateTransform(fish.Heading*180/(float)Math.PI);
  graphics.InterpolationMode=InterpolationMode.Bilinear;
  graphics.DrawImage(frames[fish.Shape,phase,depth],new RectangleF(-24*scale,-16*scale,48*scale,32*scale));
  graphics.Restore(state);
 }
 void PrepareShadowFrames(bool moon){
  if(moon?nightShadowFrames!=null:shadowFrames!=null)return;var frames=new Bitmap[6,ShadowPhases,3];if(moon)nightShadowFrames=frames;else shadowFrames=frames;
  for(int shape=0;shape<6;shape++)using(var small=new Bitmap(48,26,PixelFormat.Format32bppPArgb)){
   var bounds=SpriteBounds(fishShadowArt,shape,3,2);
   using(var graphics=Graphics.FromImage(small)){graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;DrawFitted(graphics,fishShadowArt,bounds,new Rectangle(2,2,44,22));}
   for(int phase=0;phase<ShadowPhases;phase++)for(int depth=0;depth<3;depth++){
    var bitmap=new Bitmap(48,32,PixelFormat.Format32bppPArgb);frames[shape,phase,depth]=bitmap;
    using(var graphics=Graphics.FromImage(bitmap)){
     graphics.TranslateTransform(24,16);graphics.InterpolationMode=InterpolationMode.Bilinear;
     float opacity=(moon ? .86f : .48f)-depth*(moon ? .06f : .10f),w=26+shape%3*2,h=Math.Min(13,w*bounds.Height/bounds.Width),angle=phase*(float)(Math.PI*2)/ShadowPhases;
     DrawShadowMesh(graphics,small,new Rectangle(0,0,48,26),w*1.13f,h*1.22f,angle,opacity*.16f,moon);
     DrawShadowMesh(graphics,small,new Rectangle(0,0,48,26),w,h,angle,opacity,moon);
    }
   }
  }
 }
 void DrawShadowMesh(Graphics graphics,Image sourceImage,Rectangle source,float width,float height,float phase,float opacity,bool moon){
  const int segments=9;
  using(var attributes=new ImageAttributes()){
   var tint=new ColorMatrix(new float[][]{new float[]{0,0,0,0,0},new float[]{0,0,0,0,0},new float[]{0,0,0,0,0},new float[]{0,0,0,opacity,0},new float[]{moon ? .37f : .055f,moon ? .65f : .19f,moon ? .82f : .23f,0,1}});attributes.SetColorMatrix(tint);
   for(int i=0;i<segments;i++){
    float t0=i/(float)segments,t1=(i+1)/(float)segments;
    float bend0=(float)Math.Sin(phase-(1-t0)*2.8f)*(1-t0)*(1-t0)*2.3f,bend1=(float)Math.Sin(phase-(1-t1)*2.8f)*(1-t1)*(1-t1)*2.3f;
    float x0=(t0-0.5f)*width,x1=(t1-0.5f)*width;
    var destination=new[]{new PointF(x0,-height/2+bend0),new PointF(x1,-height/2+bend1),new PointF(x0,height/2+bend0)};
    var strip=new RectangleF(source.X+t0*source.Width,source.Y,(t1-t0)*source.Width,source.Height);
    graphics.DrawImage(sourceImage,destination,strip,GraphicsUnit.Pixel,attributes);
   }
  }
 }
}


