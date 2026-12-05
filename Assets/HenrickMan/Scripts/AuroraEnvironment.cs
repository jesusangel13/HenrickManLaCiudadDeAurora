using UnityEngine;
public class AuroraWorldMotion:MonoBehaviour {public Vector3 axis=Vector3.up;public float speed=20;public bool bob;public Vector3 origin;void Start(){if(this==null)return;var currentTransform=transform;if(currentTransform==null)return;origin=currentTransform.position;}void Update(){if(this==null)return;var currentTransform=transform;if(currentTransform==null)return;currentTransform.Rotate(axis,speed*Time.deltaTime,Space.Self);if(bob)currentTransform.position=origin+Vector3.up*Mathf.Sin(Time.time*.8f)*.2f;}}
public class AuroraFerry:MonoBehaviour {public Vector3 origin;public Vector3 travel=new Vector3(0,2,0);public Vector3 LastDelta {get;private set;}void Start(){origin=transform.position;}void Update(){var before=transform.position;transform.position=origin+travel*(.5f+.5f*Mathf.Sin(Time.time*.7f));LastDelta=transform.position-before;}}
public partial class AuroraGame {
    [SerializeField, Min(20f)] float secondsPerDay = 180f;
    Light cycleSun;
    Material horizonSky;

    void SetupHorizon()
    {
        var shader = Resources.Load<Shader>("AuroraHorizon");
        if (!shader) return;
        horizonSky = new Material(shader);
        RenderSettings.skybox = horizonSky;
        cam.clearFlags = CameraClearFlags.Skybox;
    }

