using UnityEngine;
using UnityEngine.AI;
using System.Linq; // LINQ kütüphanesi (nesneleri sıralamak için)

public class SimpleAgentController : MonoBehaviour
{
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        FindNextTarget(); // Başlangıçta ilk hedefi bul
    }

    void FindNextTarget()
    {
        // Sahnede 'Collectible' etiketli tüm aktif nesneleri bul
        GameObject[] collectibles = GameObject.FindGameObjectsWithTag("Collectible");

        if (collectibles.Length > 0)
        {
            // Bulunan nesneler arasından karakterimize EN YAKIN olanı seç
            GameObject nearestCollectible = collectibles
                .OrderBy(c => Vector3.Distance(transform.position, c.transform.position))
                .FirstOrDefault();

            if (nearestCollectible != null)
            {
                // En yakın hedefe gitme komutunu ver
                agent.SetDestination(nearestCollectible.transform.position);
                agent.isStopped = false;
                Debug.Log($"Karakter yeni hedefe doğru yola çıktı: {nearestCollectible.name}");
            }
        }
        else
        {
            Debug.Log("Sahnede toplanacak başka Collectible kalmadı.");
            if (agent != null)
            {
                agent.isStopped = true; // Tüm hedefler bitince karakteri durdur
            }
        }
    }

    // Karakter, bir trigger'a (Collectible) çarptığında çalışır
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Collectible"))
        {
            Debug.Log($"Nesne başarıyla toplandı: {other.gameObject.name}");
            
            // 1. Nesneyi sahnede etkisiz hale getir
            other.gameObject.SetActive(false);

            // 2. Yeni hedefi bulma fonksiyonunu çağır
            FindNextTarget();
        }
    }
}