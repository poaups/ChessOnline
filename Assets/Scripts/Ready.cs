using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Ready : MonoBehaviour
{
	// allButtons[0] = bouton READY de gauche (joueur 1), allButtons[1] = bouton de droite (joueur 2)
	[SerializeField] private List<GameObject> allButtons = new List<GameObject>();
	[SerializeField] private TextMeshProUGUI txt;
    //[SerializeField] private UIOnline uiOnline;
    [SerializeField] private GameManager gm;

    int playerReady = 0;

    // Index du joueur local, envoye par le serveur (-1 tant qu'il n'est pas connu, ou spectateur)
    int localPlayerIndex = -1;
    bool localIsReady = false;

    void Start()
    {
        RefreshInteractable();
    }

    public void SetLocalPlayerIndex(int index)
    {
        localPlayerIndex = index;
        RefreshInteractable();
    }

    public void ButtonReady(int indexButton)
    {
        Debug.Log("ButtonReady");
        // Seul le bouton du joueur local peut etre presse
        if (indexButton != localPlayerIndex || localIsReady)
            return;

        gm.ButtonColor(indexButton);
    }

    void RefreshInteractable()
    {
        for (int i = 0; i < allButtons.Count; i++)
        {
            Button b = allButtons[i].GetComponent<Button>();
            b.interactable = (i == localPlayerIndex) && !localIsReady;
        }
    }

    void UpdatePlayerReady()
    {
        txt.text = playerReady.ToString() + "/2"; 
    }

    public void SetColorByIndex(int index)
    {
        print("SetColorByIndex");
        if (index < 0 || index >= allButtons.Count)
            return;

        Button b = allButtons[index].GetComponent<Button>();
        b.image.color = Color.green;

        if (index == localPlayerIndex)
            localIsReady = true;
        RefreshInteractable();

        playerReady++;
        UpdatePlayerReady();
    }

}
