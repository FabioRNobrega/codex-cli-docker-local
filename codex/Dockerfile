FROM node:22-bookworm-slim

# Basic tooling that Codex commonly uses during coding tasks.
RUN apt-get update && apt-get install -y --no-install-recommends \
    bash \
    ca-certificates \
    curl \
    git \
    less \
    ripgrep \
    openssh-client \
    && rm -rf /var/lib/apt/lists/*

RUN npm install -g @openai/codex@latest

WORKDIR /workspace

# Running inside Docker container; allow no nested sandbox.
ENV CODEX_UNSAFE_ALLOW_NO_SANDBOX=1

CMD ["codex"]
