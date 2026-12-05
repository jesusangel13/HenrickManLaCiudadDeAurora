using UnityEngine;
public partial class AuroraGame {
 void World(){Random.InitState(7);for(int i=0;i<4;i++){float z=i*24;Shape("Jard�n flotante "+i,PrimitiveType.Cylinder,new Vector3(0,0,z),new Vector3(22,1,22),new Color(.19f,.42f,.31f));Shape("Borde de travertino",PrimitiveType.Cylinder,new Vector3(0,.85f,z),new Vector3(21,.15f,21),white);Shape("Plaza circular",PrimitiveType.Cylinder,new Vector3(0,1.02f,z),new Vector3(17,.03f,17),new Color(.35f,.48f,.47f));Shape("Roca suspendida",PrimitiveType.Sphere,new Vector3(0,-5,z),new Vector3(20,11,20),new Color(.18f,.24f,.3f));if(i<3){Shape("Pasarela",PrimitiveType.Cube,new Vector3(0,1.03f,z+12),new Vector3(4,.4f,12),white);for(int s=-1;s<=1;s+=2){Shape("Baranda",PrimitiveType.Cube,new Vector3(s*2.1f,1.9f,z+12),new Vector3(.15f,1.5f,12),navy);Shape("L�nea luminosa",PrimitiveType.Cube,new Vector3(s*2,2.6f,z+12),new Vector3(.08f,.08f,12),cyan,false);}}
 for(int j=0;j<6;j++){float a=j*Mathf.PI/3;Vector3 q=new Vector3(Mathf.Cos(a)*8,1.2f,z+Mathf.Sin(a)*8);if(j%2==0){float h=4+j;Shape("Torre solar",PrimitiveType.Cube,q+Vector3.up*h/2,new Vector3(2,h,2),white);for(int k=0;k<3;k++)lamps.Add(Shape("Ventanal energ�tico",PrimitiveType.Cube,q+new Vector3(0,1+k*1.5f,-1.02f),new Vector3(1.4f,.5f,.04f),navy,false).transform);var roof=Shape("Colector fotovoltaico",PrimitiveType.Cube,q+Vector3.up*(h+.2f),new Vector3(3,.15f,3),new Color(.05f,.2f,.35f));roof.transform.rotation=Quaternion.Euler(12,0,0);for(int k=-1;k<=1;k++)Shape("Rejilla solar",PrimitiveType.Cube,q+new Vector3(k*.8f,h+.5f,0),new Vector3(.04f,.04f,2.5f),cyan,false);}else Tree(q);}
 if(i<3){Vector3 p=new Vector3(3,1.6f,z+2);Shape("Base de rel�",PrimitiveType.Cylinder,p-Vector3.up*.3f,new Vector3(2,.3f,2),navy);nodes.Add(Shape("Rel� "+new[]{"SOLAR","E�LICO","HIDR�ULICO"}[i],PrimitiveType.Sphere,p+Vector3.up,Vector3.one*1.1f,new[]{gold,new Color(.2f,1,.55f),new Color(.2f,.5f,1)}[i],false));var label=new GameObject("Se�al del rel�");label.transform.position=p+Vector3.up*2.3f;var text=label.AddComponent<TextMesh>();text.text=new[]{"01 � SOLAR","02 � E�LICO","03 � HIDR�ULICO"}[i];text.characterSize=.18f;text.anchor=TextAnchor.MiddleCenter;text.color=white;label.transform.rotation=Quaternion.identity;}
 if(i>0){int count=i==3?1:2;for(int d=0;d<count;d++)DroneCreate(new Vector3(d*4-2,3,z),i==3);}
 var waterfall=Shape("Cascada de Aurora",PrimitiveType.Cube,new Vector3(-9,-8,z),new Vector3(1.3f,18,.25f),new Color(.2f,.7f,.88f),false);for(int k=0;k<4;k++)Shape("Espuma",PrimitiveType.Sphere,new Vector3(-9,-16-k,z),new Vector3(2,.3f,1),white,false);
 }
 for(int i=0;i<30;i++){var p=new Vector3(Random.Range(-170,170),Random.Range(-25,35),Random.Range(25,240));if(Mathf.Abs(p.x)<25)p.x+=60;Shape("Isla del horizonte",PrimitiveType.Sphere,p,new Vector3(Random.Range(8,22),Random.Range(5,12),Random.Range(8,22)),new Color(.25f,.38f,.4f),false);for(int j=0;j<3;j++)Shape("Nube",PrimitiveType.Sphere,p+new Vector3(j*5,18,0),new Vector3(14,3,8),white,false);}
 Shape("Santuario del n�cleo",PrimitiveType.Cylinder,new Vector3(0,1.5f,76),new Vector3(7,.4f,7),navy);core=Shape("Coraz�n de Aurora",PrimitiveType.Sphere,new Vector3(0,5,76),Vector3.one*2.5f,cyan,false).transform;for(int i=0;i<8;i++){float a=i*Mathf.PI/4;var pillar=Shape("Arco del santuario",PrimitiveType.Cube,new Vector3(Mathf.Cos(a)*4,4,76+Mathf.Sin(a)*4),new Vector3(.5f,6,.5f),gold);}}
 void Tree(Vector3 p){Shape("Tronco",PrimitiveType.Cylinder,p+Vector3.up*1.4f,new Vector3(.4f,1.5f,.4f),new Color(.3f,.2f,.13f));for(int k=0;k<3;k++)Shape("Copa de �rbol",PrimitiveType.Sphere,p+new Vector3(k*.6f-.6f,3+k*.45f,0),new Vector3(2.5f,2.4f,2),new Color(.12f+k*.03f,.35f+k*.07f,.2f),false);}
    void DroneCreate(Vector3 requested, bool boss)
    {
        Vector3 ground;
        if (!EnemyGround(requested, out ground))
        {
            float nearest = float.PositiveInfinity;
            foreach (Vector3 anchor in islandGround)
            {
                float distance = (anchor - requested).sqrMagnitude;
                if (distance < nearest && EnemyGround(anchor, out var candidate))
                {
                    nearest = distance;
                    ground = candidate;
                }
            }
            if (float.IsInfinity(nearest))
            {
                Debug.LogWarning("No hay suelo transitable para crear el enemigo en " + requested);
                return;
            }
        }

        bool orb = !boss && drones.Count % 2 == 0;
        string model = boss ? "Celestial_Guardian" : orb ? "Sentinel_Orb" : "Halo_Warden";
        var root = new GameObject(model);
        root.transform.position = ground;
        var enemy = new Drone { boss = boss, g = root, home = ground, hp = boss ? 220 : 60 };
        var prefab = Resources.Load<GameObject>("AuroraVillains/Meshy_" + model);
        if (prefab)
        {
            var visualRoot = Instantiate(prefab, root.transform, false).transform;
            FitEnemy(enemy, visualRoot, orb);
        }
        else
        {
            Vector3 p = ground + Vector3.up * (boss ? .7f : .35f);
            float size=boss?2:1;Shape("Carcasa",PrimitiveType.Sphere,p,new Vector3(1.3f,.7f,1)*size,navy,false,root.transform);Shape("Ojo N�mesis",PrimitiveType.Sphere,p+new Vector3(0,0,-.5f)*size,Vector3.one*.4f*size,Color.red,false,root.transform);for(int s=-1;s<=1;s+=2)Shape("Aleta",PrimitiveType.Cube,p+Vector3.right*s*size,new Vector3(1,.12f,.55f)*size,white,false,root.transform);
        }
        drones.Add(enemy);
    }

