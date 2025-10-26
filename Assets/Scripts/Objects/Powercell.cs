using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Powercell : MonoBehaviour
{
    [Header("UI (World Space veya Screen Space)")]
    public GameObject activisionKey;
    public GameObject activisionText;

    [Header("Anim (Legacy)")]
    public AnimationClip powercellClip;
    private Animation anim;

    public bool IsActive { get; private set; } = false;
    private bool _playerInside;

    public event Action<Powercell> OnActivated; // Manager buna abone olacak

    void Awake()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    void Start()
    {
        activisionKey?.SetActive(false);
        activisionText?.SetActive(false);

        anim = GetComponent<Animation>();
        if (anim && powercellClip)
        {
            if (anim.GetClip(powercellClip.name) == null)
                anim.AddClip(powercellClip, powercellClip.name);
        }
    }

    void Update()
    {
        if (!_playerInside || IsActive) return;

        activisionKey?.SetActive(true);
        activisionText?.SetActive(true);

        if (Input.GetKeyDown(KeyCode.E))
            Activate();
    }

    public void Activate()
    {
        if (IsActive) return;

        activisionKey?.SetActive(false);
        activisionText?.SetActive(false);

        if (anim && powercellClip)
            anim.Play(powercellClip.name);

        IsActive = true;
        OnActivated?.Invoke(this); // Manager’a haber ver
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _playerInside = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _playerInside = false;
        activisionKey?.SetActive(false);
        activisionText?.SetActive(false);
    }
}
