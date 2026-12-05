using UnityEngine;

public partial class AuroraGame
{
    static readonly string[] AuroraPowerNames = { "SOLAR", "E�LICO", "HIDR�ULICO" };
    static readonly Color HealthColor = new Color(0.95f, 0.28f, 0.25f);
    static readonly Color EnergyColor = new Color(0.12f, 0.82f, 1f);

    void DrawMeter(Rect rect, float value, Color fill)
    {
        RectColor(rect, new Color(.17f,.25f,.30f,.98f));
        float width = Mathf.Max(0f, (rect.width - 4f) * Mathf.Clamp01(value));
        if (width > 0f)
            RectColor(new Rect(rect.x + 2f, rect.y + 2f, width, rect.height - 4f), fill);
        for (int i=1; i<4; i++)
            RectColor(new Rect(rect.x+rect.width*i/4f,rect.y+2,2,rect.height-4),new Color(0,0,0,.30f));
    }

    string CurrentObjective()
    {
        if (hero == null || nodes.Count == 0)
            return "RESTAURA LOS TRES REL�S";

        for (int i = 0; i < nodes.Count; i++)
        {
            GameObject node = nodes[i];
            if (node == null)
                continue;

            Renderer nodeRenderer = node.GetComponent<Renderer>();
            if (nodeRenderer == null || nodeRenderer.sharedMaterial == Mat(cyan))
                continue;

            string affinity = AuroraPowerNames[Mathf.Clamp(i, 0, AuroraPowerNames.Length - 1)];
            if (Vector3.Distance(hero.transform.position, node.transform.position) < 4f)
                return power == i
                    ? "PULSA E PARA ACTIVAR EL REL�"
                    : "PULSA Q PARA CAMBIAR A " + affinity;

            return "SIGUIENTE: REL� " + (i + 1) + " � " + affinity;
        }

        Drone guardian = drones.Find(d => d.g != null && d.boss && d.hp > 0f);
        float coreDistance = Vector3.Distance(hero.transform.position, core.position);
        if (guardian != null)
            return coreDistance < 30f ? "DERROTA AL GUARDI�N" : "AVANZA AL SANTUARIO";

        return coreDistance < 8f
            ? "PULSA E PARA RESTAURAR EL N�CLEO"
            : "LLEGA AL CORAZ�N DE AURORA";
    }

    bool showControls;

    void HudPanel(Rect rect, Color accent)
    {
        RectColor(new Rect(rect.x + 2, rect.y + 3, rect.width, rect.height), new Color(0,0,0,.32f));
        RectColor(rect, new Color(.025f,.063f,.10f,.94f));
        RectColor(new Rect(rect.x, rect.y, 4, rect.height), accent);
    }

    void ResourceStrip(float x, float y, string label, float amount, Color color)
    {
        GUI.Label(new Rect(x,y,105,26), label, small);
        GUI.Label(new Rect(x+108,y,45,26), Mathf.CeilToInt(Mathf.Clamp(amount,0,100)).ToString(), small);
        DrawMeter(new Rect(x,y+26,145,13), amount/100f, color);
    }

    void DrawGameplayHud(float width, float height)
    {
        HudPanel(new Rect(24,24,382,78), cyan);
        GUI.Label(new Rect(43,30,350,33), "Restaurar el coraz�n", body);
        GUI.Label(new Rect(44,66,255,28), "Rel�s   " + panels + " / 3", small);
        for (int i = 0; i < nodes.Count; i++)
        {
            bool active = nodes[i] && nodes[i].GetComponent<Renderer>().sharedMaterial == Mat(cyan);
            RectColor(new Rect(175+i*65,76,54,5), active ? cyan : new Color(.25f,.36f,.42f));
        }

        HudPanel(new Rect(width-446,24,422,78), gold);
        GUI.Label(new Rect(width-427,29,400,24), "OBJETIVO", small);
        GUI.Label(new Rect(width-427,54,398,46), CurrentObjective(), body);

        HudPanel(new Rect(24,height-111,505,86), EnergyColor);
        GUI.Label(new Rect(42,height-107,465,28), "PODER  /  " + AuroraPowerNames[Mathf.Clamp(power,0,2)], small);
        ResourceStrip(42,height-76,"VIDA",health,HealthColor);
        ResourceStrip(205,height-76,"ENERG�A",energy,EnergyColor);
        ResourceStrip(368,height-76,"AURORA %",charge,gold);

        Drone guardian = drones.Find(d => d.g && d.boss && d.hp > 0f);
        if (guardian != null && hero && Vector3.Distance(hero.transform.position, guardian.g.transform.position) < 28f)
        {
            float x = (width-470)/2;
            HudPanel(new Rect(x,24,470,78), gold);
            GUI.Label(new Rect(x+19,29,340,30), "Guardi�n de N�mesis", body);
            GUI.Label(new Rect(x+398,34,65,23), Mathf.CeilToInt(100f*guardian.hp/220f)+"%", small);
            DrawMeter(new Rect(x+19,65,432,18), guardian.hp/220f, gold);
        }

        if (Time.unscaledTime < messageUntil)
        {
            float x=(width-550)*.5f;
            HudPanel(new Rect(x,height-177,550,60), gold);
            GUI.Label(new Rect(x+18,height-169,520,52),message,body);
        }
        if (showControls)
        {
            HudPanel(new Rect(width-451,height-170,427,144),cyan);
            GUI.Label(new Rect(width-431,height-162,399,125),
                "WASD  Mover     �     Rat�n  C�mara\nEspacio  Saltar     �     Shift  Correr     �     C  Esquivar\nClic izq.  Atacar     �     Clic der.  Habilidad\nQ  Poder     �     E  Activar     �     R  Aurora",small);
        }
        GUI.Label(new Rect(width-233,height-50,215,26), "H  Controles     �     Esc  Pausa",small);
    }
}
