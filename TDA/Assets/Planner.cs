using UnityEngine;
using System.Collections.Generic;
using TDA;
public class Planner:MonoBehaviour {
 readonly Plan p=new Plan();
 readonly string[] dirs={"SZ","S","SV","Z","–","V","JZ","J","JV"};
 readonly string[] colors={"326DA5","784BA3","A14926"};
 bool locked;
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
 for(int i=0;i<3;i++)if(Btn(4+138*i,54,136,46,p.Names[i],i==p.Hero?accent:"303747",20,!locked)&&i!=p.Hero)p.Select(i);
 Btn(4,106,412,38,"Pohyb "+p.Path.Count+"/3    •    Dostrel "+p.Range[p.Hero]+"    •    "+Plan.Cell(p.End),"202637",18);
 var hit=new HashSet<int>(p.Attack());
 for(int i=0;i<100;i++){
 int h=System.Array.IndexOf(p.Start,i);
 string t=i==p.End?p.Names[p.Hero].Substring(0,1):h>=0&&h!=p.Hero?p.Names[h].Substring(0,1):i==45?"K":p.Walls.Contains(i)?"#":Plan.Cell(i);
 string c=i==p.End?accent:hit.Contains(i)?"A83539":p.Path.Contains(i)?"347357":p.Can(i)?"235347":p.Walls.Contains(i)?"151721":i==45?"007C94":h>=0?colors[h]:"323746";
 if(Btn(5+i%10*41,150+i/10*41,39,39,t,c,16)&&!locked)p.Step(i);
 }
 Btn(4,564,412,34,"K kryštál    # skala    zelená pohyb    červená útok","202637",15);
 for(int i=0;i<9;i++){
 int x=i%3-1,y=i/3-1;
 if(Btn(5+i%3*61,608+i/3*48,58,45,dirs[i],p.Dx==x&&p.Dy==y?accent:"343B50",18,!locked&&(i==4||p.Allowed(x,y)))){
 p.Dx=x;p.Dy=y;}
 }
 Btn(194,608,220,44,"Smer útoku","202637",19);
 if(Btn(194,656,220,44,"Krok späť","343B50",18,!locked&&p.Path.Count>0))p.Path.RemoveAt(p.Path.Count-1);
 if(Btn(194,704,220,44,"Od začiatku","343B50",18,!locked))p.Select(p.Hero);
 Btn(4,755,412,32,locked?"Plán potvrdený • "+Plan.Cell(p.End)+" • "+dirs[4+p.Dy*3+p.Dx]:"Ťukni na zelené pole a zvoľ smer.","202637",17);
 if(Btn(4,792,412,46,locked?"Upraviť plán":"Potvrdiť plán",accent,21))locked=!locked;
 }}
