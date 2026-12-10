using System.Collections;

public interface ICustomInit
{
    void RegisterEvents() { }

    // Prepare chỉ chuẩn bị trạng thái của chính mình.
    // Không phát event, không gọi manager khác.
    IEnumerator Prepare() { yield break; }
    void PostInit() { }
}