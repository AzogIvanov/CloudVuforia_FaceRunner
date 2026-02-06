using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using Vuforia;
using static UnityEngine.CullingGroup;
using static Vuforia.CloudRecoBehaviour;

public class MetaDatos
{
    public string name;
    public string URL;
    public string step;

    public static MetaDatos CreateFromJSON(string jsonString)
    {
        return JsonUtility.FromJson<MetaDatos>(jsonString);
    }
}

public class SimpleCloudRecoEventHandler : MonoBehaviour
{

    CloudRecoBehaviour mCloudRecoBehaviour;
    bool mIsScanning = false;
    string mTargetMetadata = "";
    private GameObject instancia;

    [SerializeField]
    public TextMeshProUGUI m_Object;

    public ImageTargetBehaviour ImageTargetTemplate;
    
    public void objectNameGenerator()
    {
        string[] planetas = { "Manuscript", "MappaMundi", "Alchemy", "Engraving"};

        m_Object.text = planetas[Random.Range(0, planetas.Length + 1)];
    }

    private Dictionary<string, Vector3> prefabScales = new Dictionary<string, Vector3>()
    {
        {"Manuscript", new Vector3(0.7f, 0.7f, 0.7f)},
        {"MappaMundi", new Vector3(1f, 1f, 1f)},
        {"Alchemy", new Vector3(0.7f, 0.7f, 0.7f)},
        {"Engraving", new Vector3(1f, 1f, 1f)}
    };

    private void Start()
    {
        objectNameGenerator();
    }

    // Register cloud reco callbacks
    void Awake()
    {
        mCloudRecoBehaviour = GetComponent<CloudRecoBehaviour>();
        mCloudRecoBehaviour.RegisterOnInitializedEventHandler(OnInitialized);
        mCloudRecoBehaviour.RegisterOnInitErrorEventHandler(OnInitError);
        mCloudRecoBehaviour.RegisterOnUpdateErrorEventHandler(OnUpdateError);
        mCloudRecoBehaviour.RegisterOnStateChangedEventHandler(OnStateChanged);
        mCloudRecoBehaviour.RegisterOnNewSearchResultEventHandler(OnNewSearchResult);
    }
    //Unregister cloud reco callbacks when the handler is destroyed
    void OnDestroy()
    {
        mCloudRecoBehaviour.UnregisterOnInitializedEventHandler(OnInitialized);
        mCloudRecoBehaviour.UnregisterOnInitErrorEventHandler(OnInitError);
        mCloudRecoBehaviour.UnregisterOnUpdateErrorEventHandler(OnUpdateError);
        mCloudRecoBehaviour.UnregisterOnStateChangedEventHandler(OnStateChanged);
        mCloudRecoBehaviour.UnregisterOnNewSearchResultEventHandler(OnNewSearchResult);
    }

    IEnumerator GetAssetBundle(string url)
    {
        UnityWebRequest www = UnityWebRequestAssetBundle.GetAssetBundle(url);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
        }
        else
        {
            AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(www);
            string[] allAssetNames = bundle.GetAllAssetNames();
            string gameObjectName = Path.GetFileNameWithoutExtension(allAssetNames[0]).ToString();
            GameObject objectFound = bundle.LoadAsset(gameObjectName) as GameObject;
            instancia = Instantiate(objectFound, transform.position, transform.rotation);
            instancia.transform.SetParent(ImageTargetTemplate.transform);
            instancia.transform.localPosition = new Vector3(0, 0, 0.1f);
            instancia.transform.localRotation = Quaternion.identity;

            Vector3 scale;
            if (prefabScales.TryGetValue(objectFound.name, out scale))
            {
                instancia.transform.localScale = scale;
            }
            else
            {
                instancia.transform.localScale = Vector3.one * 1f;
            }

        }
    }

    public void OnInitialized(CloudRecoBehaviour cloudRecoBehaviour)
    {
        Debug.Log("Cloud Reco initialized");
    }

    public void OnInitError(CloudRecoBehaviour.InitError initError)
    {
        Debug.Log("Cloud Reco init error " + initError.ToString());
    }

    public void OnUpdateError(CloudRecoBehaviour.QueryError updateError)
    {
        Debug.Log("Cloud Reco update error " + updateError.ToString());

    }


    public void OnStateChanged(bool scanning)
    {
        mIsScanning = scanning;

        if (scanning)
        {
            Destroy(instancia);
        }
    }


    // Here we handle a cloud target recognition event
    public void OnNewSearchResult(CloudRecoBehaviour.CloudRecoSearchResult cloudRecoSearchResult)
    {
        MetaDatos datos;
        Debug.Log("JOSE: " + cloudRecoSearchResult.ToString());
        datos = MetaDatos.CreateFromJSON(cloudRecoSearchResult.MetaData);
        StartCoroutine(GetAssetBundle(datos.URL));

        // Store the target metadata
        // mTargetMetadata = cloudRecoSearchResult.MetaData;
        mTargetMetadata = datos.name;

        // Stop the scanning by disabling the behaviour
        mCloudRecoBehaviour.enabled = false;


        // Build augmentation based on target 
        if (ImageTargetTemplate)
        {
            /* Enable the new result with the same ImageTargetBehaviour: */
            mCloudRecoBehaviour.EnableObservers(cloudRecoSearchResult, ImageTargetTemplate.gameObject);
        }
    }

    void OnGUI()
    {
        // Display current 'scanning' status
        GUI.Box(new Rect(100, 100, 200, 50), mIsScanning ? "Scanning" : "Not scanning");
        // Display metadata of latest detected cloud-target
        GUI.Box(new Rect(100, 200, 200, 50), "Metadata: " + mTargetMetadata);
        // If not scanning, show button
        // so that user can restart cloud scanning
        if (!mIsScanning)
        {
            if (GUI.Button(new Rect(100, 300, 200, 50), "Restart Scanning"))
            {
                // Reset Behaviour
                mCloudRecoBehaviour.enabled = true;
                mTargetMetadata = "";
            }
        }
    }

}