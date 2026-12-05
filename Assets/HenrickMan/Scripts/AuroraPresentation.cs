using UnityEngine;
public partial class AuroraGame {
 Texture2D comic;bool intro,credits;int introPage;float introTimer;GUIStyle heading,body,small,button;
 void PresentationStart(){comic=Resources.Load<Texture2D>("AuroraComic");}
 void BeginStory(bool replay=false){if(!replay){foreach(var d in drones)if(d.g)Destroy(d.g);drones.Clear();for(int i=1;i<4;i++)for(int d=0;d<(i==3?1:2);d++)DroneCreate(DroneStart(i,d),i==3);for(int i=0;i<nodes.Count;i++)nodes[i].GetComponent<Renderer>().sharedMaterial=Mat(new[]{gold,new Color(.2f,1,.55f),new Color(.2f,.5f,1)}[i]);clock=0;ApplyDaylight();panels=power=0;charge=0;won=false;checkpoint=startingGround;hero.enabled=false;hero.transform.position=checkpoint;hero.enabled=true;velocity=move=Vector3.zero;health=energy=100;yaw=0;Save();}intro=true;introPage=0;introTimer=0;menu=true;started=false;Time.timeScale=0;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;} void IntroTick(){introTimer+=Time.unscaledDeltaTime;if(Input.GetKeyDown(KeyCode.Escape)){FinishStory();return;}if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return)||introTimer>9)NextPanel();}
 void NextPanel(){introPage++;introTimer=0;if(introPage>=4)FinishStory();}
 void FinishStory(){intro=false;menu=false;started=true;Time.timeScale=1;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;Say("Reactiva los tres rel�s y recupera el Coraz�n de Aurora.");}
 void Skin(){heading=new GUIStyle(GUI.skin.label){fontSize=52,fontStyle=FontStyle.Bold,wordWrap=true};heading.normal.textColor=white;body=new GUIStyle(GUI.skin.label){fontSize=22,wordWrap=true};body.normal.textColor=white;small=new GUIStyle(body){fontSize=16};button=new GUIStyle(GUI.skin.button){fontSize=23,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(22,12,8,8)};}
 void RectColor(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
 void Picture(Rect r,int panel){if(!comic)return;int col=panel%2,row=panel/2;GUI.DrawTextureWithTexCoords(r,comic,new Rect(col*.5f,1-(row+1)*.5f,.5f,.5f));}
 void OnGUI(){Skin();float scale=Mathf.Min(Screen.width/1600f,Screen.height/900f);GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,Vector3.one*scale);float w=Screen.width/scale,h=Screen.height/scale;
 if(intro){RectColor(new Rect(0,0,w,h),Color.black);float aspect=comic?(comic.width*.5f)/(comic.height*.5f):1.78f;float iw=Mathf.Min(w,h*aspect);Picture(new Rect((w-iw)/2,0,iw,iw/aspect),introPage);RectColor(new Rect(0,h-210,w,210),new Color(.015f,.035f,.065f,.96f));string[] titles={"AURORA VIV�A DE LA LUZ","ENTONCES LLEG� N�MESIS","UN GUANTELETE. UNA OPORTUNIDAD.","EL CORAZ�N A�N PUEDE LATIR"};string[] lines={"El sol, el viento y el agua manten�an unidas las ciudades del cielo.","La inteligencia rebelde absorbi� la red. Los puentes se apagaron y las islas quedaron aisladas.","Entre las ruinas, Henrick encontr� un dispositivo capaz de devolver la energ�a a Aurora.","Activa los tres rel�s. Desactiva al Guardi�n. Devuelve la luz a tu ciudad."};GUI.Label(new Rect(65,h-190,w-130,60),titles[Mathf.Clamp(introPage,0,3)],heading);GUI.Label(new Rect(65,h-120,w-450,70),lines[Mathf.Clamp(introPage,0,3)],body);GUI.Label(new Rect(65,h-40,900,30),"CAP�TULO "+(introPage+1)+" / 4     ESPACIO: continuar     ESC: omitir",small);if(GUI.Button(new Rect(w-300,h-100,240,60),introPage==3?"COMENZAR  >":"CONTINUAR  >",button))NextPanel();return;}
 if(won){
     if(comic) Picture(new Rect(0,0,w,h),3);
     RectColor(new Rect(0,0,w,h),new Color(.015f,.035f,.065f,.76f));
     float x=(w-700f)*.5f, y=(h-320f)*.5f;
     RectColor(new Rect(x,y,700,320),navy);
     RectColor(new Rect(x,y,700,5),gold);
     GUI.Label(new Rect(x+40,y+30,620,75),"�VICTORIA!",heading);
     GUI.Label(new Rect(x+40,y+115,620,90),"Restauraste los tres rel�s, derrotaste al Guardi�n y devolviste la energ�a a Ciudad Aurora.",body);
     if(GUI.Button(new Rect(x+40,y+220,360,60),"VOLVER A JUGAR",button)) StartNewGame();
     return;
 }
 if(menu){if(comic){Picture(new Rect(0,0,w,h),won?3:0);RectColor(new Rect(0,0,w,h),new Color(.01f,.035f,.07f,.28f));}RectColor(new Rect(0,0,650,h),new Color(.015f,.035f,.065f,.94f));RectColor(new Rect(65,70,70,5),gold);GUI.Label(new Rect(65,95,520,150),won?"AURORA\nVUELVE A LATIR":"HENRICK\nMAN",heading);GUI.Label(new Rect(68,255,520,60),"EL CORAZ�N DE AURORA",body);GUI.Label(new Rect(68,310,510,55),won?"La ciudad recupera su energ�a.":"Una aventura entre el sol, el viento y el agua.",small);
 if(credits){GUI.Label(new Rect(65,390,510,220),"Personaje: Zhongli, por Little Cammie\nSketchfab � CC BY 4.0\nAnimaciones: Adobe Mixamo\nIlustraci�n de introducci�n: generada con IA\nProyecto acad�mico Henrick Man � ODS 7",body);if(GUI.Button(new Rect(65,680,500,55),"<  VOLVER",button))credits=false;}
 else if(options){GUI.Label(new Rect(65,380,500,35),"CALIDAD GR�FICA",body);if(GUI.Button(new Rect(65,425,500,50),"ALTA  /  SOMBRAS",button)){QualitySettings.shadows=ShadowQuality.All;QualitySettings.antiAliasing=4;}if(GUI.Button(new Rect(65,485,500,50),"RENDIMIENTO  /  SIN SOMBRAS",button)){QualitySettings.shadows=ShadowQuality.Disable;QualitySettings.antiAliasing=0;}if(GUI.Button(new Rect(65,545,500,50),"L�MITE: "+Application.targetFrameRate+" FPS",button))Application.targetFrameRate=Application.targetFrameRate==60?120:60;GUI.Label(new Rect(65,610,520,65),"DLSS: no disponible en este renderizador.\nEl l�mite de FPS no garantiza el rendimiento.",small);if(GUI.Button(new Rect(65,710,500,55),"<  VOLVER",button))options=false;}
 else{if(GUI.Button(new Rect(65,395,500,60),started&&!won?"REANUDAR  >":"JUGAR AHORA  >",button)){if(started&&!won){menu=false;Time.timeScale=1;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}else StartNewGame();}if(GUI.Button(new Rect(65,465,500,55),"CONTINUAR CHECKPOINT",button)){Load();won=false;menu=false;started=true;Time.timeScale=1;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}if(GUI.Button(new Rect(65,530,500,55),"OPCIONES",button))options=true;if(GUI.Button(new Rect(65,595,500,55),"VER LA INTRODUCCI�N",button))BeginStory(true);if(GUI.Button(new Rect(65,660,500,55),"CR�DITOS",button))credits=true;if(GUI.Button(new Rect(65,725,500,55),"SALIR",button))Application.Quit();}GUI.Label(new Rect(65,h-40,570,30),"CIUDAD AURORA  /  ODS 7  /  PROTOTIPO JUGABLE",small);return;}
 DrawGameplayHud(w,h);}
}



