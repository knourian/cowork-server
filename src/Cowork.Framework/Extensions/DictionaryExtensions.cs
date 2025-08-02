namespace CoWork.Framework.Extensions;
public static class DictionaryExtensions
{
    // If both key and Values are string then check if dictionary contains the key and if it does then append to the value else set as value
    public static void AddOrAppend(this Dictionary<string, string> dictionary, string key, string value)
    {
        ArgumentNullException.ThrowIfNull(dictionary);
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);

        if (dictionary.ContainsKey(key))
        {
            dictionary[key] += $", {value}";
        }
        else
        {
            dictionary[key] = value;
        }
    }
}
