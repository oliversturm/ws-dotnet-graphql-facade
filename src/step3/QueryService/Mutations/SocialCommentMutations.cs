using HotChocolate.Types;
using QueryService.Data;
using QueryService.InputTypes;
using QueryService.Services;

namespace QueryService.Mutations;

[ExtendObjectType(OperationTypeNames.Mutation)]
public class SocialCommentMutations
{
    public async Task<MutationResult<SocialComment>> CreateSocialCommentAsync(
        ArangoDbService arangoDb,
        SocialCommentInput input
    )
    {
        if (string.IsNullOrEmpty(input.Context))
            return MutationResult<SocialComment>.Failure(
                [
                    new ConstraintError(
                        nameof(SocialComment),
                        nameof(input.Context),
                        "Required",
                        "Context is required"
                    ),
                ]
            );

        if (string.IsNullOrEmpty(input.Viewname))
            return MutationResult<SocialComment>.Failure(
                [
                    new ConstraintError(
                        nameof(SocialComment),
                        nameof(input.Viewname),
                        "Required",
                        "Viewname is required"
                    ),
                ]
            );

        if (string.IsNullOrEmpty(input.Comment))
            return MutationResult<SocialComment>.Failure(
                [
                    new ConstraintError(
                        nameof(SocialComment),
                        nameof(input.Comment),
                        "Required",
                        "Comment is required"
                    ),
                ]
            );

        if (string.IsNullOrEmpty(input.Color))
            return MutationResult<SocialComment>.Failure(
                [
                    new ConstraintError(
                        nameof(SocialComment),
                        nameof(input.Color),
                        "Required",
                        "Color is required"
                    ),
                ]
            );

        var comment = new SocialComment
        {
            Context = input.Context,
            Viewname = input.Viewname,
            Comment = input.Comment,
            Color = input.Color,
        };

        try
        {
            var created = await arangoDb.CreateCommentAsync(comment);
            return MutationResult<SocialComment>.Success(created);
        }
        catch (Exception ex)
        {
            return MutationResult<SocialComment>.Failure(
                [
                    new ConstraintError(
                        nameof(SocialComment),
                        null,
                        "DatabaseError",
                        $"Failed to create comment: {ex.Message}"
                    ),
                ]
            );
        }
    }

    public async Task<MutationResult<SocialComment>> UpdateSocialCommentAsync(
        ArangoDbService arangoDb,
        SocialCommentInput input
    )
    {
        if (string.IsNullOrEmpty(input.Id))
            return MutationResult<SocialComment>.Failure(
                [
                    new ConstraintError(
                        nameof(SocialComment),
                        nameof(input.Id),
                        "Required",
                        "Id is required"
                    ),
                ]
            );

        if (string.IsNullOrEmpty(input.Comment))
            return MutationResult<SocialComment>.Failure(
                [
                    new ConstraintError(
                        nameof(SocialComment),
                        nameof(input.Comment),
                        "Required",
                        "Comment is required"
                    ),
                ]
            );

        try
        {
            var updated = await arangoDb.UpdateCommentAsync(input.Id, input.Comment);

            if (updated == null)
                return MutationResult<SocialComment>.NotFound();

            return MutationResult<SocialComment>.Success(updated);
        }
        catch (Exception ex)
        {
            return MutationResult<SocialComment>.Failure(
                [
                    new ConstraintError(
                        nameof(SocialComment),
                        null,
                        "DatabaseError",
                        $"Failed to update comment: {ex.Message}"
                    ),
                ]
            );
        }
    }
}
