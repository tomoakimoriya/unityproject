using UnityEngine;

public class BlockGenerator : MonoBehaviour
{
    public GameObject block;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = -3; i <= 3; ++i)
        {
            for (int j = 0; j < 3; ++j)
            {
                var newblock = (GameObject)Instantiate(block);
                newblock.transform.parent = this.transform;
                newblock.transform.localPosition = new Vector3(i, j);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
