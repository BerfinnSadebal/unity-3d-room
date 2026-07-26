using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // Hangi sahneye geçeceğimizi Inspector'da belirleyeceğiz.
    // Lütfen buraya "5_TopDown_2D_Scene 1" yazın.
    [Tooltip("Geçiş yapılacak hedef sahnenin adını tam olarak girin.")]
    public string targetSceneName = "5_TopDown_2D_Scene 1"; 

    // Çarpışmayı dinler. Sadece kedi nesnesi "Is Trigger" olduğu için çalışır.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Çarpan nesnenin etiketi "Player" mı diye kontrol et.
        // Robot süpürgenin etiketi "Player" olmalı.
        if (other.CompareTag("Player"))
        {
            Debug.Log("Çarpışma algılandı! Sahneye geçiliyor: " + targetSceneName);
            
            // Sahne ismine göre yükleme yap.
            SceneManager.LoadScene(targetSceneName);
        }
        else
        {
            // Eğer bir nesne çarptı ama bu "Player" değilse, konsolda göster.
            Debug.Log("Kediye çarpan nesne Player değil: " + other.tag);
        }
    }
}