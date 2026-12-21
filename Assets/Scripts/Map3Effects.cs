using UnityEngine;

public class Map3Effects : MonoBehaviour
{
   
    public float seaweedAngle = 4f;
    public float seaweedSpeed = 1.8f;

    
    public float bubbleSpeed = 0.6f;
    public float bubbleRiseHeight = 0.8f;

    
    public float pearlSpeed = 2.0f;
    public float pearlHeight = 0.08f;

    Transform[] children;
    SpriteRenderer[] renderers;
    Vector3[] basePos;
    Quaternion[] baseRot;
    float[] offsets;

    void Start()
    {
        int count = transform.childCount;
        children = new Transform[count];
        renderers = new SpriteRenderer[count];
        basePos = new Vector3[count];
        baseRot = new Quaternion[count];
        offsets = new float[count];

        for (int i = 0; i < count; i++)
        {
            children[i] = transform.GetChild(i);
            renderers[i] = children[i].GetComponent<SpriteRenderer>();
            basePos[i] = children[i].localPosition;
            baseRot[i] = children[i].localRotation;
            offsets[i] = Random.Range(0f, Mathf.PI * 2f);
        }
    }

    void Update()
    {
        for (int i = 0; i < children.Length; i++)
        {
            Transform t = children[i];
            if (t == null) continue;

            string n = t.name;

            
            if (n.Contains("Seaweed") || n.Contains("Kelp") || n.Contains("Weed") || n.Contains("Grass"))
            {
                float angle = Mathf.Sin(Time.time * seaweedSpeed + offsets[i]) * seaweedAngle;
                t.localRotation = baseRot[i] * Quaternion.Euler(0f, 0f, angle);
            }
           
            else if (n.Contains("Bubble"))
            {
                float progress = Mathf.Repeat(Time.time * bubbleSpeed + offsets[i], 1f);
                float swayX = Mathf.Sin(Time.time * 2.5f + offsets[i]) * 0.05f;
                t.localPosition = basePos[i] + new Vector3(swayX, progress * bubbleRiseHeight, 0f);

                if (renderers[i] != null)
                {
                    Color c = renderers[i].color;
                    c.a = Mathf.Sin(progress * Mathf.PI); 
                    renderers[i].color = c;
                }
            }
            
            else if (n.Contains("Pearl") || n.Contains("Shell") || n.Contains("Clam"))
            {
                float y = Mathf.Sin(Time.time * pearlSpeed + offsets[i]) * pearlHeight;
                t.localPosition = basePos[i] + new Vector3(0f, y, 0f);
            }
        }
    }
}
