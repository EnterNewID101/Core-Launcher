# Enhanced v1.5 full launcher test build

This is a **preview-only branch** from the fork's merged main with the native Workshop entry. Unlike the separate workshop test kit, it builds the existing complete WPF launcher project and the companion server-host project.

The preview deliberately omits bundled Fortnite background art and music; the app's existing theme gradient and silence fallbacks are retained. No game files, PAKs, copied game assets, or new game-launch functionality are added. The existing local-only Workshop API check remains unchanged.

The Windows workflow runs the complete test suite before publishing. It rejects bundled Fortnite media, builds both Windows executables, and uploads the two executables and SHA-256 checksums as an Actions artifact. Direct builds of the preview branch also create a prerelease after success; pull requests can generate a test artifact but cannot publish a release. Stable main is not changed and the preview is not an automatic stable update. Use a disposable test installation and follow the repository's testing rules.

Do not treat a source commit or queued workflow as a successful build. Wait for a successful Windows job and verified downloadable artifacts. No build or actual Windows UI execution has been verified locally.
