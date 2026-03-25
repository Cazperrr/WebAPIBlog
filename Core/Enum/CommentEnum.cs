namespace WebAPIBlog.Core.Enum
{
    public enum CommentCreateResult
    {
        Success,
        NotLoggedIn,
        PostNotFound,
        CannotCommentOwnPost
    }
}
