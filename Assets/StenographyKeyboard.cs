using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StenographyKeyboard : MonoBehaviour
{
    public char[] pressedCharacters;

    public TextMeshProUGUI outputText;
    private Dictionary<string, string> stenoMapping;

    // Start is called before the first frame update
    void Start()
    {
        stenoMapping = new Dictionary<string, string>()
        {
            { "AS", "ää" },
            { "QWE", "öä" }
        };
    }

    void Update()
    {
        string input = DetectStenoInput();
        if (input != null && stenoMapping.ContainsKey(input))
        {
            outputText.text += stenoMapping[input] + " ";  // Append to output
        }
    }

    void StenoInput(int index, bool isActive)
    {
        
    }

    string DetectStenoInput()
    {
        if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.S))
        {
            return "AS";
        }
        if (Input.GetKey(KeyCode.Q) && Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.E))
        {
            return "QWE";
        }
        return null;
    }
}
