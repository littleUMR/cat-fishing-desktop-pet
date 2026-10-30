using System;using System.Collections.Generic;
static class GameBalance {
 public static readonly string[] FishNames={
  "小鲫鱼","金鱼","锦鲤","小青鱼","月光鱼","蓝尾鱼","小丑鱼","海星鱼","珍珠鱼","碧玉鲤","芙蓉鱼","金莲龙鲤","冰蓝鱼","雪纹银鱼","极光鱼",
  "白云鱼","斑点鳑鲏","草纹鱼","红尾鲤","琉璃金鱼","桃花鱼","翡翠锦鲤",
  "银灯鱼","星斑鱼","夜游鳅","月牙鳊","荧尾鱼","幽蓝蝶鱼","银月龙鱼",
  "沙纹虾虎","蓝雀鲷","珊瑚鲷","海纹神仙鱼","贝光鱼","彩鳍狮子鱼","虹光蝴蝶鱼",
  "荷叶鳑鲏","青莲鳉","胭脂鲫","莲瓣金鱼","玉带鲤","芙蓉蝶尾","碧波龙睛",
  "霜尾鳉","雪点鱼","冰纹鲫","晶鳍鱼","蓝冰鲤","霜华蝶鱼","极夜龙鱼"};
 public static readonly int[] FishPrices={1,3,12,2,6,24,4,12,48,7,21,84,12,36,144,1,2,2,4,4,10,10,2,4,4,8,8,20,20,3,6,6,12,12,30,30,5,10,10,20,20,50,50,8,16,16,32,32,80,80};
 public static readonly int[] FishQuality={0,2,4,0,2,4,0,2,4,0,2,4,0,2,4,0,1,1,2,2,3,3,0,1,1,2,2,3,3,0,1,1,2,2,3,3,0,1,1,2,2,3,3,0,1,1,2,2,3,3};
 public static readonly string[] PondNames={"花园鱼塘","月光鱼塘","海边鱼塘","莲花鱼塘","雪境鱼塘"};
 public static readonly int[] PondRequirements={0,2500,12000,35000,90000};
 public static readonly string[] PondDescriptions={"暖阳、花草与小鲫鱼","萤火、月光与蓝尾鱼","贝壳、珊瑚与珍珠鱼","碧水、粉莲与金莲龙鲤","落雪、冰晶与极光鱼"};
 public static readonly string[] SkinNames={"原始造型","珊瑚帽","紫罗兰帽","青蛙帽","水手帽","花冠","金色船长帽"};
 public static readonly int[] SkinQuality={0,1,3,1,2,3,4};
 public static readonly string[] BodyNames={"初始橘白","奶油橘","银灰猫","燕尾服","三花猫","樱花猫","星河猫"};
 public static readonly int[] BodyQuality={0,0,0,2,1,3,4};
 public static readonly string[] ClothesNames={"不穿衣服","奶油卫衣","小鱼围兜","水手服","青蛙雨衣","星月披风","船长礼服"};
 public static readonly int[] ClothesQuality={0,0,1,2,2,3,4};
 public static readonly string[] FishDescriptions={
  "喜欢躲在花草的倒影里，是小猫最早认识的邻居。","圆滚滚的小金鱼，游过时像一颗偷偷溜走的小太阳。","红白相间的锦鲤，传说会给认真守候的猫咪带来好运。",
  "夜色里的安静住客，常沿着月光照不到的水边巡游。","鳍边像蒙着一层月光，轻轻一摆就融入了夜色。","蓝色尾鳍一闪而过，只有耐心的小猫才容易遇见。",
  "在潮池里穿梭的小家伙，总像是在和猫咪玩捉迷藏。","身上散着星星般的斑点，是浅海送来的小小纪念。","鳞片透着珍珠光泽，是潮池中难得一见的宝贝。",
  "一身碧色与荷叶很相配，常在莲花下慢悠悠地转圈。","柔粉的花纹像落在身上的花瓣，连游姿也格外轻盈。","金粉色的鳞尾像一朵流动的莲花，是莲塘的稀客。",
  "冰蓝色的小鱼仍旧活力十足，在雪影下画出细细的弧线。","银色鳞片上留着雪花般的纹路，安静得像冬日清晨。","尾鳍流动着极光般的色彩，是漫长守候后最惊喜的相遇。",
  "像一小片白云落进鱼塘，喜欢追着水面的亮光跑。","身上的小斑点像撒了一把芝麻，总爱成群躲在草边。","细细的草色条纹让它很会藏身，离开水草时才容易发现。","红尾巴像小旗子，遇见猫爪就灵巧地拐个弯。","透明的鳍边折出柔光，仿佛一颗会游泳的玻璃糖。","桃粉色的小家伙，安静时像一片落在水里的花瓣。","翡翠色鳞光藏在水影深处，偶遇它是花园里的小惊喜。",
  "银色的小灯在夜水里慢慢亮起，陪着月影一起巡游。","深蓝背上的星点若隐若现，转身时像星星眨眼。","喜欢贴着水底溜过，只有尾尖偶尔划出细细的弧线。","弯弯的身形像一片月牙，总在安静的水角打转。","尾端亮着一抹青光，像把小小萤火藏进了水里。","柔长的蓝鳍像夜风中的丝带，是月色里的优雅访客。","银月般的鳞尾轻轻展开，仿佛把一段夜空带到了猫爪边。",
  "沙色斑纹很会伪装，常停在潮池边缘观察来客。","一身清亮的蓝色，像浪花送进池塘的小小天空。","珊瑚红的鳞片很醒目，却总能灵巧地藏进水纹。","身上的海纹像一张小地图，舒展的鱼鳍格外漂亮。","转身时泛着贝壳般的微光，像把潮声也藏在身上。","彩色的鳍条像一把小扇子，游过时带着热闹的海边气息。","虹色鱼鳍像蝴蝶翅膀，是潮池中需要耐心等待的风景。",
  "叶色的小身影常贴着荷叶游，像一枚悄悄移动的叶芽。","清青的鳞色与莲塘相融，只在转弯时闪过一点亮光。","胭脂色的小脸很讨喜，喜欢在莲花倒影之间穿梭。","层层尾鳍像莲瓣散开，慢悠悠地划过水面。","玉白的细带绕过鱼身，像系上了一条柔软的腰带。","粉色蝶尾轻轻舒展，是莲花盛开时才更容易遇到的朋友。","圆圆的眼睛和碧色长尾，让它像守护莲塘的小精灵。",
  "尾尖像沾了霜，仍会轻快地追着水下的亮点游。","雪白的小点铺满背脊，安静时几乎融进了冬日倒影。","冰纹般的鳞片排列整齐，游动时像缓缓展开的窗花。","晶亮的鳍边折着冷光，仿佛把碎冰雕成了羽毛。","深浅蓝色交织成鳞纹，像一条从冰河里寄来的丝带。","银白鱼鳍像霜花展开，在清冷水色中格外轻盈。","深蓝长尾泛着极夜的微光，是雪境长久守候后的回礼。"};
 public static readonly string[] QualityNames={"普通","优良","稀有","史诗","传说"};
 public const int DrawCost=500;
 public static int RollQuality(double value){return value<0.55?0:value<0.83?1:value<0.95?2:value<0.99?3:4;}
 public static readonly int[] Milestones={50,250,1000,5000,15000,50000,100000};
 public static readonly int[] MilestoneRewards={50,150,400,1200,3500,10000,25000};
 public static readonly string[] MilestoneNames={"初识鱼塘","猫爪学徒","熟练渔猫","鱼塘常客","捕鱼达人","湖畔大师","传说渔猫"};
 public static readonly int[] MilestoneOutfitKinds={2,1,2,1,2,1,0},MilestoneOutfitIds={2,1,3,2,5,6,6};
 public static string MilestoneOutfitName(int index){int id=MilestoneOutfitIds[index];return MilestoneOutfitKinds[index]==0?BodyNames[id]:MilestoneOutfitKinds[index]==1?SkinNames[id]:ClothesNames[id];}
 public static int FishPond(int fish){return fish<15?fish/3:(fish-15)/7;}
 public static List<int> PondFish(int pond){var list=new List<int>();for(int i=0;i<FishNames.Length;i++)if(FishPond(i)==pond)list.Add(i);return list;}
 public static int PickFish(int pond,double qualityRoll,double itemRoll){int quality=RollQuality(qualityRoll);var pool=new List<int>();for(int i=0;i<FishNames.Length;i++)if(FishPond(i)==pond&&FishQuality[i]==quality)pool.Add(i);return pool[Math.Min(pool.Count-1,(int)(itemRoll*pool.Count))];}
 public static int AvailableQuantity(int stock,int requested){return Math.Min(Math.Max(0,stock),Math.Max(0,requested));}
}
