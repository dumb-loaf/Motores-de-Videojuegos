using Unity.VisualScripting;
using UnityEngine;

public class Testscript : MonoBehaviour
{
    public int numero = 9;
    public float conComa = 5.4f;
    public double grandote = 99999999999999;
    bool tf;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Holaaaa");
        float bum = numero / conComa;
        Debug.Log(bum);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
