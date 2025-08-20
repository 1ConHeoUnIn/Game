using UnityEngine;

public class Pipe_spawner_script : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 5;
    private float timer = 0;
    public float y = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            spawn_pipe();
            timer = 0;
        }

    }

    void spawn_pipe()
    {
        float minY = transform.position.y - y;
        float maxY = transform.position.y + y;
        Vector3 s = new Vector3(transform.position.x, Random.Range(minY, maxY), transform.position.z);
        Instantiate(pipe, s, transform.rotation);

    }
}
