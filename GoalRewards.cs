partial class Pet {
 void GrantGoalCosmetic(int goal,bool duplicateCoins){
  if(data.GoalCosmetics[goal])return;int kind=GameBalance.MilestoneOutfitKinds[goal],id=GameBalance.MilestoneOutfitIds[goal];bool[] owned=kind==0?data.BodySkins:kind==1?data.Skins:data.OwnedClothes;
  int quality=kind==0?GameBalance.BodyQuality[id]:kind==1?GameBalance.SkinQuality[id]:GameBalance.ClothesQuality[id];
  if(owned[id]&&duplicateCoins)data.Coins+=100+quality*25;owned[id]=true;data.GoalCosmetics[goal]=true;
 }
}
