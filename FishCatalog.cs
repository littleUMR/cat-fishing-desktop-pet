using System.Drawing;

partial class Pet {
 static Color FishNameColor(int fish){return new[]{Color.FromArgb(100,91,77),Color.FromArgb(55,112,53),Color.FromArgb(34,104,163),Color.FromArgb(133,65,168),Color.FromArgb(155,98,10)}[GameBalance.FishQuality[fish]];}
 void RenderFishInfo(int fish,bool inventory,int x){
  if(fish<0){content.Controls.Add(MakeLabel("点击鱼卡\n查看产地和介绍",x,34,142,55,false));return;}bool found=data.Seen[fish];string origin=GameBalance.PondNames[GameBalance.FishPond(fish)];
  var title=MakeLabel(found?names[fish]:"未发现的鱼",x,29,142,22,true);title.Font=new Font("Microsoft YaHei UI",9,FontStyle.Bold);if(found)title.ForeColor=FishNameColor(fish);content.Controls.Add(title);
  content.Controls.Add(MakeLabel("产地："+origin,x,52,142,18,false));
  if(inventory){content.Controls.Add(MakeLabel("×"+data.Inventory[fish]+"  单价 "+prices[fish]+" 金币",x,74,142,18,false));return;}
  var quality=MakeLabel("品质："+GameBalance.QualityNames[GameBalance.FishQuality[fish]],x,77,142,18,false);quality.ForeColor=QualityColor(GameBalance.FishQuality[fish]);content.Controls.Add(quality);
  string description=found?GameBalance.FishDescriptions[fish]:"留意这里的鱼影，捕获后就能解锁它的样子和故事。";
  var text=MakeLabel(description,x,104,142,100,false);text.TextAlign=ContentAlignment.TopLeft;text.Font=new Font("Microsoft YaHei UI",8.5f);content.Controls.Add(text);
 }
}

