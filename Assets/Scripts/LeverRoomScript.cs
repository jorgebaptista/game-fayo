using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverRoomScript : MonoBehaviour
{
    // Fayo's body and feet can cross the room boundary on different ticks.
    private readonly HashSet<Collider2D> contacts = new HashSet<Collider2D>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && contacts.Add(collision))
            collision.GetComponent<PlayerScript>().IsOnLeverRoom = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (contacts.Remove(collision) && contacts.Count == 0)
            collision.GetComponent<PlayerScript>().IsOnLeverRoom = false;
    }
}
