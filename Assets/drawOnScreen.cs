using CodeMonkey.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class drawOnScreen : MonoBehaviour
{

    private Mesh mesh;
    private Vector3 lastMousePosition;
    [SerializeField] Transform circle1;
    [SerializeField] Transform circle2;
    public bool started = false;

    public float height = 0, width =0;

    [SerializeField] Material M1, M2, M3;
    private void Awake()
    {


    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {
            mesh = new Mesh();

            Vector3[] vertices = new Vector3[4];
            Vector2[] uv = new Vector2[4];
            int[] triangles = new int[6];
            vertices[0] = GetMouseInput2D();
            vertices[1] = GetMouseInput2D();
            vertices[2] = GetMouseInput2D();
            vertices[3] = GetMouseInput2D();

            uv[0] = Vector2.zero;
            uv[1] = Vector2.zero;
            uv[2] = Vector2.zero;
            uv[3] = Vector2.zero;


            triangles[0] = 0;
            triangles[1] = 3;
            triangles[2] = 1;

            triangles[3] = 1;
            triangles[4] = 3;
            triangles[5] = 2;

            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.MarkDynamic();
            gameObject.GetComponent<MeshFilter>().mesh = mesh;
            GetComponent<MeshRenderer>().material = M1;

            lastMousePosition = GetMouseInput2D();
            started = true;


        }


       

        if (Input.GetMouseButton(0))
        {


            float minDistance = 0.1f;
            if (Vector3.Distance(UtilsClass.GetMouseWorldPosition(), lastMousePosition) > minDistance)
            {

                Vector3[] vertices = new Vector3[mesh.vertices.Length + 2];
                Vector2[] uv = new Vector2[mesh.uv.Length + 2];
                int[] triangles = new int[mesh.triangles.Length + 6];

                mesh.vertices.CopyTo(vertices, 0);
                mesh.uv.CopyTo(uv, 0);
                mesh.triangles.CopyTo(triangles, 0);

                int vindex = vertices.Length - 4;
                int vindex0 = vindex + 0;
                int vindex1 = vindex + 1;
                int vindex2 = vindex + 2;
                int vindex3 = vindex + 3;

                Vector3 forwardVector = (GetMouseInput2D() - lastMousePosition).normalized;
                Vector3 normal2D = new Vector3(0, 0, -1f);
                float lineThickness = 0.3f;
                Vector3 upVector = GetMouseInput2D() + Vector3.Cross(forwardVector, normal2D) * lineThickness;
                Vector3 DownVector = GetMouseInput2D() + Vector3.Cross(forwardVector, normal2D * -1f) * lineThickness;
                circle1.position = upVector;
                circle2.position = DownVector;
                width = Vector2.Distance(upVector, DownVector);
                height = Vector3.Distance(UtilsClass.GetMouseWorldPosition(), lastMousePosition);
                vertices[vindex2] = upVector;

                vertices[vindex3] = DownVector;



                uv[vindex2] = Vector2.zero;
                uv[vindex3] = Vector2.zero;

                int tindex = triangles.Length - 6;
                triangles[tindex + 0] = vindex0;
                triangles[tindex + 1] = vindex2;
                triangles[tindex + 2] = vindex1;

                triangles[tindex + 3] = vindex1;
                triangles[tindex + 4] = vindex2;
                triangles[tindex + 5] = vindex3;
                mesh.vertices = vertices;
                mesh.uv = uv;
                mesh.triangles = triangles;


                lastMousePosition = GetMouseInput2D();
            }

              

        }


        if (Input.GetMouseButtonUp(0) && started)
        {
            GameObject m = new GameObject();

            Mesh meshcopy = new Mesh();
            Vector3[] vertices = new Vector3[mesh.vertices.Length];
            Vector2[] uv = new Vector2[mesh.uv.Length ];
            int[] triangles = new int[mesh.triangles.Length ];


            mesh.vertices.CopyTo(vertices, 0);
            mesh.uv.CopyTo(uv, 0);
            mesh.triangles.CopyTo(triangles, 0);

            meshcopy.vertices = vertices;
            meshcopy.uv = uv;
            meshcopy.triangles = triangles;
            m.AddComponent<MeshFilter>().mesh = meshcopy;
            m.AddComponent<MeshRenderer>().material = M1;
            m.AddComponent<Rigidbody>().mass = 0.1f;
            m.AddComponent<MeshCollider>().convex = true;
            m.GetComponent<MeshCollider>().sharedMesh = meshcopy;
            
            started = false;





            GetComponent<MeshFilter>().mesh = null;
        }


    }

    private Vector3 GetMouseInput2D()
    {
        Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0f;
        return position;
    }
}
