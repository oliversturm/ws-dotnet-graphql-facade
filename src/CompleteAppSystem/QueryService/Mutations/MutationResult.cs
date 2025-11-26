namespace QueryService.Mutations;

public record MutationResult<T>(T? Data, List<ConstraintError>? Errors)
    where T : class
{
    public static MutationResult<T> NotFound() =>
        new(
            null,
            [
                new ConstraintError(
                    typeof(T).Name,
                    null,
                    "ObjectNotFound",
                    "Invalid ID in edited object"
                ),
            ]
        );

    public static MutationResult<T> Success(T data) => new(data, null);

    public static MutationResult<T> Failure(List<ConstraintError> errors) => new(null, errors);
}
