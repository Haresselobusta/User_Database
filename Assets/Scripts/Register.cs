using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;

public class Register : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public Button registerButton;
    public Button goToLoginButton;

    private DatabaseReference dbReference;

    void Start()
    {
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;

        registerButton.onClick.AddListener(RegisterUser);
        goToLoginButton.onClick.AddListener(GoToLoginScene);
    }

    void GoToLoginScene()
    {
        SceneManager.LoadScene("Login");
    }

    void RegisterUser()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        if (username == "" || password == "")
        {
            Debug.Log("Fields cannot be empty");
            return;
        }

        // Save to Firebase
        dbReference.Child("users").Child(username).SetValueAsync(password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log("User Registered Successfully!");
            }
            else
            {
                Debug.Log("Error saving data: " + task.Exception);
            }
        });
    }
}