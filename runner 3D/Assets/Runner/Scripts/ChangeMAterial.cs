using UnityEngine;

public class ChangeMAterial : MonoBehaviour
{
    public Color altColor = Color.white;
    public Renderer rend;
    public Texture[] Textures;
    private int currentTexture = 0;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = altColor;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) altColor.r += 0.1f;
        if (Input.GetKeyDown(KeyCode.G)) altColor.g += 0.1f;
        if (Input.GetKeyDown(KeyCode.B)) altColor.b += 0.1f;
        if (Input.GetKeyDown(KeyCode.A)) altColor.a += 0.1f;
        rend.material.color = altColor;

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (Textures.Length == 0) return;
            currentTexture = (currentTexture + 1) % Textures.Length;
            rend.material.mainTexture = Textures[currentTexture];
        }
    }
}