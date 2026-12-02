set -euo pipefail

# Diagrid CLI, used by CatalystAspireApp-Final.
bash .devcontainer/post-create.sh

# Install the Dapr CLI 1.19.1.
wget -q https://raw.githubusercontent.com/dapr/cli/master/install/install.sh -O - | /bin/bash -s 1.19.1

# Install exactly the Aspire CLI the samples are built for (Aspire 13 CLIs can't run these AppHosts).
curl -fsSL https://aka.ms/aspire/get/install.sh | bash -s -- --version 17.0.0
echo 'export PATH="$HOME/.aspire/bin:$PATH"' >> ~/.bashrc
export PATH="$HOME/.aspire/bin:$PATH"

# CatalystAspireApp-Start runs against local Dapr, which needs the runtime, placement and scheduler containers.
dapr uninstall --all || true
dapr init --runtime-version 1.19.2
