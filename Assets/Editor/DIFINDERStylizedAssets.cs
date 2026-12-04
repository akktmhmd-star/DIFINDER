using UnityEngine;
using UnityEditor;
public static class DIFINDERStylizedAssets {
 static Material M(string n,Color c){string path="Assets/Resources/DIFINDER/Materials/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null){var sh=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard");m=new Material(sh){name=n,color=c};if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.5f);AssetDatabase.CreateAsset(m,path);}return m;}
 static readonly Material stone=M("DIFINDER_Stone",new Color(.25f,.32f,.4f)), dark=M("DIFINDER_Dark",new Color(.07f,.1f,.14f)), gold=M("DIFINDER_Gold",new Color(1,.62f,.12f)), teal=M("DIFINDER_Teal",new Color(.05f,.7f,.65f)), ice=M("DIFINDER_Ice",new Color(.35f,.82f,1)), red=M("DIFINDER_Enemy",new Color(.78f,.16f,.19f)), cloth=M("DIFINDER_Cloth",new Color(.18f,.29f,.22f)), leather=M("DIFINDER_Leather",new Color(.32f,.17f,.09f));
 static void Part(Transform p,PrimitiveType type,string n,Vector3 pos,Vector3 scale,Material mat,Vector3 rot=default){var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.transform.localEulerAngles=rot;o.GetComponent<Renderer>().sharedMaterial=mat;var c=o.GetComponent<Collider>();if(c)Object.DestroyImmediate(c);}
 static void Hide(GameObject o){var r=o.GetComponent<Renderer>();if(r)r.enabled=false;}
 public static void BuildEnemy(GameObject o){Hide(o);var t=o.transform;Part(t,PrimitiveType.Sphere,"ArmouredBody",new Vector3(0,.05f,0),new Vector3(.78f,.9f,.66f),red);Part(t,PrimitiveType.Sphere,"Head",new Vector3(0,.66f,0),new Vector3(.48f,.43f,.45f),stone);Part(t,PrimitiveType.Cube,"Visor",new Vector3(0,.69f,.24f),new Vector3(.34f,.09f,.05f),gold);Part(t,PrimitiveType.Cube,"ChestPlate",new Vector3(0,.12f,.31f),new Vector3(.4f,.34f,.08f),dark);Part(t,PrimitiveType.Cube,"BackPack",new Vector3(0,.12f,-.37f),new Vector3(.42f,.48f,.2f),leather);for(int i=0;i<2;i++)Part(t,PrimitiveType.Cylinder,"Leg"+i,new Vector3(i==0?-.2f:.2f,-.48f,0),new Vector3(.17f,.27f,.17f),dark);}
 public static void BuildHero(GameObject o,bool sniper){Hide(o);var t=o.transform;var suit=sniper?cloth:teal;Part(t,PrimitiveType.Capsule,"ArmouredTorso",Vector3.zero,new Vector3(.58f,.76f,.48f),suit);Part(t,PrimitiveType.Sphere,"Head",new Vector3(0,.72f,0),new Vector3(.42f,.42f,.4f),leather);Part(t,PrimitiveType.Sphere,"Helmet",new Vector3(0,.91f,0),new Vector3(.48f,.22f,.46f),dark);Part(t,PrimitiveType.Cube,"ChestInsignia",new Vector3(0,.12f,.25f),new Vector3(.19f,.22f,.055f),gold);for(int i=0;i<2;i++)Part(t,PrimitiveType.Capsule,"Arm"+i,new Vector3(i==0?-.39f:.39f,.08f,0),new Vector3(.19f,.5f,.19f),suit,new Vector3(0,0,i==0?18:-18));Part(t,PrimitiveType.Cube,sniper?"LongRifle":"AssaultRifle",new Vector3(.34f,.12f,.31f),sniper?new Vector3(.12f,.12f,.9f):new Vector3(.14f,.14f,.62f),dark);}
 public static void BuildTower(GameObject o,int kind)
 {
  Hide(o);
  Transform root=o.transform;

  // Rebuild only generated presentation children; preserve the prefab root and gameplay scripts.
  string[] fixedParts={"StoneFoundation","ArmouredBase","GoldTrim","CoreHousing","EnergyCore"};
  foreach(string partName in fixedParts)
  {
   Transform old=root.Find(partName);
   if(old!=null) Object.DestroyImmediate(old.gameObject);
  }
  for(int i=root.childCount-1;i>=0;i--)
  {
   Transform child=root.GetChild(i);
   if(child.name=="TurretPivot") continue;
   if(child.name.StartsWith("Reinforcement_") || child.name=="Barrel" || child.name.StartsWith("CryoSpire_"))
    Object.DestroyImmediate(child.gameObject);
  }

  Material accent=kind==1?ice:kind==2?red:kind==3?teal:gold;
  Part(root,PrimitiveType.Cylinder,"StoneFoundation",new Vector3(0,-.12f,0),new Vector3(1.05f,.22f,1.05f),stone);
  Part(root,PrimitiveType.Cylinder,"ArmouredBase",new Vector3(0,.08f,0),new Vector3(.82f,.34f,.82f),dark);
  Part(root,PrimitiveType.Cylinder,"GoldTrim",new Vector3(0,.34f,0),new Vector3(.72f,.12f,.72f),gold);

  Transform pivot=root.Find("TurretPivot");
  if(pivot==null)
  {
   GameObject pivotObject=new GameObject("TurretPivot");
   pivotObject.transform.SetParent(root,false);
   pivotObject.transform.localPosition=new Vector3(0,.72f,0);
   pivot=pivotObject.transform;
  }
  else
  {
   for(int i=pivot.childCount-1;i>=0;i--) Object.DestroyImmediate(pivot.GetChild(i).gameObject);
   pivot.localPosition=new Vector3(0,.72f,0);
   pivot.localRotation=Quaternion.identity;
  }

  Part(pivot,PrimitiveType.Cylinder,"CoreHousing",new Vector3(0,-.10f,0),new Vector3(.48f,.30f,.48f),stone);
  Part(pivot,PrimitiveType.Sphere,"EnergyCore",new Vector3(0,.12f,0),new Vector3(.25f,.25f,.25f),accent);

  if(kind==0) // Rotary machine-gun turret
  {
   Part(pivot,PrimitiveType.Cube,"GunMantlet",new Vector3(0,.02f,.18f),new Vector3(.62f,.30f,.48f),dark);
   for(int i=0;i<2;i++)
   {
    float x=i==0?-.16f:.16f;
    Part(pivot,PrimitiveType.Cylinder,"MachineGunBarrel_"+i,new Vector3(x,.02f,.58f),new Vector3(.075f,.48f,.075f),stone,new Vector3(90,0,0));
    Part(pivot,PrimitiveType.Cylinder,"Muzzle_"+i,new Vector3(x,.02f,.84f),new Vector3(.09f,.08f,.09f),gold,new Vector3(90,0,0));
   }
   Part(pivot,PrimitiveType.Cube,"AmmoBox",new Vector3(0,-.22f,-.18f),new Vector3(.34f,.22f,.30f),gold);
  }
  else if(kind==1) // Cryogenic tower
  {
   for(int i=0;i<3;i++)
   {
    float x=(i-1)*.25f;
    Part(pivot,PrimitiveType.Cylinder,"CryoSpire_"+i,new Vector3(x,.34f,.06f),new Vector3(.12f,.58f,.12f),ice);
    Part(pivot,PrimitiveType.Sphere,"CryoTip_"+i,new Vector3(x,.66f,.06f),new Vector3(.16f,.16f,.16f),teal);
   }
   Part(pivot,PrimitiveType.Cylinder,"CryoRing",new Vector3(0,.05f,0),new Vector3(.66f,.07f,.66f),ice);
  }
  else if(kind==2) // Twin-tube rocket battery
  {
   Part(pivot,PrimitiveType.Cube,"RocketLauncherPod",new Vector3(0,.05f,.18f),new Vector3(.68f,.36f,.62f),dark);
   for(int i=0;i<2;i++)
   {
    float x=i==0?-.19f:.19f;
    Part(pivot,PrimitiveType.Cylinder,"RocketTube_"+i,new Vector3(x,.08f,.60f),new Vector3(.15f,.48f,.15f),stone,new Vector3(90,0,0));
    Part(pivot,PrimitiveType.Cylinder,"RocketTubeMuzzle_"+i,new Vector3(x,.08f,.86f),new Vector3(.17f,.08f,.17f),red,new Vector3(90,0,0));
   }
   Part(pivot,PrimitiveType.Cube,"LauncherFin_L",new Vector3(-.39f,-.08f,.15f),new Vector3(.08f,.30f,.42f),gold);
   Part(pivot,PrimitiveType.Cube,"LauncherFin_R",new Vector3(.39f,-.08f,.15f),new Vector3(.08f,.30f,.42f),gold);
  }
  else // Focused laser emitter
  {
   Part(pivot,PrimitiveType.Cylinder,"LaserEmitterHousing",new Vector3(0,.03f,.28f),new Vector3(.42f,.52f,.42f),dark,new Vector3(90,0,0));
   Part(pivot,PrimitiveType.Cylinder,"LaserEmitterNozzle",new Vector3(0,.03f,.62f),new Vector3(.22f,.24f,.22f),teal,new Vector3(90,0,0));
   Part(pivot,PrimitiveType.Sphere,"LaserLens",new Vector3(0,.03f,.78f),new Vector3(.20f,.20f,.20f),ice);
   for(int i=0;i<3;i++)
   {
    float a=i*120*Mathf.Deg2Rad;
    Part(pivot,PrimitiveType.Cube,"LaserStabilizer_"+i,new Vector3(Mathf.Sin(a)*.35f,.03f,Mathf.Cos(a)*.35f),new Vector3(.10f,.28f,.10f),gold);
   }
  }

  GameObject firePointObject=new GameObject("FirePoint");
  firePointObject.transform.SetParent(pivot,false);
  firePointObject.transform.localPosition=new Vector3(0,.03f,kind==2?.98f:(kind==3?.90f:.96f));
 }
 public static void BuildProjectile(GameObject o,bool rocket){Hide(o);var t=o.transform;Part(t,PrimitiveType.Sphere,"Nucleus",Vector3.zero,rocket?new Vector3(.24f,.24f,.42f):Vector3.one*.17f,rocket?red:gold);if(rocket)for(int i=0;i<3;i++)Part(t,PrimitiveType.Cube,"Stabilizer_"+i,new Vector3(0,0,-.22f),new Vector3(.07f,.22f,.2f),dark,new Vector3(0,i*120,25));}
 public static void BuildFortress(GameObject o){Hide(o);var t=o.transform;Part(t,PrimitiveType.Cube,"Keep",new Vector3(0,.15f,0),new Vector3(1.65f,1.5f,1.5f),stone);Part(t,PrimitiveType.Cube,"Gate",new Vector3(0,-.18f,.77f),new Vector3(.62f,.9f,.08f),dark);for(int i=0;i<4;i++){float x=i<2?-.72f:.72f,z=i%2==0?-.62f:.62f;Part(t,PrimitiveType.Cube,"CornerTower_"+i,new Vector3(x,.95f,z),new Vector3(.42f,1.05f,.42f),gold);Part(t,PrimitiveType.Cylinder,"Battlement_"+i,new Vector3(x,1.58f,z),new Vector3(.48f,.22f,.48f),red);}Part(t,PrimitiveType.Cube,"Banner",new Vector3(.25f,1.72f,-.82f),new Vector3(.48f,.42f,.05f),teal);}
}