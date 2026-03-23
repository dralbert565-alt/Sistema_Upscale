const SESSION_TIMEOUT_MS = 20 * 60 * 1000;
const WARNING_BEFORE_MS = 1 * 60 * 1000;

let lastActivity = Date.now();
let warningShown = false;
let countdownInterval = null;
let warningModal = null;

document.addEventListener("DOMContentLoaded", () => {
    warningModal = new bootstrap.Modal(document.getElementById("sessionWarningModal"));

    document.getElementById("btnExtendSession").addEventListener("click", extendSession);

    ["mousemove", "keydown", "click", "scroll"].forEach(event =>
        document.addEventListener(event, resetActivity)
    );

    setInterval(checkSession, 10000);
});

function resetActivity() {
    if (warningShown) return;
    lastActivity = Date.now();
}

function checkSession() {
    const elapsed = Date.now() - lastActivity;
    const remaining = SESSION_TIMEOUT_MS - elapsed;

    if (remaining <= 0) {
        expireSession();
        return;
    }

    if (remaining <= WARNING_BEFORE_MS && !warningShown) {
        showWarning();
    }
}

function showWarning() {
    warningShown = true;
    warningModal.show();

    let seconds = 60;
    document.getElementById("countdown").textContent = seconds;

    countdownInterval = setInterval(() => {
        seconds--;
        document.getElementById("countdown").textContent = seconds;
        if (seconds <= 0) expireSession();
    }, 1000);
}

function extendSession() {
    clearInterval(countdownInterval);
    warningShown = false;
    lastActivity = Date.now();
    warningModal.hide();

    fetch("/Account/ExtendSession", { method: "POST" });
}

function expireSession() {
    clearInterval(countdownInterval);
    window.location.href = "/Account/Login?reason=expired";
}