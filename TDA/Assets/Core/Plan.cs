using System.Collections.Generic;
namespace TDA {
public class Plan {
 public readonly string[] Names={"Aldar","Velior","Grumok"};
 public readonly int[] Range={3,5,2};
 public readonly int[] Start={71,87,15};
 public readonly HashSet<int> Walls=new HashSet<int>{0,1,8,9,10,19,22,23,26,33,36,43,46,53,56,63,69,76,80,89,90,99};
 public readonly List<int> Path=new List<int>();
 public int Hero{get;private set;}
 public int End=>Path.Count==0?Start[Hero]:Path[Path.Count-1];
 public int Dx,Dy;
 public bool Special;
 public bool Ray=>Hero==1||Special;
 public int Reach=>Special?(Hero==0?6:5):Range[Hero];
 public int Damage=>Hero==2?3:2;
 public int[] HP={6,6,6};
 public static int Roll(int mode,int roll){
 if(roll<1||roll>6)throw new System.ArgumentOutOfRangeException(nameof(roll));
 switch(mode){
 case 1:return roll==1?1:roll==6?3:2;
 case 2:return roll>=4?4:0;
 case 3:return roll>=3?3:0;
 default:throw new System.ArgumentOutOfRangeException(nameof(mode));
 }}
 
 public void Select(int h){Special=false;Hero=h;Path.Clear();Dx=Dy=0;}
 public bool Can(int n){
 return n>=0&&n<100&&Path.Count<3&&!Walls.Contains(n)&&!Path.Contains(n)&&System.Array.IndexOf(Start,n)<0&&
 System.Math.Max(System.Math.Abs(n%10-End%10),System.Math.Abs(n/10-End/10))==1;
 }
 public void Step(int n){if(Can(n))Path.Add(n);}
 public bool Allowed(int x,int y)=> (x!=0||y!=0)&&Ray;
 public IEnumerable<int> Attack(){
 if(!Ray){
 for(int n=0;n<100;n++)
 if(n!=End&&!Walls.Contains(n)&&System.Math.Max(System.Math.Abs(n%10-End%10),System.Math.Abs(n/10-End/10))<=Reach)yield return n;
 yield break;
 }
 if(!Allowed(Dx,Dy))yield break;
 for(int i=1;i<=Reach;i++){
 int x=End%10+i*Dx,y=End/10+i*Dy;
 if(x<0||x>9||y<0||y>9||Walls.Contains(y*10+x))yield break;
 yield return y*10+x;
 }}
 public static string Cell(int i)=>((char)('A'+i%10)).ToString()+(1+i/10);
}}
