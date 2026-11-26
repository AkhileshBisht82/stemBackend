using System.Text.Json;
using System.Text.Json.Serialization;
using STEMApp.Core.Enums;

namespace STEMApp.API
{
    public sealed class UserRoleJsonConverter : JsonConverter<UserRole>
    {
        public override UserRole Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var value = reader.GetString();
                if (string.Equals(value, "Kid", StringComparison.OrdinalIgnoreCase))
                    return UserRole.Student;

                if (Enum.TryParse<UserRole>(value, true, out var role) && Enum.IsDefined(role))
                    return role;
            }
            else if (reader.TokenType == JsonTokenType.Number
                && reader.TryGetInt32(out var numericValue)
                && Enum.IsDefined((UserRole)numericValue))
            {
                return (UserRole)numericValue;
            }

            throw new JsonException("Role must be one of: Kid, student, Parent, Teacher, Admin, or SchoolAdmin.");
        }

        public override void Write(Utf8JsonWriter writer, UserRole value, JsonSerializerOptions options)
        {
            if (!Enum.IsDefined(value))
                throw new JsonException("Cannot serialize an undefined user role.");

            writer.WriteStringValue(value.ToString());
        }
    }
}
