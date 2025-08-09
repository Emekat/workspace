# Use .NET 9.0 SDK image directly since dev containers doesn't have 9.0 yet
FROM mcr.microsoft.com/dotnet/sdk:9.0

# Create a non-root user
ARG USERNAME=vscode
ARG USER_UID=1000
ARG USER_GID=$USER_UID

# Create the user
RUN groupadd --gid $USER_GID $USERNAME \
    && useradd --uid $USER_UID --gid $USER_GID -m $USERNAME \
    && apt-get update \
    && apt-get install -y sudo \
    && echo $USERNAME ALL=\(root\) NOPASSWD:ALL > /etc/sudoers.d/$USERNAME \
    && chmod 0440 /etc/sudoers.d/$USERNAME

# [Choice] Node.js version: none, lts/*, 16, 14, 12, 10
ARG NODE_VERSION="none"
RUN if [ "${NODE_VERSION}" != "none" ]; then su $USERNAME -c "umask 0002 && . /usr/local/share/nvm/nvm.sh && nvm install ${NODE_VERSION} 2>&1"; fi
# [Optional] Uncomment this section to install additional OS packages.
RUN apt-get update && \
  export DEBIAN_FRONTEND=noninteractive && \
  apt-get -qy full-upgrade && \
  apt-get install -qy curl && \
  apt-get -y install --no-install-recommends vim && \
  curl -sSL https://get.docker.com/ | sh

# Switch to vscode user to install dotnet tools
USER $USERNAME
RUN dotnet tool install -g dotnet-ef
ENV PATH="$PATH:/home/$USERNAME/.dotnet/tools"

# configure for https
RUN dotnet dev-certs https

# Switch back to root for any remaining setup
USER root