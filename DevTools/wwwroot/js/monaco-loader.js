const monacoRoot = "_content/BlazorMonaco/";
const editorRoot = monacoRoot + "lib/monaco-editor/min/vs/";
let editorLoad;

function loadAsset(element, path) {
    return new Promise((resolve, reject) => {
        element.addEventListener("load", resolve, { once: true });
        element.addEventListener("error", () => reject(new Error("Could not load " + path)), { once: true });
        document.head.append(element);
    });
}

async function loadEditor() {
    const stylesheet = document.createElement("link");
    stylesheet.rel = "stylesheet";
    stylesheet.href = editorRoot + "editor/editor.main.css";
    await loadAsset(stylesheet, stylesheet.href);

    for (const path of [monacoRoot + "jsInterop.js", editorRoot + "loader.js"]) {
        const script = document.createElement("script");
        script.src = path;
        await loadAsset(script, path);
    }

    const api = await new Promise((resolve, reject) => {
        window.require(["vs/editor/editor.main"], resolve, reject);
    });
    window.monaco ??= api;
}

export function loadMonaco() {
    editorLoad ??= loadEditor();
    return editorLoad;
}
