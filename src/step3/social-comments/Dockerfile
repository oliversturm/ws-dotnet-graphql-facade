FROM node:18-alpine

WORKDIR /source

RUN corepack enable pnpm

COPY package.json pnpm-lock.yaml ./
RUN corepack install
RUN pnpm fetch
RUN pnpm install --offline

COPY . .

# Expose port
EXPOSE 3000

# Start the application
CMD ["pnpm", "run", "dev"]
