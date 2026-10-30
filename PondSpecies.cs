using System.Drawing;
using System.Windows.Forms;

partial class Pet {
 int pondInfoIndex=-1;
 void ShowPondFish(int index){pondInfoIndex=index;RenderPage();}
 void RenderPondSpecies(){
  int pond=pondInfoIndex;var fish=GameBalance.PondFish(pond);int found=0;foreach(int id in fish)if(data.Seen[id])found++;
  var back=MakeButton("‹ 返回",62,24,false);back.Location=new Point(9,29);back.Click+=(s,e)=>{pondInfoIndex=-1;RenderPage();};content.Controls.Add(back);
  var title=MakeLabel(GameBalance.PondNames[pond]+" · 已发现 "+found+" / "+fish.Count,82,31,361,23,true);title.Font=new Font("Microsoft YaHei UI",10,FontStyle.Bold);content.Controls.Add(title);
  for(int i=0;i<fish.Count;i++){
   int id=fish[i];var tile=new PondCard{Left=9+i%5*88,Top=61+i/5*72,Width=84,Height=65,Cursor=Cursors.Hand};
   tile.Paint+=(s,e)=>{if(data.Seen[id])DrawFishArt(e.Graphics,id,new Rectangle(7,2,69,31));else using(var font=new Font("Microsoft YaHei UI",18,FontStyle.Bold))e.Graphics.DrawString("？",font,Brushes.SaddleBrown,24,0);using(var nameFont=new Font("Microsoft YaHei UI",7.3f))e.Graphics.DrawString(data.Seen[id]?names[id]:"未发现",nameFont,Brushes.SaddleBrown,5,34);using(var font=new Font("Microsoft YaHei UI",6.8f))using(var brush=new SolidBrush(QualityColor(GameBalance.FishQuality[id])))e.Graphics.DrawString(GameBalance.QualityNames[GameBalance.FishQuality[id]],font,brush,5,50);};
   tile.Click+=(s,e)=>{pageName="鱼类图鉴";fishPondIndex=GameBalance.FishPond(id);fishPage=GameBalance.PondFish(fishPondIndex).IndexOf(id)/6;selectedFish=id;RenderPage();};content.Controls.Add(tile);
  }
  var chance=MakeLabel("出现概率：普通55% · 优良28% · 稀有12% · 史诗4% · 传说1%",9,206,439,20,false);chance.Font=new Font("Microsoft YaHei UI",7.2f);content.Controls.Add(chance);
 }
}
