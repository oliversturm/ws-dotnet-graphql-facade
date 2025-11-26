using System.Reflection;
using Microsoft.EntityFrameworkCore;

public record ConstraintError(
    string EntityName,
    string? PropertyName,
    string ErrorType,
    string Message
);

public static class EfCoreConstraintChecker
{
    public static List<ConstraintError>? CheckDbConstraints(this DbContext context, object entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        var errors = new List<ConstraintError>();

        var entityType = context.Model.FindEntityType(entity.GetType());
        if (entityType == null)
        {
            errors.Add(
                new ConstraintError(
                    entity.GetType().Name,
                    "",
                    "EntityNotMapped",
                    $"Type {entity.GetType().Name} not found in the EF model."
                )
            );
            return errors;
        }

        foreach (var property in entityType.GetProperties())
        {
            var clrProperty = entity
                .GetType()
                .GetProperty(property.Name, BindingFlags.Public | BindingFlags.Instance);
            if (clrProperty == null)
                continue; // Skip unmapped/shadow props

            var value = clrProperty.GetValue(entity);

            // Nullability check
            if (!property.IsNullable && value == null)
            {
                errors.Add(
                    new ConstraintError(
                        entityType.ClrType.Name,
                        property.Name,
                        "Required",
                        $"{property.Name} is required (null not allowed)."
                    )
                );
                continue; // Other checks irrelevant if value is null
            }

            // String-specific checks
            if (value is string s)
            {
                if (property.GetMaxLength() is int maxLength && s.Length > maxLength)
                {
                    errors.Add(
                        new ConstraintError(
                            entityType.ClrType.Name,
                            property.Name,
                            "MaxLength",
                            $"{property.Name} length {s.Length} exceeds max length {maxLength}."
                        )
                    );
                }
            }

            // Numeric precision/scale check
            if (value != null && property.GetPrecision() is int precision)
            {
                var scale = property.GetScale() ?? 0;

                if (value is decimal dec)
                {
                    var absVal = Math.Abs(dec);
                    var integerDigits =
                        absVal == 0 ? 1 : (int)Math.Floor(Math.Log10((double)absVal) + 1);
                    var totalDigits = integerDigits + scale;
                    if (totalDigits > precision)
                    {
                        errors.Add(
                            new ConstraintError(
                                entityType.ClrType.Name,
                                property.Name,
                                "Precision",
                                $"{property.Name} exceeds precision {precision} with scale {scale}."
                            )
                        );
                    }
                }
            }
        }

        return errors.Count > 0 ? errors : null;
    }
}
