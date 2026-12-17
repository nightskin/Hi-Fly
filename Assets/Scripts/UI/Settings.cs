using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] Slider aimSlider;
    [SerializeField] Text aimText;

    [SerializeField] Slider musicVolume;
    [SerializeField] Slider sfxVolume;

    [SerializeField] Toggle invertSteerY;
    [SerializeField] Toggle invertLookY;

    [SerializeField] Button difficultyBtn;
    [SerializeField] EventSystem eventSystem;

    static SceneNodeManager sceneNodeManager;
    
    
    void Start()
    {
        sceneNodeManager = GetComponent<SceneNodeManager>();
        aimSlider.value = GameSettings.aimSensitivy;
        difficultyBtn.transform.GetChild(0).GetComponent<Text>().text = GameSettings.difficulty.ToString();
        musicVolume.value = GameSettings.bgmVolume;
        sfxVolume.value = GameSettings.sfxVolume;
    }

    public void ToggleDifficulty()
    {
        if(GameSettings.difficulty == GameSettings.Difficulty.EASY)
        {
            GameSettings.difficulty = GameSettings.Difficulty.NORMAL;
        }
        else if(GameSettings.difficulty == GameSettings.Difficulty.NORMAL)
        {
            GameSettings.difficulty = GameSettings.Difficulty.HARD;
        }
        else if(GameSettings.difficulty == GameSettings.Difficulty.HARD)
        {
            GameSettings.difficulty = GameSettings.Difficulty.EASY;
        }
        
        difficultyBtn.transform.GetChild(0).GetComponent<Text>().text = GameSettings.difficulty.ToString();
    }

    public void ChangeAimSense()
    {
        GameSettings.aimSensitivy = aimSlider.value;
        aimText.text = GameSettings.aimSensitivy.ToString();
    }

    public void ExitSettings()
    {
        eventSystem.gameObject.SetActive(false);
        StartCoroutine(SceneLoader.instance.Load("Menu"));
    }

    public void BackToGeneralSettings()
    {
        sceneNodeManager.SetActiveSceneNode("SettingsMenu");
        GameObject obj = sceneNodeManager.GetSceneNode("SettingsMenu").GetComponent<SceneNode>().firstSelected;
        eventSystem.SetSelectedGameObject(obj);
    }

    public void OpenSoundSettings()
    {
        sceneNodeManager.SetActiveSceneNode("SoundSettings");
        GameObject obj = sceneNodeManager.GetSceneNode("SoundSettings").GetComponent<SceneNode>().firstSelected;
        eventSystem.SetSelectedGameObject(obj);
    }

    public void OpenGameSettings()
    {
        sceneNodeManager.SetActiveSceneNode("GameSettings");
        GameObject obj = sceneNodeManager.GetSceneNode("GameSettings").GetComponent<SceneNode>().firstSelected;
        eventSystem.SetSelectedGameObject(obj);
    }

    public void OpenControlSettings()
    {
        sceneNodeManager.SetActiveSceneNode("ControlSettings");
        GameObject obj = sceneNodeManager.GetSceneNode("ControlSettings").GetComponent<SceneNode>().firstSelected;
        eventSystem.SetSelectedGameObject(obj);
    }
    
    public void OpenGraphicSettings()
    {
        sceneNodeManager.SetActiveSceneNode("GraphicSettings");
        GameObject obj = sceneNodeManager.GetSceneNode("GraphicSettings").GetComponent<SceneNode>().firstSelected;
        eventSystem.SetSelectedGameObject(obj);
    }
    
    public void ChangeBGMVolume()
    {
        GameSettings.bgmVolume = musicVolume.value;
    }

    public void ChangeSFXVolume()
    {
        GameSettings.sfxVolume = sfxVolume.value;
    }
}
