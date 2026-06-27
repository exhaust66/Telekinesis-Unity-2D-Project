using System.Collections.Generic;
using UnityEngine;

public class Telepathy : MonoBehaviour
{
    [Header("Telekenesis Settings")]
    public float liftHeight = 2f;
    public float liftSpeed = 1.0f;
    public float liftRange = 5f;

    public float movingObjectSpeed = 2f;
    public LayerMask liftableObjectLayer;

    private bool powerModeOn = false;
    private bool lifting = false;
    private bool controlOn = false;


    private List<Rigidbody2D> grabbedBodies = new List<Rigidbody2D>();
    private Dictionary<Rigidbody2D, Vector2> originalPositions = new Dictionary<Rigidbody2D, Vector2>();


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (!powerModeOn)
            {
                Grab();
                powerModeOn = true;
            }
            else
            {
                Release();
                powerModeOn = false;
            }
        }
        if (lifting && grabbedBodies.Count > 0 && !controlOn)
        {
            Lift();
            releaseOutOfRange();
        }
        if (grabbedBodies.Count > 0 && Input.GetKeyDown(KeyCode.C))
        {
            controlOn = !controlOn;
        }
            if (controlOn && grabbedBodies.Count>0)
        {
            moveObjectOnAir();

        }
    }
    private void moveObjectOnAir()
    {
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        foreach(Rigidbody2D body in grabbedBodies)
        {
            body.MovePosition(Vector2.MoveTowards(body.position, mouseWorldPos, movingObjectSpeed * Time.deltaTime));
        }
    }
    private void Grab()
    {
        Collider2D[] grabbedObjects = Physics2D.OverlapCircleAll(transform.position, liftRange, liftableObjectLayer);

        foreach(Collider2D grabbedObject in grabbedObjects)
        {
            if (grabbedObject != null && grabbedObject.attachedRigidbody != null)
            {
                Rigidbody2D grabbedBody = grabbedObject.attachedRigidbody;
                grabbedBody.gravityScale = 0f;
                if (!grabbedBodies.Contains(grabbedBody))
                {
                    grabbedBodies.Add(grabbedBody);
                    originalPositions[grabbedBody] = grabbedBody.position;
                }
            }
        }
        lifting = grabbedBodies.Count > 0;
    }
    private void Lift()
    {
        foreach(Rigidbody2D rb in grabbedBodies) {
            Vector2 targetPos = new Vector2(rb.position.x,transform.position.y) + Vector2.up * liftHeight;
            rb.MovePosition(Vector2.MoveTowards(rb.position, targetPos, liftSpeed * Time.deltaTime));

        }
    }
    private void releaseOutOfRange()
    {
        for (int i = grabbedBodies.Count - 1; i >= 0; i --) 
            {
                Rigidbody2D rb = grabbedBodies[i];
                if (Vector2.Distance(rb.position, transform.position) > liftRange)
                {
                    rb.gravityScale = 1f;
                    grabbedBodies.RemoveAt(i);
                    originalPositions.Remove(rb);
                }
            }
        
    }

    private void Release()
    {
        foreach(Rigidbody2D rb in grabbedBodies)
        {
            rb.gravityScale = 1f;
        }
        grabbedBodies.Clear();
        originalPositions.Clear();
        lifting = false;
        
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, liftRange);
    }


}
