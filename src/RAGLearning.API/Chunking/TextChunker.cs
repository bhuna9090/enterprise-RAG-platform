using System.Text;
using RAGLearning.API.Models.Chunking;

namespace RAGLearning.API.Chunking;

public class TextChunker : IChunker
{
    public ChunkingStrategy Strategy => ChunkingStrategy.Text;

    public Task<IReadOnlyList<Chunk>> ChunkAsync(ChunkingContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var chunks = new List<Chunk>();
        var document = context.Document;

        // Split into paragraphs (ignore empty ones)
        var paragraphs = document.PlainText
            .Split(
                new[] { "\r\n\r\n", "\n\n" },
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        int sequence = 1;

        foreach (var paragraph in paragraphs)
        {
            // If the paragraph fits within the configured size,
            // create a single chunk.
            if (paragraph.Length <= context.ChunkSize)
            {
                chunks.Add(CreateChunk(document, paragraph, sequence++));
                continue;
            }

            // Otherwise split the paragraph into sentences.
            var sentences = paragraph.Split(
                new[] { ". ", ".", "? ", "?", "! ", "!" },
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var builder = new StringBuilder();

            foreach (var sentence in sentences)
            {
                var candidate = builder.Length == 0
                    ? sentence
                    : builder + " " + sentence;

                if (candidate.Length > context.ChunkSize)
                {
                    chunks.Add(CreateChunk(document, builder.ToString(), sequence++));

                    builder.Clear();
                    builder.Append(sentence);
                }
                else
                {
                    if (builder.Length > 0)
                        builder.Append(' ');

                    builder.Append(sentence);
                }
            }

            if (builder.Length > 0)
            {
                chunks.Add(CreateChunk(document, builder.ToString(), sequence++));
            }
        }

        return Task.FromResult<IReadOnlyList<Chunk>>(chunks);
    }

    private static Chunk CreateChunk(
        UnifiedDocumentModel document,
        string text,
        int sequenceNumber)
    {
        return new Chunk
        {
            Id = Guid.NewGuid(),
            DocumentId = document.Id,
            SequenceNumber = sequenceNumber,
            Text = text.Trim(),
            Metadata = new ChunkMetadata
            {
                FileName = document.FileName
            }
        };
    }
}