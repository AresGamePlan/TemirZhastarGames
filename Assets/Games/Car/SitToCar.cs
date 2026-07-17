using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SitToCar : MonoBehaviour
{
    [Header("Префабы игрока")]
    public GameObject Player;
    public GameObject PlayerCamera;

    [Header("Префабы и компоненты машины")]
    public SCC_Drivetrain scc_drivetrain;
    public SCC_InputProcessor scc_inputProcessor;
    public SCC_Audio scc_audio;
    public SCC_Particles scc_particles;
    public SCC_AntiRoll scc_antiroll;
    public SCC_RigidStabilizer scc_rigidStabilizer;
    public GameObject CarCamera;

    [Header("Точка выхода игрока")]
    public Transform ExitPoint;

    private bool IsStartCar = false;
    private bool LoginInCar = false;

    private void Update()
    {

        if (IsStartCar && Input.GetKeyDown(KeyCode.F))
        {
            ExitCar();
        }
    }

    public void StartCar()
    {
        Player.SetActive(false);
        PlayerCamera.SetActive(false);

        CarCamera.SetActive(true);

        scc_drivetrain.enabled = true;
        scc_inputProcessor.enabled = true;
        scc_audio.enabled = true;
        scc_particles.enabled = true;
        scc_antiroll.enabled = true;
        scc_rigidStabilizer.enabled = true;

        IsStartCar = true;
    }

    private void ExitCar()
    {
        Player.transform.position = ExitPoint.position;
        PlayerCamera.SetActive(true);
        Player.SetActive(true);
        

        CarCamera.SetActive(false);

        scc_drivetrain.enabled = false;
        scc_inputProcessor.enabled = false;
        scc_audio.enabled = false;
        scc_particles.enabled = false;
        scc_antiroll.enabled = false;
        scc_rigidStabilizer.enabled = false;

        IsStartCar = false;
    }
}
