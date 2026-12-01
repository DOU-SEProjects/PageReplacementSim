namespace PageReplacementSim.Core;

/// <summary>Girdi hatası; mesajı kullanıcıya doğrudan gösterilir.</summary>
public sealed class InputException(string message) : Exception(message);

/// <summary>
/// src/input_parser.cpp kurallarının aynısı: boşluk, sekme, yeni satır ve virgül ayraçtır;
/// yalnızca rakamlardan oluşan, int aralığındaki negatif olmayan sayılar kabul edilir.
/// </summary>
public static class InputParser
{
    public static List<int> ParseString(string content)
    {
        var result = new List<int>();
        var tokens = content.Replace(',', ' ')
            .Split([' ', '\t', '\r', '\n', '\v', '\f'], StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            if (!token.All(char.IsAsciiDigit))
            {
                if (token[0] == '-' && token.Length > 1)
                    throw new InputException($"Negatif sayfa numarası kullanılamaz ({token}).");
                throw new InputException($"Sayfa numarası yalnızca rakamlardan oluşmalıdır ({token}).");
            }
            if (!int.TryParse(token, out int page))
                throw new InputException($"Sayfa numarası izin verilen tamsayı aralığını aşıyor ({token}).");
            result.Add(page);
        }

        if (result.Count == 0)
            throw new InputException("Boş girdi: işlenebilecek bir sayfa referans dizisi bulunamadı.");
        return result;
    }

    public static List<int> ParseFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new InputException("Dosya yolu boş bırakılamaz.");
        string content;
        try
        {
            content = File.ReadAllText(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InputException($"Dosya bulunamadı veya açılamadı: '{filePath}'");
        }
        try
        {
            return ParseString(content);
        }
        catch (InputException ex)
        {
            throw new InputException($"Dosya ({Path.GetFileName(filePath)}) içinde: {ex.Message}");
        }
    }
}
