public interface IInteractable
{
    void Interact();
    string GetPromptText(); // "F 열기", "F 대화" 등 상황별 텍스트
}
