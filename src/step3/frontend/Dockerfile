FROM node:22

WORKDIR /source

RUN corepack enable pnpm

COPY package.json pnpm-lock.yaml ./
RUN corepack install
RUN pnpm fetch
RUN pnpm install --offline

COPY . .

EXPOSE 5173

ENTRYPOINT ["pnpm", "run", "dev"]
