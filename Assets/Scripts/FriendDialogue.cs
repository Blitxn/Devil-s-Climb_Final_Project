using System.Collections;
using TMPro;
using UnityEngine;

public class FriendDialogue : MonoBehaviour
{
    [Header("Dialogue Settings")]
    public Vector3 dialogueOffset = new Vector3(0f, 1.5f, 0f);
    public float dialogueDuration = 2f;
    public float fontSize = 3f;

    public IEnumerator ShowDialogue(Transform speaker, string message)
    {
        if (speaker == null)
            yield break;

        GameObject dialogueObject = new GameObject("DialogueText");

        TextMeshPro text = dialogueObject.AddComponent<TextMeshPro>();

        text.text = message;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;

        dialogueObject.transform.position =
            speaker.position + dialogueOffset;

        dialogueObject.transform.rotation = Quaternion.identity;

        yield return new WaitForSeconds(dialogueDuration);

        Destroy(dialogueObject);
    }
}