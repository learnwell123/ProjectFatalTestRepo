using UnityEngine;

public class WindFieldVisual : MonoBehaviour
{
    [Header("视觉效果")]
    public ParticleSystem windParticles;
    public AudioClip windSound;
    public Material windFieldMaterial;

    private ParticleSystem currentParticles;
    private AudioSource audioSource;
    private Renderer fieldRenderer;

    public void Initialize(Vector3 size)
    {
        CreateVisualEffects(size);
    }

    void CreateVisualEffects(Vector3 size)
    {
        // 创建风场可视化
        GameObject visualObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visualObject.transform.SetParent(transform);
        visualObject.transform.localPosition = Vector3.zero;
        visualObject.transform.localScale = size;

        // 设置材质
        fieldRenderer = visualObject.GetComponent<Renderer>();
        if (windFieldMaterial != null)
        {
            fieldRenderer.material = windFieldMaterial;
        }
        else
        {
            // 创建默认半透明材质
            Material defaultMat = new Material(Shader.Find("Standard"));
            defaultMat.color = new Color(0.2f, 0.8f, 1f, 0.3f);
            defaultMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            defaultMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            defaultMat.SetInt("_ZWrite", 0);
            defaultMat.DisableKeyword("_ALPHATEST_ON");
            defaultMat.EnableKeyword("_ALPHABLEND_ON");
            defaultMat.renderQueue = 3000;
            fieldRenderer.material = defaultMat;
        }

        // 移除碰撞体（我们只需要触发器）
        Destroy(visualObject.GetComponent<Collider>());

        // 创建粒子效果
        if (windParticles != null)
        {
            currentParticles = Instantiate(windParticles, transform);
            currentParticles.transform.localPosition = Vector3.zero;
        }
        else
        {
            CreateDefaultParticles();
        }

        // 创建音效
        audioSource = gameObject.AddComponent<AudioSource>();
        if (windSound != null)
        {
            audioSource.clip = windSound;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    void CreateDefaultParticles()
    {
        GameObject particleObj = new GameObject("WindParticles");
        particleObj.transform.SetParent(transform);
        particleObj.transform.localPosition = Vector3.zero;

        currentParticles = particleObj.AddComponent<ParticleSystem>();
        var main = currentParticles.main;
        main.startSpeed = 5f;
        main.startLifetime = 2f;
        main.maxParticles = 100;

        var emission = currentParticles.emission;
        emission.rateOverTime = 50;

        var shape = currentParticles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = transform.localScale;
    }

    void Update()
    {
        // 动态效果：材质脉动
        if (fieldRenderer != null)
        {
            float pulse = Mathf.PingPong(Time.time, 1f);
            Color pulseColor = new Color(0.2f, 0.8f, 1f, 0.2f + pulse * 0.2f);
            fieldRenderer.material.color = pulseColor;
        }
    }
}
