using UnityEngine;

public class CollectCoin : MonoBehaviour
{
    [SerializeField] AudioSource CoinFX;

    void OnTriggerEnter(Collider other)
    {
        CoinFX.Play();
        MasterInfo.coinCount += 1;
        this.gameObject.SetActive(false);
    }

}
