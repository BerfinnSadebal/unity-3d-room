using System.Runtime.CompilerServices;
using UnityEngine; // Bu, Unity'nin temel işlevleri için gereklidir

// Collectible isimli bileşen
public class Collectible : MonoBehaviour
{
    public float rotationSpeed;
    public GameObject onCollectEffect;
    // Start, bileşen ilk kez aktif olduğunda çalışır.
    void Start()
    {
        // Şu an boş, ancak başlangıç ayarları buraya eklenebilir.
    }

    // Update, her karede bir kez çalışır.
    void Update()
    {
        // Objenin Y ekseninde (dikey eksen) her karede 1 birim dönmesini sağlar.
        // Zamanla dönme hızı Y ekseni etrafında sabittir.
        transform.Rotate(0, rotationSpeed , 0); 
    }
    
   private void OnTriggerEnter(Collider other)
{
        if(other.CompareTag("Player"))
        {
            //Destroy the collectible
   Destroy(gameObject);
   //Instantiate the particle effect
   Instantiate(onCollectEffect, transform.position, transform.rotation);
        }
   

}
}