using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanonController : MonoBehaviour
{
    public float ShootTime;
    public float MaxShootStrength;
    public float MaxDistance;
    public int TrajectoryFrames = 50;

    public DirectionalController controller;

    public GameObject ProjectilePrefab { get; set; }
    public ShooterController ShooterController { get; set; }

    private Vector3 mouse;
    private float prevShot;
    private CanonProjectileController projectileController;
    private LineRenderer lineRenderer;



    void Start()
    {
        prevShot = Time.time-ShootTime;
        mouse = new Vector3(Screen.width / 2, Screen.height / 2, 0);

        projectileController = ProjectilePrefab.GetComponent<CanonProjectileController>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = TrajectoryFrames;
        lineRenderer.enabled = false;
    }

    void Update()
    {
        /*if (Input.GetMouseButton(0)) mouse = Input.mousePosition;

        //rotate the canon correctly
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, 0));
        Vector3 forward = mouseWorld - transform.position;
        transform.rotation = Quaternion.LookRotation(Vector3.forward, forward);
        ShooterController.Target.position = new Vector3(mouseWorld.x, mouseWorld.y);*/

        transform.rotation = Quaternion.LookRotation(Vector3.forward, controller.Direction);

        PlotLine();

        if (prevShot + ShootTime <= Time.time)
        {
            //shoot a projectile
            Rigidbody2D rb = Instantiate(ProjectilePrefab, transform.position, transform.rotation).GetComponent<Rigidbody2D>();
            rb.gameObject.GetComponent<CanonProjectileController>().Velocity = (transform.rotation * Vector2.up * MaxShootStrength);
            rb.gameObject.GetComponent<CanonProjectileController>().ShooterController = ShooterController;

            prevShot = Time.time;
        }
    }

    private void PlotLine()
    {
        lineRenderer.enabled = true;

        Vector2 position = transform.position;
        Vector2 velocity = transform.rotation * Vector2.up * MaxShootStrength;

        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.positionCount = TrajectoryFrames;
        for (int i = 1; i < TrajectoryFrames; ++i)
        {
            velocity *= (1.0f - Time.fixedDeltaTime * projectileController.Drag); // drag
            velocity += Physics2D.gravity * projectileController.GravityScale * Time.fixedDeltaTime; // gravity
            position += velocity * Time.fixedDeltaTime; // move point

            if (ShooterController.PointBelowTerrain(position))
            {
                lineRenderer.positionCount = i;
                return;
            }

            // Plot the predicted point visually
            lineRenderer.SetPosition(i, position);
        }
    }
}
