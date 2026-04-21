using Alchemy.Inspector;
using System;
using UnityEngine;

namespace Work.Combat.Code
{
    public enum StatusType
    {
        // =========================
        // 1. Debuff (디버프 계열)
        // =========================
        [InspectorName("약화")] Weak = 101,               // 약화 - 공격 데미지 감소
        [InspectorName("취약")] Vulnerable = 102,         // 취약 - 받는 피해 증가
        [InspectorName("연약")] Frail = 103,              // 연약 - 방어도 획득량 감소
        [InspectorName("침묵")] Silence = 104,            // 침묵 - 마법/스킬 카드 사용 불가

        // =========================
        // 2. Immunity & Block (방어/면역 계열)
        // =========================
        [InspectorName("아티팩트")] Artifact = 201,         // 아티팩트 - 다음 디버프 1회 방어
        [InspectorName("무적")] Invincible = 202,         // 무적 - 모든 데미지 무효화

        // =========================
        // 3. DoT (지속 피해 계열)
        // =========================
        [InspectorName("화상")] Burn = 301,               // 화상 - 턴 종료 시 지속 피해
        [InspectorName("중독")] Poison = 302,             // 중독 - 턴 종료 시 독 피해 (매 턴 수치 감소)
        [InspectorName("출혈")] Bleed = 303,              // 출혈 - 일정 수치 도달 시 피해 또는 공격 할 때마다 피해 발생

        // =========================
        // 4. Crowd Control (행동 제한 계열)
        // =========================
        [InspectorName("기절")] Stun = 401,               // 기절 - 이번 턴 행동 불가

        // =========================
        // 5. Buff (강화 계열)
        // =========================
        [InspectorName("힘")] Strength = 501,             // 힘 - 공격 카드의 데미지 증가
        [InspectorName("민첩")] Dexterity = 502,          // 민첩 - 방어 카드의 방어도 증가
        [InspectorName("가시")] Thorns = 503,             // 가시 - 피격 시 공격자에게 데미지 반사
        [InspectorName("재생")] Regen = 504,              // 재생 - 턴 종료 시 체력 회복
        [InspectorName("의식")] Ritual = 505              // 의식 - 턴 종료 시 힘 증가
    }

    [Serializable]
    public class StatusEffect
    {
        public bool IsTickEffect => (int)type / 100 == 3; // DoT 계열인지 여부
        public bool IsValueEffect => (int)type / 100 == 5 || (int)type / 100 == 3; // DoT, Buff 계열인지 여부

        public StatusType type;
        public bool isInfinite; // 무한 지속 여부
        private bool isDuration => !isInfinite; 
        [ShowIf(nameof(isDuration))] public float Duration;     // 지속 턴 수
        [ShowIf(nameof(IsTickEffect))] public float TickInterval;  // 매 턴 적용 등
        [ShowIf(nameof(IsValueEffect))] public float Value;     // 스택 및 수치 단위 (예: 힘 3, 중독 5)

        // 턴제 기반이 되면 나중에 int형(턴 타이머)으로 바꾸는 것을 권장합니다.
        // 현재는 다른 스크립트들과의 호환성을 위해 float를 유지합니다.
        [HideInInspector] public float timer; 
        [HideInInspector] public float tickTimer; 
    }
}
