using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallController : MonoBehaviour
{
    private bool scored = false;
    private float despawnDelay = 0.15f; // small delay to let visual settle

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (scored) return;

        BucketController bucket = collision.GetComponent<BucketController>();
        if (bucket != null)
        {
            scored = true;
            float points = GameManager.Instance.baseValue * bucket.multiplier;
            // rounding policy: round to nearest integer for awarding
            float awarded = Mathf.Round(points);
            GameManager.Instance.AddPoints(awarded);

            // show popup via UIController
            UIController.Instance?.SpawnScorePopup(transform.position, awarded);

            // despawn after short delay
            Destroy(gameObject, despawnDelay);
        }
    }

    // safety: if ball gets stuck or out of bounds, destroy after timeout
    private float lifeTimer = 0f;
    private float lifeLimit = 20f;

    private void Update()
    {
        lifeTimer += Time.deltaTime;
        if (lifeTimer > lifeLimit) Destroy(gameObject);
    }
}