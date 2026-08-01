// SayThis.Phonemizer — GPL-3.0 (see LICENSE). Runs espeak-ng phonemization for
// Say This in an isolated process.
//
// Protocol, one request per line on stdin:  base64(utf8 text) "\t" espeak-lang-code
// One response per line on stdout:          "OK "  base64(utf8 phonemes)
//                                      or:  "ERR " base64(utf8 error message)
// The process exits when stdin closes.

using System.Text;
using KokoroSharp.Processing;

Console.OutputEncoding = Encoding.UTF8;
string? line;
while ((line = Console.ReadLine()) is not null)
{
    try
    {
        var parts = line.Split('\t');
        var text = Encoding.UTF8.GetString(Convert.FromBase64String(parts[0]));
        var lang = parts.Length > 1 && parts[1].Length > 0 ? parts[1] : "en-us";
        var phonemes = Tokenizer.Phonemize(text, lang, preprocess: true);
        Console.WriteLine("OK " + Convert.ToBase64String(Encoding.UTF8.GetBytes(phonemes)));
    }
    catch (Exception exception)
    {
        Console.WriteLine("ERR " + Convert.ToBase64String(Encoding.UTF8.GetBytes(exception.Message)));
    }
}
