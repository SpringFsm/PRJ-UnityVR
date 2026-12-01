using UnityEngine;

public class BombBehaviour : SliceableObject
{
    protected GameManager gm;
    protected virtual void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
    }
    
    public override void IsSliced()
    {
        AudioSource.PlayClipAtPoint(sliceAudioClip, transform.position); 
        gm.LoseLife();
    }

    public override void IsSliced(Vector3 hitPoint)
    {
        SpawnSliceEffect(hitPoint);
        AudioSource.PlayClipAtPoint(sliceAudioClip, hitPoint);
        gm.LoseLife();
    }
}