    void ApplyDaylight()
    {
        if (!cycleSun) return;
        float angle = Mathf.Repeat(clock / Mathf.Max(20f, secondsPerDay) + .18f, 1f) * 2f * Mathf.PI;
        float elevation = Mathf.Sin(angle);
        float daylight = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-.22f, .48f, elevation));
        float twilight = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Abs(elevation) / .36f);
        Color sky = Color.Lerp(new Color(.035f,.06f,.15f), new Color(.43f,.66f,.82f), daylight);
        sky = Color.Lerp(sky, new Color(.83f,.44f,.36f), twilight * .75f);
        cam.backgroundColor = RenderSettings.fogColor = sky;
        if (horizonSky)
        {
            horizonSky.SetColor("_Horizon", sky);
            horizonSky.SetColor("_Zenith", Color.Lerp(new Color(.015f,.034f,.09f), new Color(.09f,.36f,.71f), daylight));
            horizonSky.SetFloat("_Night", 1f - daylight);
        }
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.Lerp(new Color(.36f,.43f,.56f), new Color(.55f,.66f,.75f), daylight);
        cycleSun.color = Color.Lerp(new Color(.56f,.66f,1f), new Color(1f,.91f,.76f), daylight);
        cycleSun.color = Color.Lerp(cycleSun.color, new Color(1f,.62f,.4f), twilight * .65f);
        cycleSun.intensity = Mathf.Lerp(.46f, 1.22f, daylight);
        cycleSun.transform.rotation = Quaternion.Euler(8f + 53f * Mathf.Abs(elevation), angle * Mathf.Rad2Deg - 98f, 0f);
    }

 void EnrichWorld(){var sky=Shader.Find("Skybox/Procedural");if(sky){var m=new Material(sky);m.SetFloat("_AtmosphereThickness",.8f);m.SetColor("_SkyTint",new Color(.4f,.6f,.8f));m.SetColor("_GroundColor",new Color(.3f,.44f,.56f));RenderSettings.skybox=m;cam.clearFlags=CameraClearFlags.Skybox;}for(int island=0;island<4;island++){float z=island*24;for(int side=-1;side<=1;side+=2){Vector3 p=new Vector3(side*6,1.2f,z+5);Shape("Turbina renovable � m�stil",PrimitiveType.Cylinder,p+Vector3.up*3,new Vector3(.2f,3,.2f),white);var rotor=new GameObject("Rotor e�lico");rotor.transform.position=p+new Vector3(0,6,-.15f);var spin=rotor.AddComponent<AuroraWorldMotion>();spin.axis=Vector3.forward;spin.speed=45;for(int b=0;b<3;b++){var blade=Shape("Aspa e�lica",PrimitiveType.Cube,Vector3.zero,new Vector3(.22f,2,.12f),white,false);blade.transform.SetParent(rotor.transform,false);blade.transform.localRotation=Quaternion.Euler(0,0,b*120);blade.transform.localPosition=Quaternion.Euler(0,0,b*120)*Vector3.up*.9f;}Shape("Buje",PrimitiveType.Sphere,rotor.transform.position,Vector3.one*.4f,gold,false,rotor.transform);for(int k=0;k<9;k++){float angle=k*2.4f;Vector3 flower=new Vector3(side*(6+Mathf.Sin(angle)),1.25f,z-3+Mathf.Cos(angle)*2);Shape("Flor solar",PrimitiveType.Sphere,flower,Vector3.one*.15f,k%2==0?gold:cyan,false);}}
 if(island<3){for(int side=-1;side<=1;side+=2)Arch(new Vector3(side*2.6f,1.2f,z+9),side==1);}
 var fountain=Shape("Canal de recuperaci�n",PrimitiveType.Cylinder,new Vector3(-3,1.16f,z-2),new Vector3(3,.1f,3),navy);Shape("Agua del canal",PrimitiveType.Cylinder,new Vector3(-3,1.28f,z-2),new Vector3(2.6f,.03f,2.6f),new Color(.1f,.55f,.75f),false);for(int k=0;k<6;k++){var stream=Shape("Flujo de cascada",PrimitiveType.Cube,new Vector3(-9.5f+k*.18f,-7,z),new Vector3(.07f,18,.07f),k%2==0?cyan:white,false);var mo=stream.AddComponent<AuroraWorldMotion>();mo.bob=true;mo.speed=0;}}
 for(int i=0;i<nodes.Count;i++){var n=nodes[i];var ring=new GameObject("Anillo del rel�");ring.transform.position=n.transform.position;var lr=ring.AddComponent<LineRenderer>();lr.useWorldSpace=false;lr.loop=true;lr.positionCount=64;lr.widthMultiplier=.045f;lr.sharedMaterial=Mat(gold);for(int j=0;j<64;j++){float a=j*Mathf.PI*2/64;lr.SetPosition(j,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*1.2f);}ring.AddComponent<AuroraWorldMotion>();}
 var ferry=Shape("Ascensor hidr�ulico",PrimitiveType.Cylinder,new Vector3(-5,1.3f,50),new Vector3(3,.25f,3),white);ferry.AddComponent<AuroraFerry>();Shape("Mirador elevado",PrimitiveType.Cylinder,new Vector3(-7,4.2f,50),new Vector3(3,.3f,3),white);}
 void Arch(Vector3 p,bool right){var parent=new GameObject("Arco de Aurora").transform;parent.position=p;for(int i=0;i<12;i++){float a=i*Mathf.PI/22;var pos=new Vector3((right?-1:1)*Mathf.Sin(a)*2.6f,Mathf.Cos(a)*2.6f+1,0);var piece=Shape("Dovela del arco",PrimitiveType.Cube,Vector3.zero,new Vector3(.45f,.55f,.7f),white);piece.transform.SetParent(parent,false);piece.transform.localPosition=pos;piece.transform.localRotation=Quaternion.Euler(0,0,(right?-1:1)*-a*Mathf.Rad2Deg);}Shape("Columna de la pasarela",PrimitiveType.Cylinder,p+Vector3.up,new Vector3(.35f,1,.35f),white);}
 void CarryFerry(){if(hero&&hero.isGrounded&&Physics.Raycast(hero.transform.position+Vector3.up*.2f,Vector3.down,out var h,.65f)){var f=h.collider.GetComponent<AuroraFerry>();if(f)hero.Move(f.LastDelta);}}
}
