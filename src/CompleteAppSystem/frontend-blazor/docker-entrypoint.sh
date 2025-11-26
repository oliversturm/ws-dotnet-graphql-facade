#!/bin/sh
set -e

# Generate appsettings.json from environment variables at container startup
# This is similar to how Vite injects env vars - happens on every startup
cat > /source/wwwroot/appsettings.json <<EOF
{
  "GraphQLEndpoint": "${GRAPHQL_ENDPOINT:-http://localhost/graphql}",
  "SocketIOUrl": "${SOCKET_IO_URL:-http://localhost/social-comments}"
}
EOF

echo "Generated configuration:"
cat /source/wwwroot/appsettings.json

# Start the development server
exec dotnet run --no-restore
