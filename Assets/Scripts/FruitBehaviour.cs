using UnityEngine;

public class FruitBehaviour : SliceableObject
{
    [SerializeField] private AudioClip fruitFallsfx;
    protected GameManager gm;
    protected virtual void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
    }
    
    protected override void OnMissed()
    {
        if(gm.difficulty >= 2) // only if loses a life
        {
            AudioSource.PlayClipAtPoint(fruitFallsfx, transform.position); // more feedback when fruit falls and loses a life
        }
        gm.FruitFall(); 
    }
    
    public override void IsSliced()
    {
        AudioSource.PlayClipAtPoint(sliceAudioClip, transform.position); 
        gm.GainScore();
    }

    public override void IsSliced(Vector3 hitPoint)
    {
        SpawnSliceEffect(hitPoint);
        AudioSource.PlayClipAtPoint(sliceAudioClip, hitPoint);
        gm.GainScore();
    }
}
