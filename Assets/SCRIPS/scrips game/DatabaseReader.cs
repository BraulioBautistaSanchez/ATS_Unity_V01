using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using SQLite;

public class DatabaseReader : MonoBehaviour
{
    private string dbPath;
    public bool estaLista = false;

    private void Awake()
    {
        string fileName = "JuegoDialogos.db";
        string destinoPath = Path.Combine(Application.persistentDataPath, fileName);

#if UNITY_ANDROID && !UNITY_EDITOR
            StartCoroutine(CopiarBaseDeDatosAndroid(fileName, destinoPath));
#else
        dbPath = Path.Combine(Application.streamingAssetsPath, fileName);
        estaLista = true;
#endif
    }

    private IEnumerator CopiarBaseDeDatosAndroid(string fileName, string destinoPath)
    {
        if (!File.Exists(destinoPath))
        {
            string origenPath = Path.Combine(Application.streamingAssetsPath, fileName);

            using (UnityWebRequest request = UnityWebRequest.Get(origenPath))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    File.WriteAllBytes(destinoPath, request.downloadHandler.data);
                }
                else
                {
                    Debug.LogError("Error al copiar BD en Android: " + request.error);
                    yield break;
                }
            }
        }

        dbPath = destinoPath;
        estaLista = true;
    }

    public DialogueData ObtenerDialogoPorId(int idBuscado)
    {
        if (!estaLista) return null;

        using (var dbConnection = new SQLiteConnection(dbPath))
        {
            string query = "SELECT * FROM Dialogos WHERE id = ?";
            var resultados = dbConnection.Query<DialogueData>(query, idBuscado);
            return resultados.Count > 0 ? resultados[0] : null;
        }
    }

    public List<OptionData> ObtenerOpcionesPorDecisionId(int decisionIdBuscado)
    {
        if (!estaLista) return null;

        using (var dbConnection = new SQLiteConnection(dbPath))
        {
            string query = "SELECT decision_id, option_text, target_dialogue_id, es_buena_decision FROM Opciones WHERE decision_id = ?";
            return dbConnection.Query<OptionData>(query, decisionIdBuscado);
        }
    }
}