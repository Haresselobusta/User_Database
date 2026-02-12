using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Firebase.Database;
using Firebase.Extensions;

public class Login : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public Button loginButton;
    public Button goToRegisterButton;

    private DatabaseReference dbReference;

    void Start()
    {
        dbReference = FirebaseDatabase.DefaultInstance.RootReference;

        loginButton.onClick.AddListener(LoginUser);
        goToRegisterButton.onClick.AddListener(MoveToRegister);
    }

    void MoveToRegister()
    {
        SceneManager.LoadScene("Register");
    }

    void LoginUser()
    {
        string username = usernameInput.text;
        string password = passwordInput.text;

        dbReference.Child("users").Child(username).GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted)
                {
                    if (task.Result.Exists)
                    {
                        string storedPassword = task.Result.Value.ToString();

                        if (storedPassword == password)
                        {
                            Debug.Log("Login Successful!");
                            SceneManager.LoadScene("MainScreen");
                        }
                        else
                        {
                            Debug.Log("Wrong Password");
                        }
                    }
                    else
                    {
                        Debug.Log("User does not exist");
                    }
                }
            });
    }
}