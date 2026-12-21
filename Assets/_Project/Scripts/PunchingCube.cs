using UnityEngine;

public class PunchingCube : MonoBehaviour
{
    public PunchingCubeDeathEffects DeathEffects;

    // Settings
    public float Speed = 15;
    public int Lifetime = 20;
    public int Score = 5;

    bool _isDead;
    string _handTag;

    ScoreManager _scoreManager;
    
    public void Initialize(CubeType cubeType, ScoreManager scoreManager)
    {
        if (cubeType == CubeType.LeftJab || cubeType == CubeType.LeftHook)
        {
            _handTag = "LeftHand";
        }
        else if (cubeType == CubeType.RightJab || cubeType == CubeType.RightHook)
        {
            _handTag = "RightHand";
        }

        this._scoreManager = scoreManager;
        Destroy(gameObject, Lifetime);
    }

    void Update()
    {
        if (!_isDead)
        {
            transform.Translate(Vector3.forward * (Speed * Time.deltaTime));
        }
    }
    
    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag(_handTag))
        {
            Die();
        }
    }

    void Die()
    {
        _isDead = true;
        _scoreManager.AddScore(Score);
        DeathEffects.Play();
    }
}