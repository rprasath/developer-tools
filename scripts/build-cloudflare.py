"""Publish the Blazor app and stage assets for the Cloudflare Worker."""

from pathlib import Path
import shutil
import subprocess
import tempfile

REPO_ROOT = Path(__file__).resolve().parent.parent
PUBLISH_ROOT = REPO_ROOT / "publish"


def dotnet_10(scratch: Path) -> str:
    dotnet = shutil.which("dotnet")
    if dotnet:
        sdks = subprocess.check_output([dotnet, "--list-sdks"], text=True)
        if any(line.startswith("10.0.") for line in sdks.splitlines()):
            return dotnet

    installer = scratch / "dotnet-install.sh"
    install_dir = scratch / "dotnet"
    subprocess.run([
        "curl", "--fail", "--silent", "--show-error", "--location",
        "https://dot.net/v1/dotnet-install.sh", "--output", str(installer),
    ], check=True)
    subprocess.run([
        "bash", str(installer), "--channel", "10.0",
        "--install-dir", str(install_dir), "--no-path",
    ], check=True)
    return str(install_dir / "dotnet")


def main() -> None:
    PUBLISH_ROOT.mkdir(exist_ok=True)
    with tempfile.TemporaryDirectory(prefix="cloudflare-", dir=PUBLISH_ROOT) as directory:
        scratch = Path(directory)
        project = scratch / "DevTools"
        shutil.copytree(REPO_ROOT / "DevTools", project,
                        ignore=shutil.ignore_patterns("bin", "obj"))
        index = project / "wwwroot" / "index.html"
        source = index.read_bytes()
        base = b'<base href="/" />'
        if source.count(base) != 1:
            raise ValueError("Expected one root base href in DevTools/wwwroot/index.html")
        index.write_bytes(source.replace(base, b'<base href="/developer-tools/" />'))

        output = scratch / "app"
        subprocess.run([
            dotnet_10(scratch), "publish", str(project / "DevTools.csproj"),
            "-c", "Release", "-p:Cloudflare=true", "-o", str(output),
        ], cwd=scratch, check=True)

        site = scratch / "site"
        site.mkdir()
        (output / "wwwroot").rename(site / "developer-tools")
        # Cloudflare serves the root index for direct SPA navigation.
        shutil.copyfile(site / "developer-tools" / "index.html", site / "index.html")
        destination = PUBLISH_ROOT / "site"
        if destination.exists():
            shutil.rmtree(destination)
        site.rename(destination)


if __name__ == "__main__":
    main()
