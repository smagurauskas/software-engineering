# #region build
# Build stage: has the SDK, which is needed only for building.
# --platform=$BUILDPLATFORM runs it on the building machine's own CPU architecture,
# also when the image is built for another one (e.g. on an Apple Silicon Mac for an
# amd64 server), so the compiler is never run in a slow CPU emulator.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
# Set by the builder: amd64 or arm64, the architecture the image is built for
ARG TARGETARCH
WORKDIR /src

# Only the project file first: the restore layer is reused until the dependencies change
COPY WordGame.Api/WordGame.Api.csproj WordGame.Api/
RUN dotnet restore WordGame.Api -a $TARGETARCH

# Then the code: a code change rebuilds only from here on
COPY WordGame.Api/ WordGame.Api/
RUN dotnet publish WordGame.Api -a $TARGETARCH --no-restore -o /app
# #endregion build

# #region runtime
# Runtime stage: the final image gets only the runtime and the published application,
# not the SDK or the source code
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# The image has a non-root user ready to use; ASP.NET listens on port 8080 in it
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "WordGame.Api.dll"]
# #endregion runtime