    // Measure the visible bind pose once. Imported skin bounds can include unused rig space.
    void FitEnemy(Drone enemy, Transform model, bool orb)
    {
        var animator = model.GetComponentInChildren<Animator>();
        if (animator)
        {
            animator.Update(0f);
            enemy.animatedRoot = animator.transform;
            enemy.restY = animator.transform.localPosition.y;
        }
        bool first = true;
        Bounds bounds = default;
        foreach (var renderer in model.GetComponentsInChildren<Renderer>())
        {
            if (!renderer.enabled) continue;
            Bounds part = renderer.bounds;
            if (renderer is SkinnedMeshRenderer skin && skin.sharedMesh)
            {
                var baked = new Mesh();
                skin.BakeMesh(baked);
                var vertices = baked.vertices;
                if (vertices.Length > 0)
                {
                    part = new Bounds(skin.transform.TransformPoint(vertices[0]), Vector3.zero);
                    foreach (var vertex in vertices) part.Encapsulate(skin.transform.TransformPoint(vertex));
                }
                Destroy(baked);
            }
            if (first) { bounds = part; first = false; }
            else bounds.Encapsulate(part);
        }
        if (first) return;
        float dimension = orb ? Mathf.Max(bounds.size.x, bounds.size.z) : bounds.size.y;
        if (dimension < .0001f) return;
        float size = 1.30f * (orb ? .85f : enemy.boss ? 1.35f : .9f);
        float factor = size / dimension;
        Vector3 feet = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        Vector3 offset = (model.position - feet) * factor;
        model.localScale *= factor;
        model.position = enemy.g.transform.position + offset;
    }

    void LateUpdate()
    {
        foreach (var enemy in drones)
        {
            if (!enemy.animatedRoot) continue;
            var local = enemy.animatedRoot.localPosition;
            local.y = enemy.restY;
            enemy.animatedRoot.localPosition = local;
        }
    }

