using System.Collections.Generic;
using UnityEngine;

public class MapWindSway : MonoBehaviour
{
    public float swayAngle = 3.5f;     // 흔들리는 각도
    public float swaySpeed = 2.0f;     // 흔들리는 속도
    public float windmillSpeed = 60f;  // 풍차 날개 회전 속도

    struct SwayItem
    {
        public Transform target;
        public Quaternion baseRot;
        public float offset;
    }

    List<SwayItem> items = new List<SwayItem>();
    List<Transform> windmillBlades = new List<Transform>();

    void Start()
    {
        foreach (Transform child in transform)
        {
            // 풍차 날개는 회전 리스트에 등록
            if (child.name.Contains("WindmillBlades"))
            {
                windmillBlades.Add(child);
                continue;
            }

            // 돌, 나무, 풍차 몸통은 흔들림 제외
            if (child.name.Contains("Rock") || child.name.Contains("Tree") || child.name.Contains("Windmill")) continue;

            items.Add(new SwayItem
            {
                target = child,
                baseRot = child.localRotation,
                offset = Random.Range(0f, Mathf.PI * 2f)
            });
        }
    }

    void Update()
    {
        float t = Time.time * swaySpeed;
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].target == null) continue;

            float angle = Mathf.Sin(t + items[i].offset) * swayAngle;
            items[i].target.localRotation = items[i].baseRot * Quaternion.Euler(0f, 0f, angle);
        }

        for (int i = 0; i < windmillBlades.Count; i++)
        {
            if (windmillBlades[i] == null) continue;

            windmillBlades[i].Rotate(0f, 0f, -windmillSpeed * Time.deltaTime);
        }
    }
}
