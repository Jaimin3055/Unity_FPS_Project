using UnityEngine;

public class BloodPoolGrow : MonoBehaviour
{
    public float growDuration = 4f;       // Kitni der mein pool poora phail jaye
    public Vector3 targetScale = new Vector3(1.5f, 1.5f, 1.5f); // Final size

    private Vector3 startScale = Vector3.zero;
    private float timer = 0f;

    void Start()
    {
        transform.localScale = startScale; // Shuru mein bilkul chhota (invisible jaisa)
    }

    void Update()
    {
        if (timer < growDuration)
        {
            timer += Time.deltaTime;
            float t = timer / growDuration;
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            // Dheere dheere size 0 se targetScale tak badhega
        }
    }
}