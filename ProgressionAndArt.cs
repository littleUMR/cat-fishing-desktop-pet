using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

partial class Pet {
 Image frogHatLayer,frogCoatLayer;
 readonly Dictionary<string,Rectangle> artBounds=new Dictionary<string,Rectangle>();
 Image LoadAsset(string name){string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name);return File.Exists(file)?Image.FromFile(file):null;}
 void NormalizeSave(){
  if(Array.IndexOf(PetScaleOptions,data.PetScalePercent)<0)data.PetScalePercent=100;
  if(data.OwnedClothes==null)data.OwnedClothes=new bool[0];Array.Resize(ref data.OwnedClothes,GameBalance.ClothesNames.Length);data.OwnedClothes[0]=true;data.Clothes=Math.Max(0,Math.Min(data.OwnedClothes.Length-1,data.Clothes));if(!data.OwnedClothes[data.Clothes])data.Clothes=0;
  if(data.Inventory==null)data.Inventory=new int[0];if(data.Seen==null)data.Seen=new bool[0];if(data.Skins==null)data.Skins=new bool[0];
  if(data.BodySkins==null)data.BodySkins=new bool[0];Array.Resize(ref data.BodySkins,GameBalance.BodyNames.Length);data.BodySkins[0]=true;data.Body=Math.Max(0,Math.Min(data.BodySkins.Length-1,data.Body));if(!data.BodySkins[data.Body])data.Body=0;
  Array.Resize(ref data.Inventory,GameBalance.FishNames.Length);Array.Resize(ref data.Seen,GameBalance.FishNames.Length);Array.Resize(ref data.Skins,GameBalance.SkinNames.Length);data.Skins[0]=true;
  if(data.UnlockedPonds==null){data.UnlockedPonds=new bool[5];int[] old={0,30,100};for(int i=0;i<old.Length;i++)data.UnlockedPonds[i]=data.Experience>=old[i];if(data.Pond>=0&&data.Pond<3)data.UnlockedPonds[data.Pond]=true;}
  Array.Resize(ref data.UnlockedPonds,GameBalance.PondNames.Length);data.UnlockedPonds[0]=true;
  if(data.PondCatches==null)data.PondCatches=new int[0];Array.Resize(ref data.PondCatches,GameBalance.PondNames.Length);
  if(data.ClaimedGoals==null)data.ClaimedGoals=new bool[0];Array.Resize(ref data.ClaimedGoals,GameBalance.Milestones.Length);
  if(data.GoalCosmetics==null)data.GoalCosmetics=new bool[0];Array.Resize(ref data.GoalCosmetics,GameBalance.Milestones.Length);for(int i=0;i<data.ClaimedGoals.Length;i++)if(data.ClaimedGoals[i]&&!data.GoalCosmetics[i])GrantGoalCosmetic(i,false);
  data.Pond=Math.Max(0,Math.Min(GameBalance.PondNames.Length-1,data.Pond));if(!data.UnlockedPonds[data.Pond])data.Pond=0;data.Skin=Math.Max(0,Math.Min(data.Skins.Length-1,data.Skin));data.EconomyVersion=1;UnlockEarnedPonds();
 }
 void UnlockEarnedPonds(){for(int i=0;i<requirements.Length;i++)if(data.Experience>=requirements[i])data.UnlockedPonds[i]=true;}
 string NextGoal(){for(int i=1;i<requirements.Length;i++)if(!data.UnlockedPonds[i])return "下个鱼塘："+GameBalance.PondNames[i]+"  "+data.Experience+" / "+requirements[i];for(int i=0;i<GameBalance.Milestones.Length;i++)if(!data.ClaimedGoals[i])return "成长目标："+GameBalance.MilestoneNames[i]+"  "+data.Experience+" / "+GameBalance.Milestones[i];return "继续收集珍稀鱼与时装";}
 Rectangle SpriteBounds(Image image,int index,int columns,int rows){
  int sw=image.Width/columns,sh=image.Height/rows;var cell=new Rectangle(index%columns*sw,index/columns*sh,sw,sh);string key=RuntimeHelpers.GetHashCode(image)+":"+index+":"+columns+":"+rows;Rectangle bounds;if(artBounds.TryGetValue(key,out bounds))return bounds;
  var bitmap=image as Bitmap;int left=cell.Right,top=cell.Bottom,right=cell.Left,bottom=cell.Top;
  if(bitmap!=null){var pixels=bitmap.LockBits(cell,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);try{var row=new byte[sw*4];for(int y=0;y<sh;y+=3){Marshal.Copy(IntPtr.Add(pixels.Scan0,y*pixels.Stride),row,0,row.Length);for(int x=0;x<sw;x+=3)if(row[x*4+3]>180){left=Math.Min(left,cell.X+x);top=Math.Min(top,cell.Y+y);right=Math.Max(right,cell.X+x);bottom=Math.Max(bottom,cell.Y+y);}}}finally{bitmap.UnlockBits(pixels);}}
  bounds=right>left&&bottom>top?Rectangle.Intersect(cell,Rectangle.FromLTRB(left-3,top-3,right+4,bottom+4)):cell;artBounds[key]=bounds;return bounds;
 }
 void DrawFishArt(Graphics graphics,int fish,Rectangle destination){
  var state=graphics.Save();try{graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;graphics.PixelOffsetMode=PixelOffsetMode.HighQuality;
  if(fish>=15){int pond=(fish-15)/7,index=(fish-15)%7;Image sheet=extraFishArt==null?null:extraFishArt[pond];if(sheet!=null)DrawFitted(graphics,sheet,SpriteBounds(sheet,index,4,2),destination);return;}
  Image source=fish<9?fishArt:lateFishArt;if(source==null)return;var bounds=SpriteBounds(source,fish<9?fish:fish-9,3,fish<9?3:2);DrawFitted(graphics,source,bounds,destination);
  }finally{graphics.Restore(state);}
 }
 static void DrawFitted(Graphics graphics,Image image,Rectangle source,Rectangle destination){
  float scale=Math.Min(destination.Width/(float)source.Width,destination.Height/(float)source.Height);int width=(int)(source.Width*scale),height=(int)(source.Height*scale);var target=new Rectangle(destination.X+(destination.Width-width)/2,destination.Y+(destination.Height-height)/2,width,height);graphics.DrawImage(image,target,source,GraphicsUnit.Pixel);
 }
 void DrawPondArt(Graphics graphics,int index,Rectangle destination){
  if(index>0&&pondArt!=null){int sw=pondArt.Width/2,sh=pondArt.Height/2;graphics.DrawImage(pondArt,destination,new Rectangle(((index-1)%2)*sw,((index-1)/2)*sh,sw,sh),GraphicsUnit.Pixel);}
  else if(scene!=null)graphics.DrawImage(scene,destination);
  else using(var brush=new SolidBrush(Color.FromArgb(121,195,195)))graphics.FillEllipse(brush,destination);
 }
 void DrawBodyArt(Graphics graphics,int body,Rectangle destination){
  if(body<=0||bodyArt==null){if(roomCat!=null)graphics.DrawImage(roomCat,destination);return;}
  var source=SpriteBounds(bodyArt,body-1,3,2);Rectangle target=destination;
  if(roomCat!=null){var original=SpriteBounds(roomCat,0,1,1);target=new Rectangle(destination.X+original.X*destination.Width/roomCat.Width,destination.Y+original.Y*destination.Height/roomCat.Height,original.Width*destination.Width/roomCat.Width,original.Height*destination.Height/roomCat.Height);}
  DrawFitted(graphics,bodyArt,source,target);
 }
 void DrawHat(Graphics graphics,int x,int y,int width,int height,int skin){
  if(skin==3){if(frogHatLayer==null)frogHatLayer=LoadAsset(Path.Combine("青蛙帽-完整画布.png"));if(frogHatLayer!=null){graphics.DrawImage(frogHatLayer,new RectangleF(x,y-height*.045f,width,height));return;}}
  if(skin<=0||hatArt==null)return;var source=SpriteBounds(hatArt,skin-1,3,2);
  float[] widths={0,.49f,.60f,.46f,.47f,.45f,.48f},crowns={0,.82f,1.15f,1f,.72f,.80f,.76f},curves={0,.025f,.015f,.02f,.02f,.04f,.025f},depths={0,.16f,.12f,.06f,.18f,.10f,.17f};
  float hatWidth=width*widths[skin],hatHeight=hatWidth*source.Height/source.Width*crowns[skin],anchorX=x+width*.395f,brim=y+height*.365f;
  int rasterWidth=(int)Math.Ceiling(hatWidth),rasterHeight=(int)Math.Ceiling(hatHeight+height*.15f);
  using(var fitted=new Bitmap(rasterWidth,rasterHeight,PixelFormat.Format32bppPArgb)){
   var original=(Bitmap)hatArt;
   for(int column=0;column<rasterWidth;column++){
    float projected=(column+.5f)/rasterWidth,depth=depths[skin];
    float position=((1+depth)-(float)Math.Sqrt((1+depth)*(1+depth)-4*depth*projected))/(2*depth);
    float baseline=hatHeight+height*(.08f*(position-.5f)+curves[skin]*4*(position-.5f)*(position-.5f));
    float localHeight=hatHeight*(1-depth*position);
    for(int row=0;row<rasterHeight;row++){
     float vertical=(row+.5f-baseline+localHeight)/localHeight;
     if(vertical>=0&&vertical<1)fitted.SetPixel(column,row,original.GetPixel(Math.Min(source.Right-1,source.X+(int)(position*source.Width)),Math.Min(source.Bottom-1,source.Y+(int)(vertical*source.Height))));
    }
   }
   graphics.DrawImageUnscaled(fitted,(int)(anchorX-hatWidth/2),(int)(brim-hatHeight));
  }
 }
 void DrawClothes(Graphics graphics,int x,int y,int width,int height,int clothes){
  if(clothes==4){if(frogCoatLayer==null)frogCoatLayer=LoadAsset(Path.Combine("青蛙雨衣-正式图层.png"));if(frogCoatLayer!=null){using(var collar=new SolidBrush(Color.FromArgb(196,225,137)))graphics.FillEllipse(collar,x+width*.625f,y+height*.445f,width*.105f,height*.16f);graphics.DrawImage(frogCoatLayer,new RectangleF(x,y-height*.085f,width,height));return;}}
  if(clothes<=0||clothesArt==null)return;var source=SpriteBounds(clothesArt,clothes-1,3,2);
  // Calibrate collar, back and hem for each garment's silhouette.
  float[] left={0,.46f,.47f,.46f,.50f,.46f,.465f},top={0,.35f,.37f,.35f,.33f,.33f,.35f},right={0,.88f,.875f,.875f,.845f,.885f,.88f},bottom={0,.825f,.825f,.825f,.755f,.835f,.825f},slope={0,.015f,.02f,.015f,.08f,.005f,.015f};
  graphics.DrawImage(clothesArt,new[]{new PointF(x+width*left[clothes],y+height*top[clothes]),new PointF(x+width*right[clothes],y+height*(top[clothes]+slope[clothes])),new PointF(x+width*left[clothes],y+height*bottom[clothes])},source,GraphicsUnit.Pixel);
 }
}



