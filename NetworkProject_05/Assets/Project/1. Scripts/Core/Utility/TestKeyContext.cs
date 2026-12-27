using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[Serializable]
public struct TestKeyContext
{
    [Tooltip("표시용 라벨")] public string Label;
    [Tooltip("입력 이벤트")] public InputActionReference ActionReference;
    [Tooltip("테스트 메서드")] public UnityEvent Response;
}
