using System.Collections;

public interface IInit
{
    // Prepare chỉ chuẩn bị trạng thái của chính mình.
    // Không phát event, không gọi manager khác.
    IEnumerator Prepare();
}