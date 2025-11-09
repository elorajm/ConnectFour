// ============================================================
// ReconnectModal.razor.js
// ------------------------------------------------------------
// Handles reconnecting logic for Blazor Server. The modal
// appears when the connection to the server is interrupted,
// providing visual feedback and retry functionality.
// ============================================================

// Get modal and control elements from the DOM
const reconnectModal = document.getElementById("components-reconnect-modal");
const retryButton = document.getElementById("components-reconnect-button");
const resumeButton = document.getElementById("components-resume-button");

// Attach event listeners for user actions
reconnectModal.addEventListener("components-reconnect-state-changed", handleReconnectStateChanged);
retryButton.addEventListener("click", retry);
resumeButton.addEventListener("click", resume);

/**
 * Called automatically whenever Blazor's connection state changes.
 * This updates which message is shown inside the modal.
 */
function handleReconnectStateChanged(event) {
    const state = event.detail.state;

    if (state === "show") {
        reconnectModal.showModal(); // first reconnect attempt
    } 
    else if (state === "hide") {
        reconnectModal.close(); // connection restored
    } 
    else if (state === "failed") {
        // Retry automatically if tab becomes visible again
        document.addEventListener("visibilitychange", retryWhenVisible);
    } 
    else if (state === "rejected") {
        // Force reload if the circuit is invalid
        location.reload();
    }
}

/**
 * Retry reconnecting to the Blazor circuit.
 * Tries to reestablish communication with the server.
 */
async function retry() {
    document.removeEventListener("visibilitychange", retryWhenVisible);

    try {
        const success = await Blazor.reconnect();

        if (!success) {
            // The circuit is no longer available
            const resumed = await Blazor.resumeCircuit();
            if (!resumed) {
                location.reload();
            } else {
                reconnectModal.close();
            }
        }
    } catch (err) {
        // Could not reach the server at all
        document.addEventListener("visibilitychange", retryWhenVisible);
    }
}

/**
 * Resume a paused session (used if the server supports it)
 */
async function resume() {
    try {
        const ok = await Blazor.resumeCircuit();
        if (!ok) {
            location.reload();
        }
    } catch {
        location.reload();
    }
}

/**
 * Automatically retry reconnecting when the user switches back
 * to the tab (useful if they had lost internet temporarily).
 */
async function retryWhenVisible() {
    if (document.visibilityState === "visible") {
        await retry();
    }
}
