using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

class OutfitDrop {
 public bool Body,Clothes,Duplicate;public int Index,Quality,Refund;
 public string Name { get {return Clothes?GameBalance.ClothesNames[Index]:Body?GameBalance.BodyNames[Index]:GameBalance.SkinNames[Index];} }
}
partial class Pet {
 string wardrobeMode="猫咪皮肤";int bodyPage=0,clothesPage=0;readonly List<OutfitDrop> recentDrops=new List<OutfitDrop>();
 static Color QualityColor(int quality){return new[]{Color.FromArgb(137,130,116),Color.FromArgb(104,160,74),Color.FromArgb(70,142,198),Color.FromArgb(155,102,195),Color.FromArgb(211,151,45)}[quality];}
 void RenderWardrobeTabs(){
  string[] tabs={"猫咪皮肤","时装帽子","衣服","金币抽奖"};for(int i=0;i<tabs.Length;i++){string tab=tabs[i];var button=MakeButton(tab,106,26,wardrobeMode==tab);button.Location=new Point(9+i*113,29);button.Click+=(s,e)=>{if(wardrobeMode==tab)return;wardrobeMode=tab;RenderPage();};content.Controls.Add(button);}
 }
 void RenderWardrobe(){RenderWardrobeTabs();if(wardrobeMode=="金币抽奖")RenderLottery();else RenderOutfitCollection(wardrobeMode=="猫咪皮肤"?0:wardrobeMode=="衣服"?2:1);}
 void RenderOutfitCollection(int category){bool body=category==0,clothes=category==2;
  int page=clothes?clothesPage:body?bodyPage:skinPage;string[] labels=clothes?GameBalance.ClothesNames:body?GameBalance.BodyNames:GameBalance.SkinNames;int[] qualities=clothes?GameBalance.ClothesQuality:body?GameBalance.BodyQuality:GameBalance.SkinQuality;bool[] owned=clothes?data.OwnedClothes:body?data.BodySkins:data.Skins;int equipped=clothes?data.Clothes:body?data.Body:data.Skin;
  for(int i=page*3;i<Math.Min(labels.Length,(page+1)*3);i++){
   int item=i;var tile=new PondCard{Left=9+(i%3)*151,Top=60,Width=142,Height=135};
   tile.Paint+=(s,e)=>{DrawCat(e.Graphics,19,13,104,55,category==1?item:data.Skin,0,body?item:data.Body,clothes?item:data.Clothes);using(var pen=new Pen(QualityColor(qualities[item]),2))e.Graphics.DrawLine(pen,12,72,129,72);};
   var name=MakeLabel(labels[i],11,77,128,20,true);name.Font=new Font("Microsoft YaHei UI",9,FontStyle.Bold);tile.Controls.Add(name);var quality=MakeLabel(GameBalance.QualityNames[qualities[i]],11,106,46,18,false);quality.ForeColor=QualityColor(qualities[i]);tile.Controls.Add(quality);
   var equip=MakeButton(equipped==i?"使用中":owned[i]?"更换":"抽奖获得",72,24,owned[i]);equip.Location=new Point(59,104);equip.Enabled=owned[i]&&equipped!=i;
   equip.Click+=(s,e)=>{if(!owned[item])return;if(clothes){data.Clothes=item;if(room!=null&&room.Connected)room.Send("CLOTHES\t"+item);}else if(body){data.Body=item;if(room!=null&&room.Connected)room.Send("BODY\t"+item);}else{data.Skin=item;if(room!=null&&room.Connected)room.Send("SKIN\t"+item);}Save();RenderPage();};tile.Controls.Add(equip);content.Controls.Add(tile);
  }
  AddPager(page,(labels.Length+2)/3,9,201,p=>{if(clothes)clothesPage=p;else if(body)bodyPage=p;else skinPage=p;RenderPage();});
 }
 void RenderLottery(){
  var single=MakeButton("抽一次 · "+GameBalance.DrawCost+" 金币",210,29,true);single.Location=new Point(9,63);single.Enabled=!lotteryAnimating&&data.Coins>=GameBalance.DrawCost;single.Click+=(s,e)=>PerformDraws(1);content.Controls.Add(single);
  var ten=MakeButton("十连抽 · "+GameBalance.DrawCost*10+" 金币",210,29,true);ten.Location=new Point(240,63);ten.Enabled=!lotteryAnimating&&data.Coins>=GameBalance.DrawCost*10;ten.Click+=(s,e)=>PerformDraws(10);content.Controls.Add(ten);
  if(lotteryAnimating){lotteryCanvas=new LotteryReveal(DrawLotteryReveal){Left=7,Top=60,Width=442,Height=124};content.Controls.Add(lotteryCanvas);lotteryCanvas.BringToFront();}
  else{
   if(recentDrops.Count==0){content.Controls.Add(MakeLabel("捕鱼卖鱼，收集猫咪、帽子和衣服",20,112,426,26,true));}
   for(int i=0;i<recentDrops.Count;i++){var drop=recentDrops[i];var tile=new PondCard{Left=9+(i%5)*89,Top=99+(i/5)*42,Width=84,Height=40};tile.Paint+=(s,e)=>DrawLootIcon(e.Graphics,drop,new Rectangle(3,20,20,17));var name=MakeLabel(drop.Name,4,2,76,17,false);name.Font=new Font("Microsoft YaHei UI",7.3f,FontStyle.Bold);name.ForeColor=QualityColor(drop.Quality);tile.Controls.Add(name);var detail=MakeLabel(drop.Duplicate?"返"+drop.Refund+"币":GameBalance.QualityNames[drop.Quality]+"·新",25,21,55,16,false);detail.Font=new Font("Microsoft YaHei UI",7);tile.Controls.Add(detail);content.Controls.Add(tile);}
  }
  content.Controls.Add(MakeLabel("稀有保底 "+data.PityRare+" / 20    传说保底 "+data.PityLegend+" / 80    累计 "+data.TotalDraws+" 抽",10,184,436,18,false));
  var rules=MakeButton("概率与规则",90,21,false);rules.Location=new Point(10,205);rules.Click+=(s,e)=>ShowLotteryRules();content.Controls.Add(rules);var summary=MakeLabel("20 / 80 抽保底 · 重复返还金币",110,207,334,20,false);summary.Font=new Font("Microsoft YaHei UI",8);content.Controls.Add(summary);
 } void PerformDraws(int count){
  if(lotteryAnimating||(count!=1&&count!=10)||data.Coins<GameBalance.DrawCost*count)return;
  data.Coins-=GameBalance.DrawCost*count;recentDrops.Clear();
  for(int n=0;n<count;n++){
   int quality=GameBalance.RollQuality(random.NextDouble());if(data.PityLegend>=79)quality=4;else if(data.PityRare>=19&&quality<2){double roll=random.NextDouble()*17;quality=roll<12?2:roll<16?3:4;}
   var pool=new List<OutfitDrop>();for(int i=1;i<GameBalance.SkinNames.Length;i++)if(GameBalance.SkinQuality[i]==quality)pool.Add(new OutfitDrop{Index=i,Quality=quality});for(int i=1;i<GameBalance.BodyNames.Length;i++)if(GameBalance.BodyQuality[i]==quality)pool.Add(new OutfitDrop{Body=true,Index=i,Quality=quality});for(int i=1;i<GameBalance.ClothesNames.Length;i++)if(GameBalance.ClothesQuality[i]==quality)pool.Add(new OutfitDrop{Clothes=true,Index=i,Quality=quality});
   var drop=pool[random.Next(pool.Count)];bool[] owned=drop.Clothes?data.OwnedClothes:drop.Body?data.BodySkins:data.Skins;drop.Duplicate=owned[drop.Index];if(drop.Duplicate){drop.Refund=100+quality*25;data.Coins+=drop.Refund;}else owned[drop.Index]=true;
   data.TotalDraws++;data.PityRare=quality>=2?0:data.PityRare+1;data.PityLegend=quality==4?0:data.PityLegend+1;recentDrops.Add(drop);
  }
  Save();StartLotteryAnimation();
 }
}





