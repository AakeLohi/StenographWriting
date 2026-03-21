using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;  // Required for using EventTrigger
using TMPro;

public enum KeyboardMode
{
    Letters,
    Numbers
};

public class GKOSScript : MonoBehaviour
{
    // Array to hold the state of 6 keys
    private bool[] keys = new bool[6];

    // Reference to the text display
    [SerializeField] private TextMeshProUGUI outputDisplayText;

    [SerializeField] private TextMeshProUGUI inputDisplayText;

    // Key mappings for the letters
    private Dictionary<int, string> letterKeyMappings;
    private Dictionary<int, string> numberKeyMappings;

    public List<int> pressedKeys;

    public KeyboardMode currentMode = KeyboardMode.Letters;

    // Start is called before the first frame update
    void Start()
    {
        // Initialize all keys to false (not pressed)
        for (int i = 0; i < keys.Length; i++)
        {
            keys[i] = false;
        }

        // Initialize the key mappings
        InitializeKeyMappings();
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Method to set key state via event trigger
    public void GetInput(int index)
    {
        if (index <= keys.Length)
        {
            // Key pressed
            keys[index - 1] = true; 
            if (!pressedKeys.Contains(index)) // Ensure no duplicates
            {
                pressedKeys.Add(index);
                inputDisplayText.text = GetKeyCode(pressedKeys);
            }
        }
        else if (index > keys.Length)
        {
            // Key released
            keys[(index - 1) - keys.Length] = false; 

            // Check if all keys are released
            if (AreAllKeysFalse())
            {
                // Call AddToText with the released key index
                AddToText(); 
                
                // Remove the key from pressedKeys
                pressedKeys.Clear();
                inputDisplayText.text = GetKeyCode(pressedKeys);
            }

        }
    }

    private void AddToText()
    {
        string letter = GetLetter(pressedKeys);
        if (outputDisplayText != null && !string.IsNullOrEmpty(letter))
        {
            switch (letter)
            {
                case "<BackSpace>":
                    if (outputDisplayText.text.Length > 0)
                    {
                        outputDisplayText.text = outputDisplayText.text.Substring(0, outputDisplayText.text.Length - 1);
                    }
                    break;
                case "<SwitchMode>":
                    SwitchMode();
                    break;
                default:
                    outputDisplayText.text += letter;
                    break;
            }
            
        }
    }

    private string GetKeyCode(List<int> integers)
    {
        // Remove any non-numeric values (if needed, though indexes should already be integers)
        integers.RemoveAll(index => index < 1 || index > 6); // Assuming keys are 1 to 6

        // Sort the indexes to ensure they are in a consistent order
        integers.Sort();

        // Create a string from the sorted indexes
        string finalKeyCode = string.Join("", integers);

        return finalKeyCode;
    }

    // Get the letter based on the key index
    private string GetLetter(List<int> indexes)
    {
        string finalKeyCode = GetKeyCode(indexes);

        // Check if the key code is within the valid range
        switch (currentMode)
        {
            case KeyboardMode.Letters:
                if (letterKeyMappings.TryGetValue(int.Parse(finalKeyCode), out string letter))
                {
                    return letter; // Return the mapped letter
                }
                break;
            case KeyboardMode.Numbers:
                if (numberKeyMappings.TryGetValue(int.Parse(finalKeyCode), out string number))
                {
                    return number; // Return the mapped letter
                }
                break;
            default:
                return "";
                break;
        }
        return ""; // Return an empty string if no mapping exists
    }

    public void SwitchMode()
    {
        switch (currentMode)
        {
            case KeyboardMode.Letters:
                currentMode = KeyboardMode.Numbers;
                break;
            case KeyboardMode.Numbers:
                currentMode = KeyboardMode.Letters;
                break;
            default:
                currentMode = KeyboardMode.Letters;
                break;
        }
    }

    public void ClearText()
    {
        outputDisplayText.text = "";
    }

    // Initialize key mappings
    private void InitializeKeyMappings()
    {
        letterKeyMappings = new Dictionary<int, string>
        {
            { 1, "A" }, // Key 1
            { 2, "B" }, // Key 2
            { 3, "C" }, // Key 3
            { 4, "D" }, // Key 4
            { 5, "E" }, // Key 5
            { 6, "F" }, // Key 6

            { 45, "G" }, // Keys 4 and 5
            { 145, "H" }, // G + 1
            { 245, "I" }, // G + 2
            { 345, "J" }, // G + 3

            { 56, "K" }, // Keys 5 and 6
            { 156, "L" }, // K + 1
            { 256, "M" }, // K + 2
            { 356, "N" }, // K + 3

            { 12, "O" }, // Keys 1 and 2
            { 124, "P" }, // O + 1
            { 125, "Q" }, // O + 2
            { 126, "R" }, // O + 3

            { 23, "S" }, // Keys 2 and 3
            { 234, "T" }, // S + 1
            { 235, "U" }, // S + 2
            { 236, "V" },  // S + 3

            { 46, "W" }, // Keys 4 and 6
            { 146, "X" }, // W + 1
            { 246, "Y" }, // W + 2
            { 346, "Z" },  // W + 3

            //Special Characters
            { 456, " " },  //All the right keys
            { 123, "<BackSpace>" },  //All the left keys
            { 123456, "<SwitchMode>" }  //All the left keys
        };
        numberKeyMappings = new Dictionary<int, string>
        {
            { 1, "1" },
            { 2, "2" },
            { 3, "3" },
            { 4, "4" },
            { 5, "5" },
            { 6, "6" },
            { 45, "0" },
            { 145, "7" },
            { 245, "8" },
            { 345, "9" },

            //Special Characters
            { 456, " " },  //All the right keys
            { 123, "<BackSpace>" },  //All the left keys
            { 123456, "<SwitchMode>" }  //All the left keys
        };
    }

    // Check if all keys are false
    private bool AreAllKeysFalse()
    {
        for (int i = 0; i < keys.Length; i++)
        {
            if (keys[i]) // Check if the key is true
            {
                return false; // If any key is true, return false
            }
        }
        return true; // All keys are false
    }
}
