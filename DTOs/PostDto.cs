namespace BlogApi.DTOs
{
    public record PostDto(
     int Id,
     string Title,
     string Slug,
     string Content,
     bool IsPublished,
     DateTime CreatedAt,
     string AuthorName
 );

    public record CreatePostDto(string Title, string Content, bool IsPublished = false);
    public record UpdatePostDto(string? Title, string? Content, bool? IsPublished);
}
