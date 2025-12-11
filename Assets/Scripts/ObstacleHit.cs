using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WallsManager : MonoBehaviour
{
    Rigidbody rb;
    int hitCount = 0;
    Vector3 playerStartPos;
    [SerializeField] float hitCooldown = 0.15f;
    float lastHitTime = -999f;

    [SerializeField] float resetGrace = 0.3f;
    float ignoreHitsUntil = -999f;
    Dictionary<MeshRenderer, Color[]> originalColors = new Dictionary<MeshRenderer, Color[]>();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerStartPos = player.transform.position;
        else Debug.LogWarning("Player object with tag 'Player' not found!");
        foreach (var mr in GetComponentsInChildren<MeshRenderer>())
        {
            var sharedMats = mr.sharedMaterials; 
            var cols = new Color[sharedMats.Length];
            for (int i = 0; i < sharedMats.Length; i++)
            {
                cols[i] = sharedMats[i] != null && sharedMats[i].HasProperty("_Color")
                    ? sharedMats[i].color
                    : Color.white;
            }
            originalColors[mr] = cols;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (Time.time < ignoreHitsUntil) return;
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;
        var hitChild = collision.GetContact(0).thisCollider?.gameObject;
        if (!hitChild) return;

        var mr = hitChild.GetComponent<MeshRenderer>() ?? hitChild.GetComponentInChildren<MeshRenderer>();
        if (mr != null)
        {
            var mats = mr.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] != null && mats[i].HasProperty("_Color"))
                    mats[i].color = Color.red;
            }
        }
        hitChild.tag = "Hit";
        hitCount++;
        Debug.Log($"Player hit count: {hitCount}");

        if (hitCount >= 3)
        {
            ResetPlayerPosition(collision.gameObject);
        }
    }

    void ResetPlayerPosition(GameObject player)
    {
        var prb = player.GetComponent<Rigidbody>();
        if (prb)
        {
            prb.velocity = Vector3.zero;
            prb.angularVelocity = Vector3.zero;
        }
        player.transform.position = playerStartPos;
        hitCount = 0;
        ignoreHitsUntil = Time.time + resetGrace;
        lastHitTime = Time.time;
        Debug.Log("Player returned to start position after 3 hits.");
        foreach (var kv in originalColors)
        {
            var mr = kv.Key;
            if (!mr) continue;

            var original = kv.Value;               
            var mats = mr.materials;               
            int count = Mathf.Min(mats.Length, original.Length);
            for (int i = 0; i < count; i++)
            {
                if (mats[i] != null && mats[i].HasProperty("_Color"))
                    mats[i].color = original[i];
            }
        }
        foreach (Transform child in transform)
        {
            if (child.CompareTag("Hit")) child.tag = "Untagged";
        }
    }
}
