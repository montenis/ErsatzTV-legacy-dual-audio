# ErsatzTV dual-audio development notes

This is the Legacy application fork. The matching Next engine is maintained separately in `montenis/next-dual-audio`. Keep both repositories coordinated when changing the JSON contract or audio pipeline.

## Repository workflow

- Legacy source: this repository.
- Next source: a separate checkout, normally beside this repository as `../next-dual-audio`.
- The Legacy Docker build expects a compiled Next executable named `ersatztv-channel` at this repository root.

## Legacy build

```bash
dotnet restore ErsatzTV/ErsatzTV.csproj
dotnet build ErsatzTV/ErsatzTV.csproj --no-restore
git diff --check
```

Focused builds:

```bash
dotnet build ErsatzTV.Application/ErsatzTV.Application.csproj --no-restore
dotnet build ErsatzTV.Core/ErsatzTV.Core.csproj --no-restore
dotnet build ErsatzTV.FFmpeg/ErsatzTV.FFmpeg.csproj --no-restore
```

## Next build

Install Rust/Cargo, a C/C++ toolchain, `pkg-config`, OpenSSL, VAAPI, Vulkan, and DRM headers on Ubuntu/Debian:

```bash
sudo apt-get update
sudo apt-get install -y build-essential pkg-config libssl-dev libva-dev libvulkan-dev libdrm-dev
```

Build and test from the Next checkout:

```bash
source "$HOME/.cargo/env"
cargo build --locked --release --workspace
cargo test --locked -p ffpipeline --lib
cargo test --locked -p ffpipeline --tests --no-run
```

The patched binary is `target/release/ersatztv-channel`. Copy it into this repository before building Docker:

```bash
cp target/release/ersatztv-channel ../ErsatzTV-legacy-dual-audio/ersatztv-channel
```

## Dual-audio contract

Legacy writes Next configuration similar to:

```json
{
  "normalization": {
    "audio": {
      "tracks": 2,
      "stream_indexes": [1, 2]
    }
  }
}
```

`stream_indexes` are FFprobe source stream indexes. The first value is output track one; the second is output track two. If the second source stream is unavailable, the first selected stream is the fallback. Single-audio channels use `tracks: 1` and must produce one output track.

When changing this contract, update both repositories and inspect the generated FFmpeg command. Do not publish an image unless the intended source streams are mapped independently.

## Docker image

```bash
docker buildx build \
  --platform linux/amd64 \
  --file docker/Dockerfile \
  --build-arg INFO_VERSION=26.14.0-dual-audio \
  --tag montenis/ersatztv-legacy-dual-audio:TAG \
  --load .
docker push montenis/ersatztv-legacy-dual-audio:TAG
```

The image includes `ersatztv-channel` copied into the build context. Build or download it first if it is missing.

## Database and migrations

`PreferredAudioTrack1`, `PreferredAudioTrack2`, and `DualAudioEnabled` require SQLite and MySQL migrations plus matching EF model snapshots. Never delete or recreate the `/config` dataset during an upgrade.

Before changing migrations:

1. Stop ErsatzTV.
2. Snapshot or back up `/config`.
3. Verify migration IDs and the actual database schema.
4. Build and test the complete Legacy application.

The TrueNAS database is normally `/config/ersatztv.sqlite3`. Manual SQL repair is a last resort and must be followed by a backup and migration-history check.

## TrueNAS deployment

Use separate fields:

```text
Repository: montenis/ersatztv-legacy-dual-audio
Tag: TAG
```

Pull/recreate the app when changing tags. Preserve `/config`, media mounts, ports, GPU mappings, and a writable `/transcode` mount. NVIDIA CDI UUID failures are host/runtime configuration issues.

## Review checklist

- Legacy and Next changes are compatible.
- Single-audio channels map one track.
- Dual-audio channels map configured source indexes.
- Language metadata is preserved where supported.
- SQLite/MySQL snapshots match the entity model.
- .NET builds and Rust tests pass.
- `git diff --check` passes.
- Docker target is `linux/amd64` for the current TrueNAS deployment.
