using UnityEngine;
using Vuforia;

public class GroundScanManagerSimple : MonoBehaviour
{
    public GameObject modelPrefab;    
    public GameObject scanPanel;       
    public GameObject gameUIPanel;      
    public Transform anchorStage;    

    private bool spawned = false;

    void Start()
    {
        scanPanel.SetActive(true);
        gameUIPanel.SetActive(false);
    }

    void Update()
    {
        if (spawned) return;

        if (anchorStage != null && anchorStage.position != Vector3.zero)
        {
            Instantiate(modelPrefab, anchorStage.position, anchorStage.rotation);

            scanPanel.SetActive(false);
            gameUIPanel.SetActive(true);

            spawned = true;
            Debug.Log("Ground detected → object spawned → Game UI aktif");
        }
    }
}
