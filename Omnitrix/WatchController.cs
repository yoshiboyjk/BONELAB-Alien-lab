using BoneLib;
using UnityEngine;

namespace Omnitrix;

/// <summary>
/// First-pass procedural Omnitrix. It follows the local left physics hand,
/// uses the right hand to turn the dial, and detects a fast hand strike.
/// </summary>
internal sealed class WatchController
{
    private readonly System.Func<int, bool> _transform;
    private Transform? _leftHand;
    private Transform? _rightHand;
    private GameObject? _root;
    private Transform? _dial;
    private TextMesh? _label;
    private Renderer? _bodyRenderer;
    private Renderer? _dialRenderer;
    private Vector3 _lastRightPosition;
    private bool _hasLastPosition;
    private float _lastStrikeTime;
    private float _lastDialAngle;
    private int _selectedSlot = 1;
    private bool _omniverse;

    public WatchController(System.Func<int, bool> transform) => _transform = transform;

    public void SetSkin(bool omniverse)
    {
        if (_omniverse == omniverse) return;
        _omniverse = omniverse;
        ApplySkin();
    }

    public void Tick()
    {
        if (!Player.HandsExist) return;

        var left = Player.LeftHand?.transform;
        var right = Player.RightHand?.transform;
        if (left == null || right == null) return;

        if (_root == null || _leftHand != left)
            Build(left);

        _rightHand = right;
        UpdateDialAndStrike();
    }

    private void Build(Transform leftHand)
    {
        Dispose();
        _leftHand = leftHand;
        _root = new GameObject("Omnitrix_Wearable");
        _root.transform.SetParent(leftHand, false);
        _root.transform.localPosition = new Vector3(0f, 0.025f, 0.035f);
        _root.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Omnitrix_Bracelet";
        body.transform.SetParent(_root.transform, false);
        body.transform.localScale = new Vector3(0.105f, 0.026f, 0.13f);
        _bodyRenderer = body.GetComponent<Renderer>();
        UnityEngine.UnityEngine.Object.Destroy(body.GetComponent<Collider>());

        var bezel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bezel.name = "Omnitrix_Bezel";
        bezel.transform.SetParent(_root.transform, false);
        bezel.transform.localPosition = new Vector3(0f, 0.022f, 0.012f);
        bezel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        bezel.transform.localScale = new Vector3(0.078f, 0.009f, 0.078f);
        _dialRenderer = bezel.GetComponent<Renderer>();
        UnityEngine.UnityEngine.Object.Destroy(bezel.GetComponent<Collider>());

        var dial = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        dial.name = "Omnitrix_Rotating_Dial";
        dial.transform.SetParent(_root.transform, false);
        dial.transform.localPosition = new Vector3(0f, 0.033f, 0.012f);
        dial.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        dial.transform.localScale = new Vector3(0.058f, 0.006f, 0.058f);
        _dial = dial.transform;
        UnityEngine.UnityEngine.Object.Destroy(dial.GetComponent<Collider>());

        var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marker.name = "Omnitrix_Dial_Marker";
        marker.transform.SetParent(_dial, false);
        marker.transform.localPosition = new Vector3(0f, 0.8f, 0f);
        marker.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);
        marker.GetComponent<Renderer>().material.color = Color.white;
        UnityEngine.UnityEngine.Object.Destroy(marker.GetComponent<Collider>());

        var textObject = new GameObject("Omnitrix_Slot_Display");
        textObject.transform.SetParent(_root.transform, false);
        textObject.transform.localPosition = new Vector3(0f, 0.041f, 0.012f);
        textObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        _label = textObject.AddComponent<TextMesh>();
        _label.anchor = TextAnchor.MiddleCenter;
        _label.alignment = TextAlignment.Center;
        _label.fontSize = 48;
        _label.characterSize = 0.0014f;
        _label.text = "01";
        ApplySkin();
        MelonLoader.MelonLogger.Msg("Omnitrix wearable created on the left hand.");
    }

    private void UpdateDialAndStrike()
    {
        if (_root == null || _dial == null || _rightHand == null) return;

        var rightPosition = _rightHand.position;
        var watchPosition = _root.transform.position;
        var offset = rightPosition - watchPosition;
        var distance = offset.magnitude;

        // Turn the dial by moving the right hand around the watch face.
        if (distance < 0.19f)
        {
            var local = _root.transform.InverseTransformPoint(rightPosition);
            var angle = Mathf.Atan2(local.y, local.x) * Mathf.Rad2Deg;
            if (Mathf.Abs(Mathf.DeltaAngle(_lastDialAngle, angle)) > 18f)
            {
                var delta = Mathf.DeltaAngle(_lastDialAngle, angle);
                _selectedSlot = ((_selectedSlot - 1 + Mathf.RoundToInt(delta / 36f) + 10) % 10) + 1;
                _lastDialAngle = angle;
                if (_label != null) _label.text = _selectedSlot.ToString("00");
            }
        }
        else
        {
            _lastDialAngle = Mathf.Atan2(
                _root.transform.InverseTransformPoint(rightPosition).y,
                _root.transform.InverseTransformPoint(rightPosition).x) * Mathf.Rad2Deg;
        }

        // A fast right-hand strike against the watch face requests transformation.
        var now = Time.time;
        if (_hasLastPosition && now - _lastStrikeTime > 0.8f && distance < 0.105f)
        {
            var speed = Vector3.Distance(rightPosition, _lastRightPosition) / Mathf.Max(Time.deltaTime, 0.001f);
            if (speed > 1.15f)
            {
                _lastStrikeTime = now;
                _transform(_selectedSlot);
            }
        }

        _lastRightPosition = rightPosition;
        _hasLastPosition = true;
    }

    private void ApplySkin()
    {
        if (_bodyRenderer == null || _dialRenderer == null) return;
        _bodyRenderer.material.color = _omniverse
            ? new Color(0.08f, 0.12f, 0.16f)
            : new Color(0.035f, 0.045f, 0.035f);
        _dialRenderer.material.color = _omniverse
            ? new Color(0.05f, 0.75f, 0.9f)
            : new Color(0.15f, 0.85f, 0.12f);
    }

    public void Dispose()
    {
        if (_root != null) UnityEngine.UnityEngine.Object.Destroy(_root);
        _root = null;
        _dial = null;
        _label = null;
        _bodyRenderer = null;
        _dialRenderer = null;
        _leftHand = null;
        _hasLastPosition = false;
    }
}
