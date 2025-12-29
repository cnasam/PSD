using System.Text.Json;

namespace PSDMODULE
{
    public class KafkaProcessMessage
    {
        
        public static string ProcessMessage(string message)
        {
            // Split the input message into individual words using space as the delimiter
            var words = message.Split(' ');
            // Group the words by their value and count how many times each word appears
            var wordCount = words.GroupBy(w => w)
                            .Select(g => new { Word = g.Key, Count = g.Count() });
            // Serialize the word count result into a JSON string
            var jsonResponse = JsonSerializer.Serialize(wordCount);
            // Return the JSON string as the response
            return jsonResponse;
        }
    }
}
