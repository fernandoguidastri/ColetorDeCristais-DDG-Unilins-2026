using UnityEngine;

/// <summary>
/// Desenha no chão o cone de visão de um inimigo (leque semitransparente).
/// A cada quadro lança alguns raios: onde há parede ou porta, o cone é cortado, então o jogador
/// vê exatamente a área que o inimigo enxerga. A cor segue o estado do inimigo (EnemyBase.SetState).
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VisionCone : MonoBehaviour
{
    public float range = 9f;
    public float angle = 60f;
    public int rays = 24;
    public float eyeHeight = 1f;

    Mesh mesh;
    Vector3[] verts;
    MeshRenderer rend;
    MaterialPropertyBlock block;
    readonly RaycastHit[] hits = new RaycastHit[8];

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    void Awake()
    {
        rend = GetComponent<MeshRenderer>();
        block = new MaterialPropertyBlock();

        mesh = new Mesh();
        mesh.name = "VisionCone";
        mesh.MarkDynamic();
        verts = new Vector3[rays + 2];
        int[] tris = new int[rays * 3];
        for (int i = 0; i < rays; i++)
        {
            tris[i * 3] = 0;
            tris[i * 3 + 1] = i + 1;
            tris[i * 3 + 2] = i + 2;
        }
        mesh.vertices = verts;
        mesh.triangles = tris;
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void OnDestroy()
    {
        if (mesh != null) Destroy(mesh);
    }

    /// <summary>Cor do cone (o alfa vem do material: o cone fica sempre discreto).</summary>
    public void SetColor(Color c)
    {
        if (rend == null) return;
        Color baseColor = rend.sharedMaterial.GetColor(BaseColorId);
        c.a = baseColor.a;
        block.SetColor(BaseColorId, c);
        rend.SetPropertyBlock(block);
    }

    void LateUpdate()
    {
        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        verts[0] = Vector3.zero;
        for (int i = 0; i <= rays; i++)
        {
            float a = -angle * 0.5f + angle * i / rays;
            Vector3 localDir = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            Vector3 worldDir = transform.rotation * localDir;
            verts[i + 1] = localDir * Distance(origin, worldDir);
        }
        mesh.vertices = verts;
        mesh.RecalculateBounds();
    }

    /// <summary>Distância até a primeira parede (ignora o jogador e gatilhos).</summary>
    float Distance(Vector3 origin, Vector3 dir)
    {
        int n = Physics.RaycastNonAlloc(origin, dir, hits, range, ~0, QueryTriggerInteraction.Ignore);
        float best = range;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].collider.CompareTag("Player")) continue;
            if (hits[i].distance < best) best = hits[i].distance;
        }
        return best;
    }
}
