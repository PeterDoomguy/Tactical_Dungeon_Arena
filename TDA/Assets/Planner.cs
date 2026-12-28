using UnityEngine;
using System.Collections.Generic;
using TDA;
public class Planner:MonoBehaviour {
 readonly Plan p=new Plan();
 readonly string[] dirs={"SZ","S","SV","Z","–","V","JZ","J","JV"};
 readonly string[] colors={"326DA5","784BA3","A14926"};
 bool locked;
 int card,target,roll;
 string result="";
 readonly string[] cards={"Základ","D6: 1 / 2 / 3 HP","4+ : 4 HP","3+ : 3 HP"};
 void Resolve(){
 int d=card==0?p.Damage:Plan.Roll(card,roll);
 int before=p.HP[target];
 p.HP[target]=System.Math.Max(0,before-d);
 result=p.Names[target]+"  "+before+" → "+p.HP[target]+" HP"+(d==0?" • Minul":"");
 roll=0;
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){
 var root=new GameObject("Tactical Dungeon Arena");
 root.AddComponent<Planner>();
 if(Camera.main==null){var cam=root.AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Ink("10131C");}
 }
 static Color Ink(string s){ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
 bool Btn(float x,float y,float w,float h,string label,string bg,int size=20,bool enabled=true){
 var r=new Rect(x,y,w,h);
 GUI.color=Ink(enabled?bg:"202431");GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;
 var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=size,fontStyle=FontStyle.Bold};
 style.normal.textColor=Ink(enabled?"FFF1D6":"777E90");
 GUI.Label(r,label,style);
 return enabled&&GUI.Button(r,"",GUIStyle.none);
 }
 void OnGUI(){
 var area=Screen.safeArea;
 float k=Mathf.Min(area.width/420f,area.height/840f);
 GUI.matrix=Matrix4x4.TRS(new Vector3(area.center.x-210*k,Screen.height-area.center.y-420*k,0),Quaternion.identity,new Vector3(k,k,1));
 string accent=colors[p.Hero];
 Btn(0,0,420,48,"Tactical Dungeon Arena","202637",26);
 for(int i=0;i<3;i++)if(Btn(4+138*i,54,136,46,p.Names[i]+" "+p.HP[i],i==p.Hero?accent:"303747",18)&&!locked&&i!=p.Hero)p.Select(i);
 Btn(4,106,412,38,"Pohyb "+p.Path.Count+"/3    •    Dostrel "+p.Reach+"    •    Zranenie "+p.Damage,"202637",18);
 var hit=new HashSet<int>(p.Attack());
 for(int i=0;i<100;i++){
 int h=System.Array.IndexOf(p.Start,i);
 string t=i==p.End?p.Names[p.Hero].Substring(0,1):h>=0&&h!=p.Hero?p.Names[h].Substring(0,1):i==45?"K":p.Walls.Contains(i)?"#":Plan.Cell(i);
 string c=i==p.End?accent:p.Path.Contains(i)?"347357":hit.Contains(i)?"A83539":p.Can(i)?"235347":p.Walls.Contains(i)?"151721":i==45?"007C94":h>=0?colors[h]:"323746";
 if(!locked&&p.Can(i))t="+"+t;
 if(Btn(5+i%10*41,150+i/10*41,39,39,t,c,16)&&!locked)p.Step(i);
 }
 if(locked){
 Btn(4,562,412,35,"Cieľ podľa stola • "+Plan.Cell(p.End),"202637",17);
 for(int i=0;i<3;i++)if(Btn(4+i*138,600,136,40,p.Names[i],target==i?accent:"343B50",18)){target=i;roll=0;}
 if(Btn(4,644,412,42,"Účinok: "+cards[card]+"   ›",accent)){card=(card+1)%4;roll=0;}
 if(card!=0)for(int i=1;i<=6;i++){
 if(Btn(4+(i-1)*69,690,66,44,i.ToString(),roll==i?accent:"343B50"))roll=i;
 }
 Btn(4,738,412,43,result.Length>0?result:card==0?"Potvrď zásah podľa stola":"Zadaj fyzický hod D6","202637",17);
 if(Btn(4,788,200,46,"Ďalší plán","343B50",18)){locked=false;p.Select(p.Hero);return;}
 if(Btn(210,788,206,46,"Vyhodnotiť",accent,18,result==""&&(card==0||roll>0)))Resolve();
 return;
 }
 if(p.Ray)for(int i=0;i<9;i++){
 int x=i%3-1,y=i/3-1;
 if(Btn(5+i%3*61,590+i/3*48,58,45,dirs[i],p.Dx==x&&p.Dy==y?accent:"343B50",18)){
 p.Dx=x;p.Dy=y;}
 }
 else Btn(5,590,179,140,"Okolo seba",accent,20);
 if(Btn(194,590,220,44,p.Hero==1?"Smer kúzla":p.Special?"Použiť základ":p.Hero==0?"Kuša • 6":"Kameň • 5",accent,18,p.Hero!=1)){
 p.Special=!p.Special;p.Dx=p.Dy=0;}
 if(Btn(194,638,220,44,"Krok späť","343B50",18,p.Path.Count>0))p.Path.RemoveAt(p.Path.Count-1);
 if(Btn(194,686,220,44,"Obnoviť 6 HP","343B50",18))p.HP=new int[]{6,6,6};
 Btn(4,740,412,42,Plan.Cell(p.End)+" • + pohyb • červená útok","202637",16);
 if(Btn(4,788,412,46,"Uzamknúť plán",accent,21,!p.Ray||p.Allowed(p.Dx,p.Dy))){
 locked=true;card=roll=0;target=p.Hero==2?0:2;result="";
 }
 }}