    bool EnemyGround(Vector3 point, out Vector3 ground)
    {
        ground = point;
        if (islandSurfaces.Count == 0)
        {
            if (!Physics.Raycast(point + Vector3.up * 2f, Vector3.down, out var floor, 12f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || floor.normal.y < .65f) return false;
            ground = floor.point;
            return true;
        }
        bool found = false;
        float best = float.PositiveInfinity;
        foreach (var surface in islandSurfaces)
        {
            if (!surface || !surface.enabled) continue;
            var b = surface.bounds;
            if (point.x < b.min.x || point.x > b.max.x || point.z < b.min.z || point.z > b.max.z) continue;
            var ray = new Ray(new Vector3(point.x, b.max.y + .2f, point.z), Vector3.down);
            if (!surface.Raycast(ray, out var hit, b.size.y + .4f) || hit.normal.y < .65f) continue;
            float distance = Mathf.Abs(point.y - hit.point.y);
            if (distance >= best) continue;
            best = distance;
            ground = hit.point;
            found = true;
        }
        return found;
    }

 void LegacyOnGUI(){float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,Vector3.one*scale);float w=Screen.width/scale,h=Screen.height/scale;GUI.skin.label.fontSize=18;GUI.skin.button.fontSize=19;GUI.color=new Color(.03f,.08f,.14f,.95f);GUI.DrawTexture(new Rect(22,22,440,120),Texture2D.whiteTexture);GUI.color=Color.white;GUI.Label(new Rect(40,30,410,30),"HENRICK MAN  /  CIUDAD AURORA");GUI.Label(new Rect(40,60,400,30),"REL�S  "+panels+" / 3      "+new[]{"SOLAR","E�LICO","HIDR�ULICO"}[power]);GUI.Label(new Rect(40,92,410,30),"VIDA "+Mathf.CeilToInt(health)+"   ENERG�A "+Mathf.CeilToInt(energy)+"   AURORA "+(int)charge+"%");GUI.color=navy;GUI.DrawTexture(new Rect(22,h-68,w-44,48),Texture2D.whiteTexture);GUI.color=Color.white;GUI.Label(new Rect(35,h-58,w-70,40),"WASD mover � Mouse c�mara � Espacio salto � Shift correr � C esquiva � E activar � Q poder � Clic atacar � R Aurora");if(Time.unscaledTime<messageUntil)GUI.Box(new Rect(w/2-360,h-135,720,45),message);
 if(menu||won){GUI.color=new Color(.02f,.06f,.11f,.94f);GUI.DrawTexture(new Rect(w/2-245,h/2-220,490,440),Texture2D.whiteTexture);GUI.color=Color.white;var title=new GUIStyle(GUI.skin.label){fontSize=32,alignment=TextAnchor.MiddleCenter};GUI.Label(new Rect(w/2-235,h/2-198,470,50),won?"AURORA VUELVE A LATIR":"HENRICK MAN",title);GUI.Label(new Rect(w/2-210,h/2-145,420,40),won?"Misi�n completada � Energ�a para todos":"EL CORAZ�N DE AURORA");if(options){GUI.Label(new Rect(w/2-200,h/2-95,400,70),"Calidad visual / l�mite de cuadros");if(GUI.Button(new Rect(w/2-185,h/2-25,370,40),"60 FPS / sombras")){Application.targetFrameRate=60;QualitySettings.shadows=ShadowQuality.All;}if(GUI.Button(new Rect(w/2-185,h/2+25,370,40),"120 FPS / sin sombras")){Application.targetFrameRate=120;QualitySettings.shadows=ShadowQuality.Disable;}if(GUI.Button(new Rect(w/2-185,h/2+90,370,40),"VOLVER"))options=false;}else {if(GUI.Button(new Rect(w/2-185,h/2-80,370,45),started?"REANUDAR":"JUGAR")){started=true;menu=false;won=false;Time.timeScale=1;Cursor.lockState=CursorLockMode.Locked;}if(GUI.Button(new Rect(w/2-185,h/2-25,370,40),"CONTINUAR CHECKPOINT")){Load();started=true;menu=won=false;Time.timeScale=1;Cursor.lockState=CursorLockMode.Locked;}if(GUI.Button(new Rect(w/2-185,h/2+25,370,40),"OPCIONES"))options=true;if(GUI.Button(new Rect(w/2-185,h/2+75,370,40),"CR�DITOS"))Say("Dise�o original Henrick Man � Audio sintetizado original � ODS 7");if(GUI.Button(new Rect(w/2-185,h/2+125,370,40),"SALIR"))Application.Quit();}}}
}


