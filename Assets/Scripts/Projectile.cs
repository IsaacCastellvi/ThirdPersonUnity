using UnityEngine;
using UnityEngine.Pool;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    public float disappearTime = 5f;
    public Vector3 forceMin = new Vector3(-1, -1, 50);
    public Vector3 forceMax = new Vector3(1, 1, 100);
    public LayerMask layers;
    public float collisionForceMultiplier = 2f;
    public float radius = .1f;
    [HideInInspector]
    public Rigidbody rb;

    #region pooling
    private ObjectPool<Projectile> OwnerPool;
    public void SetPool(ObjectPool<Projectile> op) => OwnerPool = op;
    private float releaseTime;
    private bool released = true;

    #endregion

    [SerializeField] private GameObject BulletHole;


    Vector3 lastPos;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary> 
    private void Awake() => rb = GetComponent<Rigidbody>();
    public void Launch(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddRelativeForce(new Vector3(Random.Range(forceMin.x, forceMax.x), Random.Range(forceMin.y, forceMax.y), Random.Range(forceMin.z, forceMax.z)));
        lastPos = transform.position;



        lastPos = transform.position;
        releaseTime = Time.time + disappearTime;
        released = false;
    }

    private void FixedUpdate()
    {
        if (released) return;
        if (Time.time >= releaseTime)
        {
            Release();
            return;
        }
        Vector3 dir = transform.position - lastPos;

        //Debug.DrawRay(lastPos, dir, Color.blue, disappearTime);

        RaycastHit hit;

        if (Physics.SphereCast(lastPos, radius, dir, out hit, dir.magnitude, layers))
        {
            Hitted(hit);
        }

        lastPos = transform.position;
    }

    void Hitted(RaycastHit hit)
    {

        if (hit.rigidbody)
        {
            hit.rigidbody.AddForceAtPosition(rb.linearVelocity * rb.mass * collisionForceMultiplier, this.transform.position);
        }
        Release();

        Vector3 spawnPosition = hit.point + hit.normal * 0.0001f;
        Quaternion spawnRotation = Quaternion.LookRotation(hit.normal);
        Instantiate(BulletHole, spawnPosition, spawnRotation);

    }


    private void Release()
    {
        if (released) return; 
        released = true;
        OwnerPool.Release(this);
    }
}
