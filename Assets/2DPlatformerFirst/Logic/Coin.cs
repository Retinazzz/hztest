using UnityEngine;

public class Coin : MonoBehaviour, ICollectable
{
    [SerializeField] private Wallet _wallet;

    public void OnCollect()
    {
        _wallet.AddCoin();
        //_coinSpawner.StartRespawn(this);
    }
}
