using UnityEngine;

public class Map2Effects : MonoBehaviour
{
    public float speed = 3f;
    public float magmaBubble = 0.05f;

    Transform[] children;
    Vector3[] baseScale;

    void Start()
    {
        int count = transform.childCount;
        children = new Transform[count];
        baseScale = new Vector3[count];

        for (int i = 0; i < count; i++)
        {
            children[i] = transform.GetChild(i);
            baseScale[i] = children[i].localScale;

            // 분화구: 위로 피어오르는 연기 생성
            if (children[i].name.Contains("Volcano"))
                AddSmoke(children[i]);
        }
    }

    void Update()
    {
        for (int i = 0; i < children.Length; i++)
        {
            Transform t = children[i];
            if (t == null) continue;

            // 마그마: 가로/세로가 번갈아 부풀며 보글보글 연출
            if (t.name.Contains("Magma") || t.name.Contains("Lava"))
            {
                float w = Mathf.Sin(Time.time * speed + i) * magmaBubble;
                t.localScale = new Vector3(baseScale[i].x * (1f + w), baseScale[i].y * (1f - w), baseScale[i].z);
            }
        }
    }

    void AddSmoke(Transform parent)
    {
        var go = new GameObject("Smoke");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, 0.35f, 0f);

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 1.5f;
        main.startSpeed = 0.45f;
        main.startSize = 0.25f;
        main.startColor = new Color(0.75f, 0.75f, 0.75f, 0.6f);

        var emission = ps.emission;
        emission.rateOverTime = 4f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 15f;
        shape.radius = 0.08f;
        shape.rotation = new Vector3(-90f, 0f, 0f);

        var sr = ps.GetComponent<ParticleSystemRenderer>();
        sr.material = new Material(Shader.Find("Sprites/Default"));
        sr.sortingOrder = 6;
    }
}
