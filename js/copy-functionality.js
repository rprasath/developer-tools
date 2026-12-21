let clipboardStatusTimer;

async function copyToClipboard(text) {
    const status = document.getElementById("clipboard-status");
    clearTimeout(clipboardStatusTimer);

    try {
        await navigator.clipboard.writeText(text);
        status.textContent = "Copied to clipboard";
    } catch {
        status.textContent = "Clipboard unavailable. Select the output to copy it.";
    }

    clipboardStatusTimer = setTimeout(() => { status.textContent = ""; }, 3000);
}

function toggleElementFullscreen(elementId) {
    const element = document.getElementById(elementId);
    if (!element) {
        return;
    }

    const active =
        document.fullscreenElement ||
        document.webkitFullscreenElement ||
        document.msFullscreenElement;

    if (active === element) {
        if (document.exitFullscreen) {
            document.exitFullscreen();
        } else if (document.webkitExitFullscreen) {
            document.webkitExitFullscreen();
        } else if (document.msExitFullscreen) {
            document.msExitFullscreen();
        }
        return;
    }

    if (element.requestFullscreen) {
        element.requestFullscreen();
    } else if (element.webkitRequestFullscreen) {
        element.webkitRequestFullscreen();
    } else if (element.msRequestFullscreen) {
        element.msRequestFullscreen();
    }
}
