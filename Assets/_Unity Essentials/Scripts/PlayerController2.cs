using UnityEngine;

public class PlayerController2 : MonoBehaviour
{
    // Hız ve dönüş ayarları (Inspector'da bu değerleri kontrol edin)
    public float speed = 3.5f;             // Karakterin yürüme hızı
    public float rotationSpeed = 15.0f;    // Yumuşak dönüş hızı (önceki sorunu çözmek için düşük)

    // Bileşenler
    private Rigidbody rb;
    private Animator anim;
    private Vector3 movement;

    // Animasyon parametre ID'si
    private static readonly int SpeedID = Animator.StringToHash("Speed"); 
    
    // Görsel model objesi (HocaKarakter'in altındaki görsel)
    private Transform modelTransform; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Animator'ı ve görsel modeli alt objeden al
        anim = GetComponentInChildren<Animator>(); 
        modelTransform = anim.transform; // Modelin dönmesini sağlamak için
        
        if (anim == null)
        {
            Debug.LogError("Animator bileşeni bulunamadı.");
        }
    }

    void Update()
    {
        // Yönlendirme girdilerini al
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        movement = new Vector3(horizontalInput, 0f, verticalInput).normalized;
        
        // Animasyon parametresini güncelle (Idle <-> Walk geçişi için)
        if (anim != null)
        {
            float currentSpeed = movement.magnitude;
            anim.SetFloat(SpeedID, currentSpeed);
        }
    }

    void FixedUpdate()
    {
        // 1. Fiziksel Hareket
        if (movement.magnitude >= 0.1f)
        {
            // İleri git (yatay hız)
            rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
            
            // 2. Yönlendirme (Yumuşak Dönüş)
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            
            // Görseli döndür (HocaKarakter'i değil, görsel alt objeyi döndürüyoruz!)
            modelTransform.rotation = Quaternion.RotateTowards(
                modelTransform.rotation, 
                targetRotation, 
                rotationSpeed * Time.fixedDeltaTime
            );
        }
    }
    
    // 3. Küpleri Yok Etme (Collider)
    void OnTriggerEnter(Collider other)
    {
        // Objenin etiketi 'Collectible' ise yok et
        if (other.CompareTag("Collectible"))
        {
            Destroy(other.gameObject);
        }
    }
}